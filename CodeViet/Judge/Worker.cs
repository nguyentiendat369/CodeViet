using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web.Script.Serialization;
using CodeViet.Models;

namespace CodeViet.Judge
{
    // Takes trial runs and submissions from the database one at a time, one of each per pass, so a steady stream
    // of trial runs cannot hold back submissions. Run a single worker; it resets unfinished work when it starts.
    internal sealed class Worker
    {
        private const int KeptChars = 4000;
        private readonly Toolchain toolchain;
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["CodeVietDb"].ConnectionString;
        private DateTime nextCleanup = DateTime.MinValue;

        public Worker(Toolchain toolchain)
        {
            this.toolchain = toolchain;
        }

        public int Run()
        {
            Log("Máy chấm CodeViet đang chạy. Nhấn Ctrl+C để dừng.");
            Log(toolchain.Describe());
            WaitForSchema();
            Execute("UPDATE dbo.Submissions SET Status = @waiting WHERE Status = @judging; UPDATE dbo.CodeRuns SET Status = @waiting WHERE Status = @judging;");
            foreach (var leftover in Directory.GetDirectories(toolchain.RunsDirectory))
                Delete(leftover);
            while (true)
            {
                try
                {
                    bool judgedRun = JudgeNextRun();
                    bool judgedSubmission = JudgeNextSubmission();
                    if (judgedRun || judgedSubmission)
                        continue;
                    if (DateTime.UtcNow >= nextCleanup)
                    {
                        Execute("DELETE FROM dbo.CodeRuns WHERE CreatedAt < DATEADD(HOUR, -1, GETUTCDATE()) AND Status NOT IN (@waiting, @judging);");
                        nextCleanup = DateTime.UtcNow.AddMinutes(10);
                    }
                    Thread.Sleep(500);
                }
                catch (SqlException e)
                {
                    Log("Không kết nối được CSDL: " + e.Message);
                    Thread.Sleep(5000);
                }
            }
        }

        private bool JudgeNextRun()
        {
            var claimed = Claim("dbo.CodeRuns", "CodeRunId");
            if (claimed == null)
                return false;
            var outcome = Judge(claimed.Item2, claimed.Item3, sampleOnly: true);
            var results = outcome.Results.Select(x => new Dictionary<string, object>
            {
                ["status"] = x.Status,
                ["label"] = JudgeStatus.Label(x.Status),
                ["input"] = x.Test.Input,
                ["expected"] = x.Test.Expected,
                ["output"] = Keep(x.Run.Output),
                ["error"] = Keep(x.Run.Error),
                ["timeMs"] = x.Run.WallMs,
                ["memoryKb"] = x.Run.PeakMemoryBytes / 1024,
            }).ToList();
            Execute(
                "UPDATE dbo.CodeRuns SET Status = @status, Message = @message, ResultsJson = @results WHERE CodeRunId = @id;",
                new SqlParameter("@id", claimed.Item1),
                new SqlParameter("@status", outcome.Status),
                new SqlParameter("@message", (object)outcome.Message ?? DBNull.Value),
                new SqlParameter("@results", new JavaScriptSerializer().Serialize(results))
            );
            Log("Chạy thử #" + claimed.Item1 + ": " + Summary(outcome));
            return true;
        }

