using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;

namespace CodeViet.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {
        public ActionResult Schema()
        {
            var context = (
                (System.Data.Entity.Infrastructure.IObjectContextAdapter)Db
            ).ObjectContext;
            return File(
                System.Text.Encoding.UTF8.GetBytes(context.CreateDatabaseScript()),
                "application/sql",
                "CodeViet-schema.sql"
            );
        }

        public ActionResult Index()
        {
            return View(
                new AdminPage
                {
                    Courses = Db.Courses.OrderBy(x => x.SortOrder).ThenBy(x => x.CourseId).ToList(),
                    Chapters = Db
                        .Chapters.Include(x => x.Course)
                        .OrderBy(x => x.Course.SortOrder)
                        .ThenBy(x => x.SortOrder)
                        .ToList(),
                    Lessons = Db
                        .Lessons.Include(x => x.Chapter.Course)
                        .OrderBy(x => x.Chapter.Course.SortOrder)
                        .ThenBy(x => x.Chapter.SortOrder)
                        .ThenBy(x => x.SortOrder)
                        .ToList(),
                    Exercises = Db
                        .Exercises.Include(x => x.Lesson.Chapter.Course)
                        .OrderBy(x => x.ExerciseId)
                        .ToList(),
                    Users = Db.Users.Count(),
                    Submissions = Db.Submissions.Count(),
                }
            );
        }

