using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;

namespace CodeViet.Judge
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--host")
                return Host(args[1]);
            try
            {
                Console.OutputEncoding = new UTF8Encoding(false);
            }
            catch (IOException)
            {
                // No console: the log is redirected to a file or pipe, so write UTF-8 there directly.
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false)) { AutoFlush = true });
            }
            Toolchain toolchain;
            try
            {
                toolchain = new Toolchain(new Sandbox());
            }
            catch (InvalidOperationException e)
            {
                Console.Error.WriteLine(e.Message);
                return 1;
            }
            if (args.Length == 1 && args[0] == "--selftest")
                return SelfTest.Run(toolchain);
            if (args.Length > 0)
            {
                Console.Error.WriteLine("Cách dùng: CodeViet.Judge.exe [--selftest]");
                return 2;
            }
            // A second worker would reset the first one's unfinished work when it starts.
            using (new Mutex(true, "CodeViet.Judge.Worker", out bool first))
            {
                if (!first)
                {
                    Console.Error.WriteLine("Máy chấm CodeViet đã chạy ở một cửa sổ khác.");
                    return 3;
                }
                return new Worker(toolchain).Run();
            }
        }

        // Runs inside the sandbox. The learner's compiled assembly gets UTF-8 standard streams, whatever the
        // console code page is, and a 16 MB stack for deep recursion. Windows commits the whole stack up front,
        // so it counts as memory the program used.
        private static int Host(string path)
        {
            var utf8 = new UTF8Encoding(false);
            var output = new StreamWriter(Console.OpenStandardOutput(), utf8, 1 << 16);
            Console.SetOut(output);
            Console.SetIn(new StreamReader(Console.OpenStandardInput(), utf8, false, 1 << 16));
            Console.SetError(new StreamWriter(Console.OpenStandardError(), utf8) { AutoFlush = true });
            AppDomain.CurrentDomain.ProcessExit += (sender, e) => output.Flush();
            var entry = Assembly.LoadFrom(path).EntryPoint;
            int exitCode = 0;
            var main = new Thread(() =>
            {
                try
                {
                    var value = entry.Invoke(null, entry.GetParameters().Length == 0 ? null : new object[] { new string[0] });
                    if (value is int code)
                        exitCode = code;
                }
                catch (TargetInvocationException e)
                {
                    output.Flush();
                    Console.Error.WriteLine(e.InnerException);
                    exitCode = 1;
                }
            }, 16 * 1024 * 1024);
            main.Start();
            main.Join();
            output.Flush();
            return exitCode;
        }
    }
}
