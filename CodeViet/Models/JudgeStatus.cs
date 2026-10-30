namespace CodeViet.Models
{
    // States of a submission or a trial run. The judge worker links this file, so both sides share the names.
    public static class JudgeStatus
    {
        public const string Waiting = "AwaitingJudge";
        public const string Judging = "Judging";
        public const string Accepted = "Accepted";
        public const string WrongAnswer = "WrongAnswer";
        public const string TimeLimitExceeded = "TimeLimitExceeded";
        public const string MemoryLimitExceeded = "MemoryLimitExceeded";
        public const string OutputLimitExceeded = "OutputLimitExceeded";
        public const string RuntimeError = "RuntimeError";
        public const string CompilationError = "CompilationError";
        public const string SystemError = "SystemError";

        public static bool IsPending(string status)
        {
            return status == Waiting || status == Judging;
        }

        public static string Label(string status)
        {
            switch (status)
            {
                case Waiting: return "Chờ chấm";
                case Judging: return "Đang chấm";
                case Accepted: return "Đạt yêu cầu";
                case WrongAnswer: return "Sai kết quả";
                case TimeLimitExceeded: return "Quá thời gian";
                case MemoryLimitExceeded: return "Quá bộ nhớ";
                case OutputLimitExceeded: return "In ra quá nhiều";
                case RuntimeError: return "Lỗi khi chạy";
                case CompilationError: return "Lỗi biên dịch";
                default: return "Lỗi máy chấm";
            }
        }

        // CSS modifier for the status badge.
        public static string Tone(string status)
        {
            return status == Accepted ? "accepted" : IsPending(status) ? "pending" : status == SystemError ? "system" : "failed";
        }
    }
}
