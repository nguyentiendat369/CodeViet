using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using CodeViet.Models;

namespace CodeViet.Controllers
{
    public class ExercisesController : BaseController
    {
        // Titles quote code such as List<int>, which request validation rejects; the view encodes q.
        [ValidateInput(false)]
        public ActionResult Index(string q, int? chapter, int? course)
        {
            if (
                course.HasValue && !Db.Courses.Any(x => x.CourseId == course.Value && x.IsPublished)
            )
                return HttpNotFound();
            if (chapter.HasValue)
            {
                var selectedChapter = Db.Chapters.Where(x =>
                    x.ChapterId == chapter.Value && x.IsPublished && x.Course.IsPublished
                );
                if (course.HasValue)
                    selectedChapter = selectedChapter.Where(x => x.CourseId == course.Value);
                if (!selectedChapter.Any())
                    return HttpNotFound();
            }
            var query = Db.Exercises.Where(x =>
                x.IsPublished
                && x.Lesson.IsPublished
                && x.Lesson.Chapter.IsPublished
                && x.Lesson.Chapter.Course.IsPublished
            );
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.Title.Contains(q));
            if (course.HasValue)
                query = query.Where(x => x.Lesson.Chapter.CourseId == course.Value);
            if (chapter.HasValue)
                query = query.Where(x => x.Lesson.ChapterId == chapter.Value);
            ViewBag.Query = q;
            ViewBag.SelectedChapter = chapter;
            ViewBag.SelectedCourse = course;
            ViewBag.Courses = Db
                .Courses.Where(x => x.IsPublished)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.CourseId)
                .ToList();
            var chapters = Db.Chapters.Where(x => x.IsPublished && x.Course.IsPublished);
            if (course.HasValue)
                chapters = chapters.Where(x => x.CourseId == course.Value);
            ViewBag.Chapters = chapters
                .OrderBy(x => x.Course.SortOrder)
                .ThenBy(x => x.SortOrder)
                .ToList();
            return View(ExerciseCards(query));
        }

        // Cards show titles and course labels only, so statements, starter code and lesson text stay in the database.
        private static System.Collections.Generic.List<Exercise> ExerciseCards(IQueryable<Exercise> query)
        {
            return query
                .OrderBy(x => x.ExerciseId)
                .Select(x => new
                {
                    x.ExerciseId,
                    x.LessonId,
                    x.Title,
                    LessonTitle = x.Lesson.Title,
                    x.Lesson.ChapterId,
                    ChapterTitle = x.Lesson.Chapter.Title,
                    x.Lesson.Chapter.CourseId,
                    CourseTitle = x.Lesson.Chapter.Course.Title,
                    CourseLanguage = x.Lesson.Chapter.Course.Language,
                    CourseLevel = x.Lesson.Chapter.Course.Level,
                })
                .ToList()
                .Select(x => new Exercise
                {
                    ExerciseId = x.ExerciseId,
                    LessonId = x.LessonId,
                    Title = x.Title,
                    IsPublished = true,
                    Lesson = new Lesson
                    {
                        LessonId = x.LessonId,
                        ChapterId = x.ChapterId,
                        Title = x.LessonTitle,
                        Chapter = new Chapter
                        {
                            ChapterId = x.ChapterId,
                            CourseId = x.CourseId,
                            Title = x.ChapterTitle,
                            Course = new Course
                            {
                                CourseId = x.CourseId,
                                Title = x.CourseTitle,
                                Language = x.CourseLanguage,
                                Level = x.CourseLevel,
                            },
                        },
                    },
                })
                .ToList();
        }

        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
                return RedirectToAction("Index");
            var exercise = Db
                .Exercises.Include(x => x.Lesson.Chapter.Course)
                .SingleOrDefault(x =>
                    x.ExerciseId == id
                    && x.IsPublished
                    && x.Lesson.IsPublished
                    && x.Lesson.Chapter.IsPublished
                    && x.Lesson.Chapter.Course.IsPublished
                );
            if (exercise == null)
                return HttpNotFound();
            var history = new System.Collections.Generic.List<Submission>();
            if (Request.IsAuthenticated)
            {
                int uid = CurrentUser.UserId;
                history = Db
                    .Submissions.Where(x => x.UserId == uid && x.ExerciseId == id)
                    .OrderByDescending(x => x.SubmittedAt)
                    .Take(10)
                    .ToList();
            }
            return View(
                new ExercisePage
                {
                    Exercise = exercise,
                    Samples = Db
                        .TestCases.Where(x => x.ExerciseId == id && x.IsSample)
                        .OrderBy(x => x.SortOrder)
                        .ToList(),
                    SourceCode = history.Count > 0 ? history[0].SourceCode : exercise.StarterCode,
                    History = history,
                }
            );
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult Submit(SubmitModel model)
        {
            if (
                !Db.Exercises.Any(x =>
                    x.ExerciseId == model.ExerciseId
                    && x.IsPublished
                    && x.Lesson.IsPublished
                    && x.Lesson.Chapter.IsPublished
                    && x.Lesson.Chapter.Course.IsPublished
                )
            )
                return HttpNotFound();
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.SourceCode))
            {
                TempData["Error"] = "Nhập code hợp lệ, tối đa 20.000 ký tự, trước khi lưu bài nộp.";
                return RedirectToAction("Details", new { id = model.ExerciseId });
            }
            int uid = CurrentUser.UserId;
            // One learner cannot fill the judge's queue.
            if (Db.Submissions.Count(x => x.UserId == uid && (x.Status == JudgeStatus.Waiting || x.Status == JudgeStatus.Judging)) >= 3)
            {
                TempData["Error"] = "Bạn đang có 3 bài chờ chấm. Đợi máy chấm xong rồi nộp tiếp.";
                return RedirectToAction("Details", new { id = model.ExerciseId });
            }
            Db.Submissions.Add(
                new Submission
                {
                    ExerciseId = model.ExerciseId,
                    UserId = uid,
                    SourceCode = model.SourceCode,
                    Status = JudgeStatus.Waiting,
                    Score = null,
                    SubmittedAt = DateTime.UtcNow,
                }
            );
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bài nộp. Máy chấm đang chạy code của bạn với mọi test, kể cả test ẩn.";
            return RedirectToAction("Details", new { id = model.ExerciseId });
        }

        // "Chạy thử": the judge worker runs the code on the sample tests, and the page polls RunResult.
        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult Run(SubmitModel model)
        {
            if (
                !Db.Exercises.Any(x =>
                    x.ExerciseId == model.ExerciseId
                    && x.IsPublished
                    && x.Lesson.IsPublished
                    && x.Lesson.Chapter.IsPublished
                    && x.Lesson.Chapter.Course.IsPublished
                )
            )
                return HttpNotFound();
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.SourceCode))
            {
                Response.StatusCode = 400;
                return Json(new { error = "Nhập code hợp lệ, tối đa 20.000 ký tự, trước khi chạy thử." });
            }
            int uid = CurrentUser.UserId;
            // A new run replaces the learner's runs the judge has not started.
            Db.CodeRuns.RemoveRange(Db.CodeRuns.Where(x => x.UserId == uid && x.Status == JudgeStatus.Waiting));
            var run = new CodeRun
            {
                UserId = uid,
                ExerciseId = model.ExerciseId,
                SourceCode = model.SourceCode,
                Status = JudgeStatus.Waiting,
                CreatedAt = DateTime.UtcNow,
            };
            Db.CodeRuns.Add(run);
            Db.SaveChanges();
            return Json(new { url = Url.Action("RunResult", new { id = run.CodeRunId }) });
        }

        [Authorize]
        public ActionResult RunResult(int id)
        {
            int uid = CurrentUser.UserId;
            var run = Db
                .CodeRuns.Where(x => x.CodeRunId == id && x.UserId == uid)
                .Select(x => new { x.Status, x.Message, x.ResultsJson })
                .SingleOrDefault();
            if (run == null)
                return HttpNotFound();
            return Json(
                new
                {
                    status = run.Status,
                    label = JudgeStatus.Label(run.Status),
                    tone = JudgeStatus.Tone(run.Status),
                    pending = JudgeStatus.IsPending(run.Status),
                    message = run.Message,
                    results = run.ResultsJson == null ? null : new JavaScriptSerializer().DeserializeObject(run.ResultsJson),
                },
                JsonRequestBehavior.AllowGet
            );
        }
    }
}