        private bool JudgeNextSubmission()
        {
            var claimed = Claim("dbo.Submissions", "SubmissionId");
            if (claimed == null)
                return false;
            var outcome = Judge(claimed.Item2, claimed.Item3, sampleOnly: false);
            int passed = outcome.Results.Count(x => x.Status == JudgeStatus.Accepted);
            object score = outcome.Status == JudgeStatus.SystemError ? (object)DBNull.Value
                : outcome.Results.Count == 0 ? 0m : Math.Round(100m * passed / outcome.Results.Count, 2);
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction())
            {
                Command(connection, transaction, "DELETE FROM dbo.SubmissionResults WHERE SubmissionId = @id;", new SqlParameter("@id", claimed.Item1)).ExecuteNonQuery();
                foreach (var result in outcome.Results)
                {
                    Command(connection, transaction,
                        "INSERT dbo.SubmissionResults (SubmissionId, TestCaseId, Status, ActualOutput, ExecutionTimeMs, MemoryUsedKb) VALUES (@id, @test, @status, @output, @time, @memory);",
                        new SqlParameter("@id", claimed.Item1),
                        new SqlParameter("@test", result.Test.Id),
                        new SqlParameter("@status", result.Status),
                        new SqlParameter("@output", Keep(result.Run.Output)),
                        new SqlParameter("@time", result.Run.WallMs),
                        new SqlParameter("@memory", result.Run.PeakMemoryBytes / 1024)
                    ).ExecuteNonQuery();
                }
                Command(connection, transaction,
                    "UPDATE dbo.Submissions SET Status = @status, Score = @score, JudgeMessage = @message WHERE SubmissionId = @id;",
                    new SqlParameter("@id", claimed.Item1),
                    new SqlParameter("@status", outcome.Status),
                    new SqlParameter("@score", score),
                    new SqlParameter("@message", (object)outcome.Message ?? DBNull.Value)
                ).ExecuteNonQuery();
                transaction.Commit();
            }
            Log("Bài nộp #" + claimed.Item1 + ": " + Summary(outcome));
            return true;
        }

