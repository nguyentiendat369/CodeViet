using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using CodeViet.Models;

namespace CodeViet.Judge
{
    public sealed class CompileResult
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
    }

    // Compiles a learner's C# or Java file in its run folder, then runs it in the sandbox.
    public sealed class Toolchain
    {
        private const int CompileTimeoutMs = 30000;
        private const int MessageLimit = 4000;
        private const int OutputLimitBytes = 64 * 1024;
        private const long Mb = 1024 * 1024;
        // Runtime memory the exercise's limit does not count: the CLR and our host, or the JVM itself.
        private const int DotNetOverheadMb = 64;
        private const int JavaOverheadMb = 256;
        // Java gets half a second more for the JVM to start and warm up.
        private const int JavaStartupMs = 500;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        private readonly Sandbox sandbox;
        private readonly string csc;
        private readonly string javaHome;
        private readonly string javaRuntime;
        private readonly string host;

        public Toolchain(Sandbox sandbox)
        {
            this.sandbox = sandbox;
            var data = ConfigurationManager.AppSettings["DataDirectory"];
            DataDirectory = string.IsNullOrWhiteSpace(data) ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CodeViet.Judge") : data;
            RunsDirectory = Path.Combine(DataDirectory, "runs");
            Directory.CreateDirectory(RunsDirectory);
            csc = ConfigurationManager.AppSettings["CscPath"];
            if (!File.Exists(csc))
                throw new InvalidOperationException("Không tìm thấy trình biên dịch C# tại " + csc + ". Sửa CscPath trong CodeViet.Judge.exe.config.");
            host = Path.Combine(DataDirectory, "host");
            Directory.CreateDirectory(host);
            // Only the executable is copied: the config next to the judge holds the connection string.
            File.Copy(Assembly.GetExecutingAssembly().Location, Path.Combine(host, "CodeViet.Judge.exe"), true);
            sandbox.GrantRead(host);
            var configured = ConfigurationManager.AppSettings["JavaHome"];
            javaHome = string.IsNullOrWhiteSpace(configured) ? Environment.GetEnvironmentVariable("JAVA_HOME") : configured;
            if (javaHome != null && File.Exists(Path.Combine(javaHome, "bin", "javac.exe")))
                javaRuntime = JavaRuntime();
            else
                javaHome = null;
        }

        public string DataDirectory { get; }

        public string RunsDirectory { get; }

        public string Describe()
        {
            return "C#: " + csc + Environment.NewLine + "Java: " + (javaRuntime == null ? "chưa có JDK (đặt JAVA_HOME hoặc JavaHome)" : javaRuntime);
        }

        // A fresh folder the container may read; the learner's source and build output live there.
        public string NewRunDirectory()
        {
            var directory = Path.Combine(RunsDirectory, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            sandbox.GrantRead(directory);
            return directory;
        }

        public CompileResult Compile(string language, string directory, string source)
        {
            if (language == "Java")
            {
                if (javaHome == null)
                    return new CompileResult { Message = "Máy chấm chưa có JDK để biên dịch Java." };
                File.WriteAllText(Path.Combine(directory, "Main.java"), source, Utf8);
                return Execute(Path.Combine(javaHome, "bin", "javac.exe"), "-proc:none -encoding UTF-8 -J-Duser.language=en -J-Dstdout.encoding=UTF-8 -J-Dstderr.encoding=UTF-8 -d classes Main.java", directory);
            }
            File.WriteAllText(Path.Combine(directory, "Program.cs"), source, Utf8);
            return Execute(csc, "/nologo /noconfig /utf8output /codepage:65001 /langversion:7.3 /target:exe /optimize+ /r:System.dll /r:System.Core.dll /r:System.Numerics.dll /out:Program.exe Program.cs", directory);
        }

        public RunResult Run(string language, string directory, string input, int timeLimitMs, int memoryLimitMb)
        {
            if (language == "Java")
            {
                var options = "-Xmx" + memoryLimitMb + "m -Xss64m -XX:+UseSerialGC -XX:TieredStopAtLevel=1 -XX:-UsePerfData -Dfile.encoding=UTF-8 -Dstdout.encoding=UTF-8 -Dstderr.encoding=UTF-8 -Djava.io.tmpdir=. -cp classes Main";
                return sandbox.Run(Path.Combine(javaRuntime, "bin", "java.exe"), options, directory, input, timeLimitMs + JavaStartupMs, (memoryLimitMb + JavaOverheadMb) * Mb, OutputLimitBytes);
            }
            return sandbox.Run(Path.Combine(host, "CodeViet.Judge.exe"), "--host \"" + Path.Combine(directory, "Program.exe") + "\"", directory, input, timeLimitMs, (memoryLimitMb + DotNetOverheadMb) * Mb, OutputLimitBytes);
        }

        public static long MemoryLimitBytes(string language, int memoryLimitMb)
        {
            return (memoryLimitMb + (language == "Java" ? JavaOverheadMb : DotNetOverheadMb)) * Mb;
        }

        // Only java.base, kept in the judge's folder: the container gets read access to this copy and the
        // JDK's own permissions stay as they are. Rebuilt when the JDK version changes.
        private string JavaRuntime()
        {
            var release = File.ReadAllText(Path.Combine(javaHome, "release"));
            var version = Regex.Match(release, "JAVA_VERSION=\"([^\"]+)\"").Groups[1].Value;
            var runtime = Path.Combine(DataDirectory, "java-" + version);
            if (!File.Exists(Path.Combine(runtime, "bin", "java.exe")))
            {
                if (Directory.Exists(runtime))
                    Directory.Delete(runtime, true);
                var jlink = Execute(Path.Combine(javaHome, "bin", "jlink.exe"), "--add-modules java.base --strip-debug --no-man-pages --no-header-files --generate-cds-archive --output \"" + runtime + "\"", DataDirectory);
                if (!jlink.Succeeded)
                    throw new InvalidOperationException("jlink không tạo được runtime Java: " + jlink.Message);
            }
            sandbox.GrantRead(runtime);
            return runtime;
        }

        // Compilers run outside the sandbox: they read the learner's code but never execute it.
        private static CompileResult Execute(string file, string arguments, string directory)
        {
            var start = new ProcessStartInfo(file, arguments)
            {
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Utf8,
                StandardErrorEncoding = Utf8,
            };
            using (var process = Process.Start(start))
            {
                var output = process.StandardOutput.ReadToEndAsync();
                var error = process.StandardError.ReadToEndAsync();
                if (!process.WaitForExit(CompileTimeoutMs))
                {
                    process.Kill();
                    return new CompileResult { Message = "Biên dịch quá " + CompileTimeoutMs / 1000 + " giây." };
                }
                process.WaitForExit();
                var message = (output.Result + error.Result).Trim();
                return new CompileResult
                {
                    Succeeded = process.ExitCode == 0,
                    Message = message.Length > MessageLimit ? message.Substring(0, MessageLimit) + " …" : message,
                };
            }
        }
    }

    public static class Verdicts
    {
        public static string Of(RunResult run, long memoryLimitBytes, string expected)
        {
            if (run.TimedOut)
                return JudgeStatus.TimeLimitExceeded;
            if (run.OutputLimitExceeded)
                return JudgeStatus.OutputLimitExceeded;
            if (run.ExitCode != 0)
            {
                bool outOfMemory = run.PeakMemoryBytes >= memoryLimitBytes * 9 / 10 || run.Error.Contains("OutOfMemory") || run.Error.Contains("insufficient memory");
                return outOfMemory ? JudgeStatus.MemoryLimitExceeded : JudgeStatus.RuntimeError;
            }
            return SameOutput(run.Output, expected) ? JudgeStatus.Accepted : JudgeStatus.WrongAnswer;
        }

        // Line endings, trailing spaces and trailing blank lines do not count; everything else must match.
        public static bool SameOutput(string actual, string expected)
        {
            return Normalize(actual) == Normalize(expected);
        }

        private static string Normalize(string text)
        {
            return string.Join("\n", (text ?? "").Replace("\r\n", "\n").Split('\n').Select(x => x.TrimEnd())).TrimEnd('\n');
        }
    }
}
