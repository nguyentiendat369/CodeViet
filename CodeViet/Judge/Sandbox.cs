using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static CodeViet.Judge.NativeMethods;

namespace CodeViet.Judge
{
    public sealed class RunResult
    {
        public uint ExitCode { get; set; }
        public bool TimedOut { get; set; }
        public bool OutputLimitExceeded { get; set; }
        public long PeakMemoryBytes { get; set; }
        public int WallMs { get; set; }
        public int CpuMs { get; set; }
        public string Output { get; set; }
        public string Error { get; set; }
    }

    // Runs a learner's program in an AppContainer: it has no network and can open only the folders granted
    // to the container. A job object caps its memory and CPU time, forbids other processes, and kills it
    // when the judge lets go of the job.
    public sealed class Sandbox
    {
        private const string ProfileName = "CodeViet.Judge";
        private const int ErrorLimitBytes = 16 * 1024;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        private readonly IntPtr sid;

        public Sandbox()
        {
            int result = CreateAppContainerProfile(ProfileName, "CodeViet Judge", "Runs learner programs for CodeViet.", IntPtr.Zero, 0, out sid);
            if (result == ErrorAlreadyExists)
                result = DeriveAppContainerSidFromAppContainerName(ProfileName, out sid);
            Marshal.ThrowExceptionForHR(result);
            Sid = new SecurityIdentifier(sid);
            Marshal.ThrowExceptionForHR(GetAppContainerFolderPath(Sid.Value, out var path));
            storage = Marshal.PtrToStringUni(path);
            Marshal.FreeCoTaskMem(path);
        }

        public SecurityIdentifier Sid { get; }

        // The only folder the container may write to. It is emptied around every run, so one program
        // cannot leave anything behind for the next.
        private readonly string storage;