        // Marks the oldest waiting row as being judged and returns its id, exercise and source code.
        private Tuple<int, int, string> Claim(string table, string key)
        {
            using (var connection = Open())
            using (var command = Command(connection, null,
                "WITH next AS (SELECT TOP (1) " + key + ", ExerciseId, SourceCode, Status FROM " + table + " WITH (UPDLOCK, READPAST, ROWLOCK) WHERE Status = @waiting ORDER BY " + key + ") "
                + "UPDATE next SET Status = @judging OUTPUT inserted." + key + ", inserted.ExerciseId, inserted.SourceCode;"))
            using (var reader = command.ExecuteReader())
            {
                return reader.Read() ? Tuple.Create(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2)) : null;
            }
        }

        private Outcome Judge(int exerciseId, string source, bool sampleOnly)
        {
            var outcome = new Outcome();
            string directory = null;
            try
            {
                int timeLimitMs, memoryLimitMb;
                var tests = new List<TestCase>();
                using (var connection = Open())
                using (var command = Command(connection, null,
                    @"SELECT co.Language, e.TimeLimitMs, e.MemoryLimitMb FROM dbo.Exercises e
JOIN dbo.Lessons l ON l.LessonId = e.LessonId JOIN dbo.Chapters c ON c.ChapterId = l.ChapterId JOIN dbo.Courses co ON co.CourseId = c.CourseId
WHERE e.ExerciseId = @exercise;
SELECT TestCaseId, InputData, ExpectedOutput, IsSample FROM dbo.TestCases WHERE ExerciseId = @exercise ORDER BY SortOrder, TestCaseId;",
                    new SqlParameter("@exercise", exerciseId)))
                using (var reader = command.ExecuteReader())
                {
                    reader.Read();
                    outcome.Language = reader.GetString(0);
                    timeLimitMs = reader.GetInt32(1);
                    memoryLimitMb = reader.GetInt32(2);
                    reader.NextResult();
                    while (reader.Read())
                    {
                        if (!sampleOnly || reader.GetBoolean(3))
                            tests.Add(new TestCase { Id = reader.GetInt32(0), Input = reader.GetString(1), Expected = reader.GetString(2), IsSample = reader.GetBoolean(3) });
                    }
                }
                if (tests.Count == 0)
                    return outcome.Fail(JudgeStatus.SystemError, "Bài tập chưa có test để chấm.");
                var language = outcome.Language;
                directory = toolchain.NewRunDirectory();
                var compile = toolchain.Compile(language, directory, source);
                if (!compile.Succeeded)
                    return outcome.Fail(JudgeStatus.CompilationError, compile.Message);
                foreach (var test in tests)
                {
                    var run = toolchain.Run(language, directory, test.Input, timeLimitMs, memoryLimitMb);
                    outcome.Results.Add(new TestResult { Test = test, Run = run, Status = Verdicts.Of(run, Toolchain.MemoryLimitBytes(language, memoryLimitMb), test.Expected) });
                }
                var failed = outcome.Results.FirstOrDefault(x => x.Status != JudgeStatus.Accepted);
                outcome.Status = failed == null ? JudgeStatus.Accepted : failed.Status;
                // Only a sample test's error is kept: a hidden test's could reveal its input.
                var error = outcome.Results.FirstOrDefault(x => x.Status == JudgeStatus.RuntimeError && x.Test.IsSample);
                outcome.Message = error == null ? null : Keep(error.Run.Error);
                return outcome;
            }
            catch (Exception e) when (e is Win32Exception || e is IOException || e is UnauthorizedAccessException || e is InvalidOperationException)
            {
                Log("Lỗi khi chấm: " + e);
                outcome.Results.Clear();
                return outcome.Fail(JudgeStatus.SystemError, "Máy chấm gặp lỗi khi chạy code: " + e.Message);
            }
            finally
            {
                if (directory != null)
                    Delete(directory);
            }
        }

        // The web app upgrades the database when it starts; until then the tables this worker needs may be missing.
        private void WaitForSchema()
        {
            while (true)
            {
                try
                {
                    using (var connection = Open())
                    using (var command = Command(connection, null, "SELECT COUNT(*) FROM dbo.CodeVietSchemaVersions WHERE Version = 3;"))
                    {
                        if ((int)command.ExecuteScalar() == 1)
                            return;
                    }
                }
                catch (SqlException)
                {
                    // The database or the versions table does not exist yet.
                }
                Log("CSDL chưa được nâng cấp cho máy chấm. Hãy mở trang web một lần; thử lại sau 5 giây.");
                Thread.Sleep(5000);
            }
        }

        private void Execute(string sql, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = Command(connection, null, sql, parameters))
                command.ExecuteNonQuery();
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(connectionString);
            connection.Open();
            return connection;
        }

        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql, params SqlParameter[] parameters)
        {
            var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@waiting", JudgeStatus.Waiting);
            command.Parameters.AddWithValue("@judging", JudgeStatus.Judging);
            command.Parameters.AddRange(parameters);
            return command;
        }

        // Programs on Windows end lines with \r\n; the stored text uses \n like the expected outputs.
        private static string Keep(string text)
        {
            text = (text ?? "").Replace("\r\n", "\n");
            return text.Length > KeptChars ? text.Substring(0, KeptChars) + " …" : text;
        }

        private static string Summary(Outcome outcome)
        {
            var passed = outcome.Results.Count(x => x.Status == JudgeStatus.Accepted);
            var slowest = outcome.Results.Count == 0 ? 0 : outcome.Results.Max(x => x.Run.WallMs);
            return outcome.Language + " · " + JudgeStatus.Label(outcome.Status) + " · " + passed + "/" + outcome.Results.Count + " test · " + slowest + " ms";
        }

        private static void Delete(string directory)
        {
            try
            {
                Directory.Delete(directory, true);
            }
            catch (IOException)
            {
                // Still held by a program being torn down; removed when the worker next starts.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        private static void Log(string message)
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  " + message);
        }

        private sealed class TestCase
        {
            public int Id { get; set; }
            public string Input { get; set; }
            public string Expected { get; set; }
            public bool IsSample { get; set; }
        }

        private sealed class TestResult
        {
            public TestCase Test { get; set; }
            public RunResult Run { get; set; }
            public string Status { get; set; }
        }

        private sealed class Outcome
        {
            public string Status { get; set; }
            public string Message { get; set; }
            public string Language { get; set; }
            public List<TestResult> Results { get; } = new List<TestResult>();

            public Outcome Fail(string status, string message)
            {
                Status = status;
                Message = message;
                return this;
            }
        }
    }
}
