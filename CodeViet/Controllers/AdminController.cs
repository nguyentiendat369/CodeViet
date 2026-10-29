using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {
        readonly ContentRules rules;

        public AdminController()
        {
            rules = new ContentRules(Db);
        }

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
            var entity = model.CourseId == 0 ? new Course() : Db.Courses.Find(model.CourseId);
            if (entity == null)
                return HttpNotFound();
            AddErrors(rules.ForCourse(model, entity));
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
            AddErrors(rules.ForChapter(model, entity));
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
            AddErrors(rules.ForLesson(model, entity));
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
            AddErrors(rules.ForExercise(model, entity));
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
            ViewBag.HasSubmissions = rules.TestsLocked(id);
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
            if (rules.TestsLocked(model.ExerciseId))
            {
                TempData["Error"] =
                    "Bộ kiểm thử đã có bài nộp được giữ ổn định. Tạo bài tập mới để thay đổi bộ test.";
                return RedirectToAction("Tests", new { id = model.ExerciseId });
            }
            AddErrors(rules.ForTest(model));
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

        private void AddErrors(IEnumerable<RuleError> errors)
        {
            foreach (var error in errors)
                ModelState.AddModelError(error.Field, error.Message);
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
