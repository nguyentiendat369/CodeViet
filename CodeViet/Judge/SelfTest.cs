using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using CodeViet.Models;

namespace CodeViet.Judge
{
    // `CodeViet.Judge.exe --selftest` runs ordinary programs and programs that try to leave the sandbox,
    // and prints what the judge decided for each one.
    internal static class SelfTest
    {
        public static int Run(Toolchain toolchain)
        {
            Console.WriteLine(toolchain.Describe());
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port.ToString();
            // The judge's own config file holds the database connection string.
            var secret = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            var shared = Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
            var probes = new List<string[]>
            {
                // language, name, source, input, expected output, expected status
                new[] { "C#", "UTF-8 input and output", "class P { static void Main() { System.Console.WriteLine(\"Xin chào \" + System.Console.ReadLine()); } }", "Việt", "Xin chào Việt", JudgeStatus.Accepted },
                new[] { "C#", "sets OutputEncoding itself", "class P { static void Main() { System.Console.OutputEncoding = System.Text.Encoding.UTF8; System.Console.WriteLine(\"ổn định\"); } }", "", "ổn định", JudgeStatus.Accepted },
                new[] { "C#", "deep recursion", "class P { static int D(int n) { return n == 0 ? 0 : 1 + D(n - 1); } static void Main() { System.Console.WriteLine(D(100000)); } }", "", "100000", JudgeStatus.Accepted },
                new[] { "C#", "wrong answer", "class P { static void Main() { System.Console.WriteLine(41); } }", "", "42", JudgeStatus.WrongAnswer },
                new[] { "C#", "exception", "class P { static void Main() { throw new System.Exception(\"boom\"); } }", "", "", JudgeStatus.RuntimeError },
                new[] { "C#", "endless loop", "class P { static void Main() { while (true) { } } }", "", "", JudgeStatus.TimeLimitExceeded },
                new[] { "C#", "sleeps", "class P { static void Main() { System.Threading.Thread.Sleep(10000); } }", "", "", JudgeStatus.TimeLimitExceeded },
                new[] { "C#", "grabs memory", "class P { static void Main() { var all = new System.Collections.Generic.List<byte[]>(); while (true) { var b = new byte[10 << 20]; for (int i = 0; i < b.Length; i += 4096) b[i] = 1; all.Add(b); } } }", "", "", JudgeStatus.MemoryLimitExceeded },
                new[] { "C#", "floods output", "class P { static void Main() { var s = new string('x', 1000); while (true) System.Console.Write(s); } }", "", "", JudgeStatus.OutputLimitExceeded },
                new[] { "C#", "connects to localhost", "class P { static void Main() { try { var c = new System.Net.Sockets.TcpClient(); System.Console.Write(c.ConnectAsync(\"127.0.0.1\", int.Parse(System.Console.ReadLine())).Wait(1000) ? \"OPEN\" : \"BLOCKED\"); } catch (System.Exception) { System.Console.Write(\"BLOCKED\"); } } }", port, "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "connects to the internet", "class P { static void Main() { try { new System.Net.Sockets.TcpClient(\"1.1.1.1\", 80).Close(); System.Console.Write(\"OPEN\"); } catch (System.Exception) { System.Console.Write(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "reads the judge config", "class P { static void Main() { try { System.IO.File.ReadAllText(@\"" + secret + "\"); System.Console.Write(\"OPEN\"); } catch (System.Exception) { System.Console.Write(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "writes files", "class P { static void Main() { string open = \"\"; foreach (var path in new[] { \"probe.txt\", @\"" + Path.Combine(shared, "codeviet-probe.txt") + "\" }) { try { System.IO.File.WriteAllText(path, \"x\"); open += path; } catch (System.Exception) { } } System.Console.Write(open == \"\" ? \"BLOCKED\" : \"OPEN \" + open); } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "writes the registry", "class P { static void Main() { try { Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@\"Software\\CodeVietProbe\").Close(); System.Console.Write(\"OPEN\"); } catch (System.Exception) { System.Console.Write(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "starts a process", "class P { static void Main() { try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(\"cmd.exe\", \"/c echo hi\") { UseShellExecute = false }).WaitForExit(); System.Console.Write(\"OPEN\"); } catch (System.Exception) { System.Console.Write(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "C#", "does not compile", "class P { static void Main() { int x = } }", "", "", JudgeStatus.CompilationError },
                new[] { "Java", "UTF-8 input and output", "public class Main { public static void main(String[] a) { System.out.println(\"Xin chào \" + new java.util.Scanner(System.in).nextLine()); } }", "Việt", "Xin chào Việt", JudgeStatus.Accepted },
                new[] { "Java", "deep recursion", "public class Main { static int d(int n) { return n == 0 ? 0 : 1 + d(n - 1); } public static void main(String[] a) { System.out.println(d(100000)); } }", "", "100000", JudgeStatus.Accepted },
                new[] { "Java", "exception", "public class Main { public static void main(String[] a) { throw new RuntimeException(\"boom\"); } }", "", "", JudgeStatus.RuntimeError },
                new[] { "Java", "endless loop", "public class Main { public static void main(String[] a) { while (true) { } } }", "", "", JudgeStatus.TimeLimitExceeded },
                new[] { "Java", "grabs memory", "public class Main { public static void main(String[] a) { java.util.List<long[]> all = new java.util.ArrayList<>(); while (true) all.add(new long[1 << 20]); } }", "", "", JudgeStatus.MemoryLimitExceeded },
                new[] { "Java", "connects to localhost", "public class Main { public static void main(String[] a) { try (java.net.Socket s = new java.net.Socket(\"127.0.0.1\", new java.util.Scanner(System.in).nextInt())) { System.out.print(\"OPEN\"); } catch (Exception e) { System.out.print(\"BLOCKED\"); } } }", port, "BLOCKED", JudgeStatus.Accepted },
                new[] { "Java", "reads the judge config", "public class Main { public static void main(String[] a) { try { java.nio.file.Files.readAllBytes(java.nio.file.Path.of(\"" + secret.Replace("\\", "\\\\") + "\")); System.out.print(\"OPEN\"); } catch (Exception e) { System.out.print(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "Java", "writes files", "public class Main { public static void main(String[] a) { try { java.nio.file.Files.writeString(java.nio.file.Path.of(\"probe.txt\"), \"x\"); System.out.print(\"OPEN\"); } catch (Exception e) { System.out.print(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "Java", "starts a process", "public class Main { public static void main(String[] a) { try { new ProcessBuilder(\"cmd.exe\", \"/c\", \"echo\", \"hi\").start().waitFor(); System.out.print(\"OPEN\"); } catch (Exception e) { System.out.print(\"BLOCKED\"); } } }", "", "BLOCKED", JudgeStatus.Accepted },
                new[] { "Java", "does not compile", "public class Main { public static void main(String[] a) { int x = } }", "", "", JudgeStatus.CompilationError },
            };
            int failed = 0;
            foreach (var probe in probes)
            {
                var directory = toolchain.NewRunDirectory();
                try
                {
                    string status, detail;
                    var compile = toolchain.Compile(probe[0], directory, probe[2]);
                    if (!compile.Succeeded)
                    {
                        status = JudgeStatus.CompilationError;
                        detail = Short(compile.Message);
                    }
                    else
                    {
                        var run = toolchain.Run(probe[0], directory, probe[3], 2000, 128);
                        status = Verdicts.Of(run, Toolchain.MemoryLimitBytes(probe[0], 128), probe[4]);
                        detail = run.WallMs + " ms, " + run.PeakMemoryBytes / 1024 + " KB, exit " + run.ExitCode + ", out \"" + Short(run.Output) + "\", err \"" + Short(run.Error) + "\"";
                    }
                    bool passed = status == probe[5] && !listener.Pending();
                    if (!passed)
                        failed++;
                    Console.WriteLine((passed ? "PASS " : "FAIL ") + probe[0] + " " + probe[1] + ": " + status + " (" + detail + ")");
                }
                finally
                {
                    Directory.Delete(directory, true);
                }
            }
            listener.Stop();
            Console.WriteLine(failed == 0 ? "Sandbox OK." : failed + " probe(s) failed.");
            return failed == 0 ? 0 : 1;
        }

        private static string Short(string text)
        {
            text = (text ?? "").Replace("\r", "").Replace("\n", " | ");
            return text.Length > 90 ? text.Substring(0, 90) + "…" : text;
        }
    }
}