        // The container may read and run what is in the folder; it can write nowhere.
        public void GrantRead(string directory)
        {
            var security = Directory.GetAccessControl(directory);
            security.AddAccessRule(new FileSystemAccessRule(Sid, FileSystemRights.ReadAndExecute, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
            Directory.SetAccessControl(directory, security);
        }

        public RunResult Run(string application, string arguments, string directory, string input, int timeLimitMs, long memoryLimitBytes, int outputLimitBytes)
        {
            ClearStorage();
            try
            {
                return RunContained(application, arguments, directory, input, timeLimitMs, memoryLimitBytes, outputLimitBytes);
            }
            finally
            {
                ClearStorage();
            }
        }

        private void ClearStorage()
        {
            if (!Directory.Exists(storage))
                return;
            foreach (var entry in new DirectoryInfo(storage).EnumerateFileSystemInfos())
            {
                try
                {
                    if (entry is DirectoryInfo folder)
                        folder.Delete(true);
                    else
                        entry.Delete();
                }
                catch (IOException)
                {
                    // In use by a program that is still being torn down; the next clear removes it.
                }
                catch (UnauthorizedAccessException)
                {
                }
            }
        }

        private RunResult RunContained(string application, string arguments, string directory, string input, int timeLimitMs, long memoryLimitBytes, int outputLimitBytes)
        {
            var result = new RunResult();
            // CPU time is only a backstop; the wall clock below decides the time limit.
            using (var job = new Job(memoryLimitBytes, timeLimitMs * 4L))
            using (var stdin = new AnonymousPipeServerStream(PipeDirection.Out, HandleInheritability.Inheritable))
            using (var stdout = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable))
            using (var stderr = new AnonymousPipeServerStream(PipeDirection.In, HandleInheritability.Inheritable))
            {
                var process = Start(application, arguments, directory, job, stdin.ClientSafePipeHandle.DangerousGetHandle(), stdout.ClientSafePipeHandle.DangerousGetHandle(), stderr.ClientSafePipeHandle.DangerousGetHandle());
                try
                {
                    stdin.DisposeLocalCopyOfClientHandle();
                    stdout.DisposeLocalCopyOfClientHandle();
                    stderr.DisposeLocalCopyOfClientHandle();
                    var writing = Task.Run(() =>
                    {
                        try
                        {
                            var bytes = Utf8.GetBytes(input ?? "");
                            stdin.Write(bytes, 0, bytes.Length);
                        }
                        catch (IOException)
                        {
                            // The program exited without reading all of its input.
                        }
                        finally
                        {
                            stdin.Dispose();
                        }
                    });
                    var output = Read(stdout, outputLimitBytes, () =>
                    {
                        result.OutputLimitExceeded = true;
                        job.Terminate();
                    });
                    var error = Read(stderr, ErrorLimitBytes, null);
                    var clock = Stopwatch.StartNew();
                    ResumeThread(process.hThread);
                    if (WaitForSingleObject(process.hProcess, (uint)timeLimitMs) == WaitTimeout)
                    {
                        result.TimedOut = true;
                        job.Terminate();
                        WaitForSingleObject(process.hProcess, 5000);
                    }
                    clock.Stop();
                    GetExitCodeProcess(process.hProcess, out uint exitCode);
                    Task.WaitAll(new Task[] { writing, output, error }, 5000);
                    result.ExitCode = exitCode;
                    result.WallMs = (int)clock.ElapsedMilliseconds;
                    result.CpuMs = (int)(job.CpuTicks / 10000);
                    result.PeakMemoryBytes = job.PeakMemoryBytes;
                    result.Output = output.Status == TaskStatus.RanToCompletion ? output.Result : "";
                    result.Error = error.Status == TaskStatus.RanToCompletion ? error.Result : "";
                    return result;
                }
                finally
                {
                    CloseHandle(process.hThread);
                    CloseHandle(process.hProcess);
                }
            }
        }

        private ProcessInformation Start(string application, string arguments, string directory, Job job, params IntPtr[] handles)
        {
            var size = IntPtr.Zero;
            InitializeProcThreadAttributeList(IntPtr.Zero, 2, 0, ref size);
            var list = Marshal.AllocHGlobal(size);
            var capabilities = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(SecurityCapabilities)));
            var handleList = Marshal.AllocHGlobal(IntPtr.Size * handles.Length);
            var environment = Marshal.StringToHGlobalUni(ProgramEnvironment(directory));
            try
            {
                if (!InitializeProcThreadAttributeList(list, 2, 0, ref size))
                    throw new Win32Exception();
                Marshal.StructureToPtr(new SecurityCapabilities { AppContainerSid = sid }, capabilities, false);
                Update(list, AttributeSecurityCapabilities, capabilities, Marshal.SizeOf(typeof(SecurityCapabilities)));
                // Only the three pipe ends are inherited, never the judge's database or log handles.
                Marshal.Copy(handles, 0, handleList, handles.Length);
                Update(list, AttributeHandleList, handleList, IntPtr.Size * handles.Length);
                var startup = new StartupInfoEx { lpAttributeList = list };
                startup.StartupInfo.cb = Marshal.SizeOf(typeof(StartupInfoEx));
                startup.StartupInfo.dwFlags = StartfUseStdHandles;
                startup.StartupInfo.hStdInput = handles[0];
                startup.StartupInfo.hStdOutput = handles[1];
                startup.StartupInfo.hStdError = handles[2];
                var commandLine = new StringBuilder("\"" + application + "\" " + arguments);
                const uint flags = ExtendedStartupInfoPresent | CreateSuspended | CreateNoWindow | CreateUnicodeEnvironment;
                if (!CreateProcess(application, commandLine, IntPtr.Zero, IntPtr.Zero, true, flags, environment, directory, ref startup, out var process))
                    throw new Win32Exception();
                if (!AssignProcessToJobObject(job.Handle, process.hProcess))
                {
                    var error = new Win32Exception();
                    TerminateProcess(process.hProcess, 1);
                    CloseHandle(process.hThread);
                    CloseHandle(process.hProcess);
                    throw error;
                }
                return process;
            }
            finally
            {
                DeleteProcThreadAttributeList(list);
                Marshal.FreeHGlobal(list);
                Marshal.FreeHGlobal(capabilities);
                Marshal.FreeHGlobal(handleList);
                Marshal.FreeHGlobal(environment);
            }
        }