        [HttpGet]
        public ActionResult Course(int? id)
        {
            var model = id.HasValue
                ? Db.Courses.Find(id.Value)
                : new Course
                {
                    SortOrder = Db.Courses.Any() ? Db.Courses.Max(x => x.SortOrder) + 1 : 1,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Course(
            [Bind(
                Include = "CourseId,Slug,Title,Language,Description,Level,Prerequisites,ReferenceTitle,ReferenceUrl,ReferenceNote,SortOrder,IsPublished"
            )]
                Course model
        )
        {
            if (model.Language != "C#" && model.Language != "Java")
                ModelState.AddModelError("Language", "Chọn ngôn ngữ C# hoặc Java.");
            if (
                model.SortOrder < 1
                || Db.Courses.Any(x =>
                    x.SortOrder == model.SortOrder && x.CourseId != model.CourseId
                )
            )
                ModelState.AddModelError(
                    "SortOrder",
                    "Thứ tự phải lớn hơn 0 và không trùng học phần khác."
                );
            if (Db.Courses.Any(x => x.Slug == model.Slug && x.CourseId != model.CourseId))
                ModelState.AddModelError("Slug", "Mã học phần này đã được sử dụng.");
            Uri reference;
            if (
                !string.IsNullOrWhiteSpace(model.ReferenceUrl)
                && (
                    !Uri.TryCreate(model.ReferenceUrl, UriKind.Absolute, out reference)
                    || (
                        reference.Scheme != Uri.UriSchemeHttp
                        && reference.Scheme != Uri.UriSchemeHttps
                    )
                )
            )
                ModelState.AddModelError(
                    "ReferenceUrl",
                    "Liên kết tham khảo phải bắt đầu bằng http:// hoặc https://."
                );
            var entity = model.CourseId == 0 ? new Course() : Db.Courses.Find(model.CourseId);
            if (entity == null)
                return HttpNotFound();
            if (entity.CourseId != 0 && entity.Slug != model.Slug)
                ModelState.AddModelError(
                    "Slug",
                    "Mã học phần được giữ cố định để bảo toàn dữ liệu khởi tạo."
                );
            if (entity.CourseId != 0 && entity.Language != model.Language)
                ModelState.AddModelError(
                    "Language",
                    "Ngôn ngữ học phần được giữ cố định để bảo toàn bài học và lịch sử bài nộp."
                );
            if (!ModelState.IsValid)
                return View(model);
            entity.Slug = model.Slug;
            entity.Title = model.Title;
            entity.Language = model.Language;
            entity.Description = model.Description;
            entity.Level = model.Level;
            entity.Prerequisites = model.Prerequisites;
            entity.ReferenceTitle = model.ReferenceTitle;
            entity.ReferenceUrl = model.ReferenceUrl;
            entity.ReferenceNote = model.ReferenceNote;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.CourseId == 0)
                Db.Courses.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu học phần.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Chapter(int? id, int? course)
        {
            int courseId =
                course.HasValue && Db.Courses.Any(x => x.CourseId == course.Value)
                    ? course.Value
                    : Db.Courses.OrderBy(x => x.SortOrder).Select(x => x.CourseId).FirstOrDefault();
            var model = id.HasValue
                ? Db.Chapters.Find(id.Value)
                : new Chapter
                {
                    CourseId = courseId,
                    SortOrder =
                        Db.Chapters.Where(x => x.CourseId == courseId)
                            .Select(x => (int?)x.SortOrder)
                            .Max()
                            .GetValueOrDefault() + 1,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            ViewBag.Courses = new SelectList(
                Db.Courses.OrderBy(x => x.SortOrder).ToList(),
                "CourseId",
                "Title",
                model.CourseId
            );
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Chapter(
            [Bind(Include = "ChapterId,CourseId,Title,SortOrder,IsPublished")] Chapter model
        )
        {
            var entity = model.ChapterId == 0 ? new Chapter() : Db.Chapters.Find(model.ChapterId);
            if (entity == null)
                return HttpNotFound();
            if (model.SortOrder < 1)
                ModelState.AddModelError("SortOrder", "Thứ tự phải lớn hơn 0.");
            if (!Db.Courses.Any(x => x.CourseId == model.CourseId))
                ModelState.AddModelError("CourseId", "Chọn học phần hợp lệ.");
            if (
                Db.Chapters.Any(x =>
                    x.CourseId == model.CourseId
                    && x.SortOrder == model.SortOrder
                    && x.ChapterId != model.ChapterId
                )
            )
                ModelState.AddModelError("SortOrder", "Thứ tự này đã được sử dụng trong học phần.");
            if (
                entity.ChapterId != 0
                && entity.CourseId != model.CourseId
                && Db.Lessons.Any(x => x.ChapterId == entity.ChapterId)
            )
            {
                var originalLanguage = Db
                    .Courses.Where(x => x.CourseId == entity.CourseId)
                    .Select(x => x.Language)
                    .FirstOrDefault();
                var destinationLanguage = Db
                    .Courses.Where(x => x.CourseId == model.CourseId)
                    .Select(x => x.Language)
                    .FirstOrDefault();
                if (destinationLanguage != null && originalLanguage != destinationLanguage)
                    ModelState.AddModelError(
                        "CourseId",
                        "Chương đã có bài học không thể chuyển sang ngôn ngữ khác. Hãy tạo chương mới."
                    );
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(
                    Db.Courses.OrderBy(x => x.SortOrder).ToList(),
                    "CourseId",
                    "Title",
                    model.CourseId
                );
                return View(model);
            }
            entity.Title = model.Title;
            entity.CourseId = model.CourseId;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.ChapterId == 0)
                Db.Chapters.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu chương học.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Lesson(int? id)
        {
            ViewBag.Chapters = ChapterOptions(null);
            var model = id.HasValue
                ? Db.Lessons.Find(id)
                : new Lesson { SortOrder = 1, IsPublished = false };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Lesson(
            [Bind(
                Include = "LessonId,ChapterId,Title,ContentHtml,SampleCode,SortOrder,IsPublished"
            )]
                Lesson model
        )
        {
            var entity = model.LessonId == 0 ? new Lesson() : Db.Lessons.Find(model.LessonId);
            if (entity == null)
                return HttpNotFound();
            if (!Db.Chapters.Any(x => x.ChapterId == model.ChapterId))
                ModelState.AddModelError("ChapterId", "Chọn chương hợp lệ.");
            if (
                model.SortOrder < 1
                || Db.Lessons.Any(x =>
                    x.ChapterId == model.ChapterId
                    && x.SortOrder == model.SortOrder
                    && x.LessonId != model.LessonId
                )
            )
                ModelState.AddModelError(
                    "SortOrder",
                    "Thứ tự phải lớn hơn 0 và không trùng trong chương."
                );
            if (entity.LessonId != 0 && entity.ChapterId != model.ChapterId)
            {
                var originalLanguage = Db
                    .Chapters.Where(x => x.ChapterId == entity.ChapterId)
                    .Select(x => x.Course.Language)
                    .FirstOrDefault();
                var destinationLanguage = Db
                    .Chapters.Where(x => x.ChapterId == model.ChapterId)
                    .Select(x => x.Course.Language)
                    .FirstOrDefault();
                if (destinationLanguage != null && originalLanguage != destinationLanguage)
                    ModelState.AddModelError(
                        "ChapterId",
                        "Bài học không thể chuyển sang ngôn ngữ khác. Hãy tạo bài học mới với mã nguồn phù hợp."
                    );
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Chapters = ChapterOptions(model.ChapterId);
                return View(model);
            }
            entity.Title = model.Title;
            entity.ChapterId = model.ChapterId;
            entity.ContentHtml = model.ContentHtml;
            entity.SampleCode = model.SampleCode;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.LessonId == 0)
                Db.Lessons.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bài học.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Exercise(int? id)
        {
            ViewBag.Lessons = LessonOptions(null);
            var model = id.HasValue
                ? Db.Exercises.Find(id)
                : new Exercise
                {
                    TimeLimitMs = 2000,
                    MemoryLimitMb = 128,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Exercise(
            [Bind(
                Include = "ExerciseId,LessonId,Title,Statement,StarterCode,TimeLimitMs,MemoryLimitMb,IsPublished"
            )]
                Exercise model
        )
        {
            var entity =
                model.ExerciseId == 0 ? new Exercise() : Db.Exercises.Find(model.ExerciseId);
            if (entity == null)
                return HttpNotFound();
            if (!Db.Lessons.Any(x => x.LessonId == model.LessonId))
                ModelState.AddModelError("LessonId", "Chọn bài học hợp lệ.");
            if (
                model.IsPublished
                && (
                    model.ExerciseId == 0
                    || !Db.TestCases.Any(x => x.ExerciseId == model.ExerciseId)
                )
            )
                ModelState.AddModelError(
                    "IsPublished",
                    "Lưu bản nháp và thêm bộ kiểm thử trước khi xuất bản."
                );
            if (entity.ExerciseId != 0 && entity.LessonId != model.LessonId)
            {
                var originalLanguage = Db
                    .Lessons.Where(x => x.LessonId == entity.LessonId)
                    .Select(x => x.Chapter.Course.Language)
                    .FirstOrDefault();
                var destinationLanguage = Db
                    .Lessons.Where(x => x.LessonId == model.LessonId)
                    .Select(x => x.Chapter.Course.Language)
                    .FirstOrDefault();
                if (destinationLanguage != null && originalLanguage != destinationLanguage)
                    ModelState.AddModelError(
                        "LessonId",
                        "Bài tập không thể chuyển sang ngôn ngữ khác. Hãy tạo bài tập mới để giữ đúng mã nguồn và lịch sử bài nộp."
                    );
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Lessons = LessonOptions(model.LessonId);
                return View(model);
            }
            entity.LessonId = model.LessonId;
            entity.Title = model.Title;
            entity.Statement = model.Statement;
            entity.StarterCode = model.StarterCode;
            entity.TimeLimitMs = model.TimeLimitMs;
            entity.MemoryLimitMb = model.MemoryLimitMb;
            entity.IsPublished = model.IsPublished;
            if (entity.ExerciseId == 0)
                Db.Exercises.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bài tập.";
            return RedirectToAction("Index");
        }

        public ActionResult Tests(int id)
        {
            var exercise = Db.Exercises.Find(id);
            if (exercise == null)
                return HttpNotFound();
            ViewBag.Exercise = exercise;
            ViewBag.HasSubmissions = Db.Submissions.Any(x => x.ExerciseId == id);
            return View(
                Db.TestCases.Where(x => x.ExerciseId == id).OrderBy(x => x.SortOrder).ToList()
            );
        }

        [HttpGet]
        public ActionResult Test(int exerciseId, int? id)
        {
            if (!Db.Exercises.Any(x => x.ExerciseId == exerciseId))
                return HttpNotFound();
            if (!id.HasValue)
                return View(
                    new TestEditModel
                    {
                        ExerciseId = exerciseId,
                        SortOrder = Db.TestCases.Count(x => x.ExerciseId == exerciseId) + 1,
                    }
                );
            var test = Db.TestCases.SingleOrDefault(x =>
                x.TestCaseId == id && x.ExerciseId == exerciseId
            );
            if (test == null)
                return HttpNotFound();
            return View(
                new TestEditModel
                {
                    TestCaseId = test.TestCaseId,
                    ExerciseId = test.ExerciseId,
                    InputData = test.InputData,
                    ExpectedOutput = test.ExpectedOutput,
                    IsSample = test.IsSample,
                    SortOrder = test.SortOrder,
                }
            );
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Test(TestEditModel model)
        {
            if (!Db.Exercises.Any(x => x.ExerciseId == model.ExerciseId))
                return HttpNotFound();
            if (Db.Submissions.Any(x => x.ExerciseId == model.ExerciseId))
            {
                TempData["Error"] =
                    "Bộ kiểm thử đã có bài nộp được giữ ổn định. Tạo bài tập mới để thay đổi bộ test.";
                return RedirectToAction("Tests", new { id = model.ExerciseId });
            }
            if ((model.InputData ?? "").Length > 4000 || (model.ExpectedOutput ?? "").Length > 4000)
                ModelState.AddModelError("", "Dữ liệu mỗi test tối đa 4.000 ký tự.");
            if (
                Db.TestCases.Any(x =>
                    x.ExerciseId == model.ExerciseId
                    && x.SortOrder == model.SortOrder
                    && x.TestCaseId != model.TestCaseId
                )
            )
                ModelState.AddModelError("SortOrder", "Thứ tự test không được trùng.");
            if (!ModelState.IsValid)
                return View(model);
            var entity =
                model.TestCaseId == 0
                    ? new TestCase()
                    : Db.TestCases.SingleOrDefault(x =>
                        x.TestCaseId == model.TestCaseId && x.ExerciseId == model.ExerciseId
                    );
            if (entity == null)
                return HttpNotFound();
            entity.ExerciseId = model.ExerciseId;
            entity.InputData = model.InputData ?? "";
            entity.ExpectedOutput = model.ExpectedOutput ?? "";
            entity.IsSample = model.IsSample;
            entity.SortOrder = model.SortOrder;
            if (entity.TestCaseId == 0)
                Db.TestCases.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bộ kiểm thử.";
            return RedirectToAction("Tests", new { id = model.ExerciseId });
        }

        private SelectList ChapterOptions(int? selected)
        {
            var options = Db
                .Chapters.Include(x => x.Course)
                .OrderBy(x => x.Course.SortOrder)
                .ThenBy(x => x.SortOrder)
                .ToList()
                .Select(x => new
                {
                    x.ChapterId,
                    Title = x.Course.Language + " / " + x.Course.Title + " / " + x.Title,
                });
            return new SelectList(options, "ChapterId", "Title", selected);
        }

        private SelectList LessonOptions(int? selected)
        {
            var options = Db
                .Lessons.Include(x => x.Chapter.Course)
                .OrderBy(x => x.Chapter.Course.SortOrder)
                .ThenBy(x => x.Chapter.SortOrder)
                .ThenBy(x => x.SortOrder)
                .ToList()
                .Select(x => new
                {
                    x.LessonId,
                    Title = x.Chapter.Course.Language
                        + " / "
                        + x.Chapter.Course.Title
                        + " / "
                        + x.Title,
                });
            return new SelectList(options, "LessonId", "Title", selected);
        }
    }
}
