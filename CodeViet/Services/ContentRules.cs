using System;
using System.Collections.Generic;
using System.Linq;
using CodeViet.Models;

namespace CodeViet.Services
{
    public sealed class RuleError
    {
        public RuleError(string field, string message)
        {
            Field = field;
            Message = message;
        }

        public string Field { get; }
        public string Message { get; }
    }

    // Rules an admin edit must pass before it is saved. Language and test locks protect lesson code
    // and submission history, so content never changes language and graded tests never change.
    public sealed class ContentRules
    {
        readonly CodeVietDb db;

        public ContentRules(CodeVietDb db)
        {
            this.db = db;
        }

        public IEnumerable<RuleError> ForCourse(Course model, Course existing)
        {
            if (model.Language != "C#" && model.Language != "Java")
                yield return new RuleError("Language", "Chọn ngôn ngữ C# hoặc Java.");
            if (
                model.SortOrder < 1
                || db.Courses.Any(x =>
                    x.SortOrder == model.SortOrder && x.CourseId != model.CourseId
                )
            )
                yield return new RuleError(
                    "SortOrder",
                    "Thứ tự phải lớn hơn 0 và không trùng học phần khác."
                );
            if (db.Courses.Any(x => x.Slug == model.Slug && x.CourseId != model.CourseId))
                yield return new RuleError("Slug", "Mã học phần này đã được sử dụng.");
            if (!string.IsNullOrWhiteSpace(model.ReferenceUrl) && !IsWebUrl(model.ReferenceUrl))
                yield return new RuleError(
                    "ReferenceUrl",
                    "Liên kết tham khảo phải bắt đầu bằng http:// hoặc https://."
                );
            if (existing.CourseId != 0 && existing.Slug != model.Slug)
                yield return new RuleError(
                    "Slug",
                    "Mã học phần được giữ cố định để bảo toàn dữ liệu khởi tạo."
                );
            if (existing.CourseId != 0 && existing.Language != model.Language)
                yield return new RuleError(
                    "Language",
                    "Ngôn ngữ học phần được giữ cố định để bảo toàn bài học và lịch sử bài nộp."
                );
        }

        public IEnumerable<RuleError> ForChapter(Chapter model, Chapter existing)
        {
            if (model.SortOrder < 1)
                yield return new RuleError("SortOrder", "Thứ tự phải lớn hơn 0.");
            if (!db.Courses.Any(x => x.CourseId == model.CourseId))
                yield return new RuleError("CourseId", "Chọn học phần hợp lệ.");
            if (
                db.Chapters.Any(x =>
                    x.CourseId == model.CourseId
                    && x.SortOrder == model.SortOrder
                    && x.ChapterId != model.ChapterId
                )
            )
                yield return new RuleError(
                    "SortOrder",
                    "Thứ tự này đã được sử dụng trong học phần."
                );
            if (
                existing.ChapterId != 0
                && existing.CourseId != model.CourseId
                && db.Lessons.Any(x => x.ChapterId == existing.ChapterId)
                && ChangesLanguage(CourseLanguage(existing.CourseId), CourseLanguage(model.CourseId))
            )
                yield return new RuleError(
                    "CourseId",
                    "Chương đã có bài học không thể chuyển sang ngôn ngữ khác. Hãy tạo chương mới."
                );
        }

        public IEnumerable<RuleError> ForLesson(Lesson model, Lesson existing)
        {
            if (!db.Chapters.Any(x => x.ChapterId == model.ChapterId))
                yield return new RuleError("ChapterId", "Chọn chương hợp lệ.");
            if (
                model.SortOrder < 1
                || db.Lessons.Any(x =>
                    x.ChapterId == model.ChapterId
                    && x.SortOrder == model.SortOrder
                    && x.LessonId != model.LessonId
                )
            )
                yield return new RuleError(
                    "SortOrder",
                    "Thứ tự phải lớn hơn 0 và không trùng trong chương."
                );
            if (
                existing.LessonId != 0
                && existing.ChapterId != model.ChapterId
                && ChangesLanguage(
                    ChapterLanguage(existing.ChapterId),
                    ChapterLanguage(model.ChapterId)
                )
            )
                yield return new RuleError(
                    "ChapterId",
                    "Bài học không thể chuyển sang ngôn ngữ khác. Hãy tạo bài học mới với mã nguồn phù hợp."
                );
        }

        public IEnumerable<RuleError> ForExercise(Exercise model, Exercise existing)
        {
            if (!db.Lessons.Any(x => x.LessonId == model.LessonId))
                yield return new RuleError("LessonId", "Chọn bài học hợp lệ.");
            if (
                model.IsPublished
                && (
                    model.ExerciseId == 0
                    || !db.TestCases.Any(x => x.ExerciseId == model.ExerciseId)
                )
            )
                yield return new RuleError(
                    "IsPublished",
                    "Lưu bản nháp và thêm bộ kiểm thử trước khi xuất bản."
                );
            if (
                existing.ExerciseId != 0
                && existing.LessonId != model.LessonId
                && ChangesLanguage(LessonLanguage(existing.LessonId), LessonLanguage(model.LessonId))
            )
                yield return new RuleError(
                    "LessonId",
                    "Bài tập không thể chuyển sang ngôn ngữ khác. Hãy tạo bài tập mới để giữ đúng mã nguồn và lịch sử bài nộp."
                );
        }

        public IEnumerable<RuleError> ForTest(TestEditModel model)
        {
            if ((model.InputData ?? "").Length > 4000 || (model.ExpectedOutput ?? "").Length > 4000)
                yield return new RuleError("", "Dữ liệu mỗi test tối đa 4.000 ký tự.");
            if (
                db.TestCases.Any(x =>
                    x.ExerciseId == model.ExerciseId
                    && x.SortOrder == model.SortOrder
                    && x.TestCaseId != model.TestCaseId
                )
            )
                yield return new RuleError("SortOrder", "Thứ tự test không được trùng.");
        }

        public bool TestsLocked(int exerciseId)
        {
            return db.Submissions.Any(x => x.ExerciseId == exerciseId);
        }

        static bool IsWebUrl(string url)
        {
            Uri reference;
            return Uri.TryCreate(url, UriKind.Absolute, out reference)
                && (reference.Scheme == Uri.UriSchemeHttp || reference.Scheme == Uri.UriSchemeHttps);
        }

        // A missing destination is reported by the "choose a valid parent" rule instead.
        static bool ChangesLanguage(string from, string to)
        {
            return to != null && from != to;
        }

        string CourseLanguage(int courseId)
        {
            return db.Courses.Where(x => x.CourseId == courseId).Select(x => x.Language).FirstOrDefault();
        }

        string ChapterLanguage(int chapterId)
        {
            return db
                .Chapters.Where(x => x.ChapterId == chapterId)
                .Select(x => x.Course.Language)
                .FirstOrDefault();
        }

        string LessonLanguage(int lessonId)
        {
            return db
                .Lessons.Where(x => x.LessonId == lessonId)
                .Select(x => x.Chapter.Course.Language)
                .FirstOrDefault();
        }
    }
}