        private static void Update(IntPtr list, IntPtr attribute, IntPtr value, int size)
        {
            if (!UpdateProcThreadAttribute(list, 0, attribute, value, (IntPtr)size, IntPtr.Zero, IntPtr.Zero))
                throw new Win32Exception();
        }

        // Only what the runtimes need; the judge's own variables stay out of the program's reach. Windows
        // requires LOCALAPPDATA and points it, TEMP and TMP at the container's storage folder.
        private static string ProgramEnvironment(string directory)
        {
            var windows = Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows";
            return "SystemRoot=" + windows + "\0SystemDrive=" + windows.Substring(0, 2) + "\0PATH=" + Path.Combine(windows, "System32")
                + "\0LOCALAPPDATA=" + Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                + "\0TEMP=" + directory + "\0TMP=" + directory + "\0\0";
        }

        // Keeps at most limit bytes but drains the pipe to the end, so the program never blocks on a full pipe.
        private static Task<string> Read(Stream stream, int limit, Action onLimit)
        {
            return Task.Run(() =>
            {
                var kept = new MemoryStream();
                var chunk = new byte[8192];
                int read;
                while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
                {
                    int keep = Math.Min(read, limit - (int)kept.Length);
                    if (keep > 0)
                        kept.Write(chunk, 0, keep);
                    if (keep < read && onLimit != null)
                    {
                        onLimit();
                        onLimit = null;
                    }
                }
                return Utf8.GetString(kept.ToArray());
            });
        }

        private sealed class Job : IDisposable
        {
            public Job(long memoryLimitBytes, long cpuLimitMs)
            {
                Handle = CreateJobObject(IntPtr.Zero, null);
                if (Handle == IntPtr.Zero)
                    throw new Win32Exception();
                var limits = new ExtendedLimitInformation();
                limits.BasicLimitInformation.LimitFlags = LimitJobTime | LimitActiveProcess | LimitProcessMemory | LimitDieOnUnhandledException | LimitKillOnJobClose;
                limits.BasicLimitInformation.PerJobUserTimeLimit = cpuLimitMs * 10000;
                // The conhost.exe of the hidden console does not count, so the program cannot start another one.
                limits.BasicLimitInformation.ActiveProcessLimit = 1;
                limits.ProcessMemoryLimit = (UIntPtr)(ulong)memoryLimitBytes;
                Set(JobObjectExtendedLimitInformation, limits);
                Set(JobObjectBasicUiRestrictions, new BasicUiRestrictions { UIRestrictionsClass = UiLimitAll });
            }

            public IntPtr Handle { get; }

            public long PeakMemoryBytes => (long)Query<ExtendedLimitInformation>(JobObjectExtendedLimitInformation).PeakProcessMemoryUsed;

            public long CpuTicks
            {
                get
                {
                    var accounting = Query<BasicAccountingInformation>(JobObjectBasicAccountingInformation);
                    return accounting.TotalUserTime + accounting.TotalKernelTime;
                }
            }

            public void Terminate()
            {
                TerminateJobObject(Handle, 1);
            }

            // KILL_ON_JOB_CLOSE ends anything still running in the job.
            public void Dispose()
            {
                CloseHandle(Handle);
            }

            private void Set<T>(int infoClass, T value) where T : struct
            {
                int size = Marshal.SizeOf(typeof(T));
                var buffer = Marshal.AllocHGlobal(size);
                try
                {
                    Marshal.StructureToPtr(value, buffer, false);
                    if (!SetInformationJobObject(Handle, infoClass, buffer, size))
                        throw new Win32Exception();
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }

            private T Query<T>(int infoClass) where T : struct
            {
                int size = Marshal.SizeOf(typeof(T));
                var buffer = Marshal.AllocHGlobal(size);
                try
                {
                    if (!QueryInformationJobObject(Handle, infoClass, buffer, size, IntPtr.Zero))
                        throw new Win32Exception();
                    return (T)Marshal.PtrToStructure(buffer, typeof(T));
                }
                finally
                {
                    Marshal.FreeHGlobal(buffer);
                }
            }
        }
    }
}
