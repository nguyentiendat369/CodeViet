using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    public class CoursesController : BaseController
    {
        public ActionResult Index(string language)
        {
            if (!string.IsNullOrEmpty(language) && language != "C#" && language != "Java")
                return HttpNotFound();
            ViewBag.SelectedLanguage = string.IsNullOrEmpty(language) ? null : language;
            ViewBag.Languages = new[] { "C#", "Java" };
            var courses = CourseCatalog.Summaries(
                Db,
                Request.IsAuthenticated ? (int?)CurrentUser.UserId : null
            );
            if (!string.IsNullOrEmpty(language))
                courses = courses.Where(x => x.Course.Language == language).ToList();
            return View(courses);
        }

        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
                return RedirectToAction("Index");
            var course = Db.Courses.SingleOrDefault(x => x.CourseId == id.Value && x.IsPublished);
            if (course == null)
                return HttpNotFound();
            var lessons = Db
                .Lessons.Include(x => x.Chapter)
                .Where(x =>
                    x.Chapter.CourseId == course.CourseId && x.IsPublished && x.Chapter.IsPublished
                )
                .OrderBy(x => x.Chapter.SortOrder)
                .ThenBy(x => x.ChapterId)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.LessonId)
                .ToList();
            var chapters = Db
                .Chapters.AsNoTracking()
                .Where(x => x.CourseId == course.CourseId && x.IsPublished)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ChapterId)
                .ToList();
            foreach (var chapter in chapters)
                chapter.Lessons = lessons.Where(x => x.ChapterId == chapter.ChapterId).ToList();
            var completed = new HashSet<int>();
            if (Request.IsAuthenticated)
            {
                int uid = CurrentUser.UserId;
                completed = new HashSet<int>(
                    Db.LessonProgress.Where(x =>
                            x.UserId == uid
                            && x.IsCompleted
                            && x.Lesson.IsPublished
                            && x.Lesson.Chapter.IsPublished
                            && x.Lesson.Chapter.CourseId == course.CourseId
                        )
                        .Select(x => x.LessonId)
                );
            }
            return View(
                new CoursePage
                {
                    Course = course,
                    Chapters = chapters,
                    Lessons = lessons,
                    Completed = completed,
                    ExerciseCount = Db.Exercises.Count(x =>
                        x.IsPublished
                        && x.Lesson.IsPublished
                        && x.Lesson.Chapter.IsPublished
                        && x.Lesson.Chapter.CourseId == course.CourseId
                    ),
                }
            );
        }
    }
}
