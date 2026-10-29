using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;

namespace CodeViet.Controllers
{
    public class LearnController : BaseController
    {
        public ActionResult Index()
        {
            return RedirectToAction("Lesson");
        }

        public ActionResult Lesson(int? id)
        {
            var published = Db
                .Lessons.Include(x => x.Chapter.Course)
                .Where(x => x.IsPublished && x.Chapter.IsPublished && x.Chapter.Course.IsPublished);
            var lesson = id.HasValue
                ? published.SingleOrDefault(x => x.LessonId == id.Value)
                : published
                    .OrderBy(x => x.Chapter.Course.SortOrder)
                    .ThenBy(x => x.Chapter.CourseId)
                    .ThenBy(x => x.Chapter.SortOrder)
                    .ThenBy(x => x.ChapterId)
                    .ThenBy(x => x.SortOrder)
                    .ThenBy(x => x.LessonId)
                    .FirstOrDefault();
            if (lesson == null && !id.HasValue)
                return RedirectToAction("Index", "Courses");
            if (lesson == null)
                return HttpNotFound();
            int courseId = lesson.Chapter.CourseId;
            var lessons = CourseLessons(published, courseId);
            var done = new HashSet<int>();
            if (Request.IsAuthenticated)
            {
                int uid = CurrentUser.UserId;
                done = new HashSet<int>(
                    Db.LessonProgress.Where(x =>
                            x.UserId == uid
                            && x.IsCompleted
                            && x.Lesson.IsPublished
                            && x.Lesson.Chapter.IsPublished
                            && x.Lesson.Chapter.CourseId == courseId
                        )
                        .Select(x => x.LessonId)
                );
            }
            return View(
                new LessonPage
                {
                    Course = lesson.Chapter.Course,
                    Lesson = lesson,
                    AllLessons = lessons,
                    Exercises = Db
                        .Exercises.Where(x => x.LessonId == lesson.LessonId && x.IsPublished)
                        .OrderBy(x => x.ExerciseId)
                        .ToList(),
                    Completed = done,
                }
            );
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult Complete(int id)
        {
            if (
                !Db.Lessons.Any(x =>
                    x.LessonId == id
                    && x.IsPublished
                    && x.Chapter.IsPublished
                    && x.Chapter.Course.IsPublished
                )
            )
                return HttpNotFound();
            int uid = CurrentUser.UserId;
            var progress = Db.LessonProgress.Find(uid, id);
            if (progress == null)
            {
                progress = new LessonProgress { UserId = uid, LessonId = id };
                Db.LessonProgress.Add(progress);
            }
            progress.IsCompleted = true;
            progress.CompletedAt = DateTime.UtcNow;
            try
            {
                Db.SaveChanges();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                using (var verify = new CodeVietDb())
                {
                    if (
                        !verify.LessonProgress.Any(x =>
                            x.UserId == uid && x.LessonId == id && x.IsCompleted
                        )
                    )
                        throw;
                }
            }
            TempData["Success"] = "Đã lưu tiến độ bài học của bạn.";
            return RedirectToAction("Lesson", new { id });
        }

        // The sidebar and pager need only ids, titles and chapters, so the other lessons' text stays in the database.
        // Lessons of one chapter share one Chapter object because the sidebar groups by it.
        private static List<Lesson> CourseLessons(IQueryable<Lesson> published, int courseId)
        {
            var rows = published
                .Where(x => x.Chapter.CourseId == courseId)
                .OrderBy(x => x.Chapter.SortOrder)
                .ThenBy(x => x.ChapterId)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.LessonId)
                .Select(x => new
                {
                    x.LessonId,
                    x.ChapterId,
                    x.Title,
                    x.SortOrder,
                    ChapterTitle = x.Chapter.Title,
                    ChapterSortOrder = x.Chapter.SortOrder,
                })
                .ToList();
            var chapters = rows.GroupBy(x => x.ChapterId)
                .ToDictionary(
                    g => g.Key,
                    g => new Chapter
                    {
                        ChapterId = g.Key,
                        CourseId = courseId,
                        Title = g.First().ChapterTitle,
                        SortOrder = g.First().ChapterSortOrder,
                        IsPublished = true,
                    }
                );
            return rows.Select(x => new Lesson
                {
                    LessonId = x.LessonId,
                    ChapterId = x.ChapterId,
                    Chapter = chapters[x.ChapterId],
                    Title = x.Title,
                    SortOrder = x.SortOrder,
                    IsPublished = true,
                })
                .ToList();
        }
    }
}
