using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    public class HomeController : BaseController
    {
        public ActionResult Index()
        {
            var courses = CourseCatalog.Summaries(
                Db,
                Request.IsAuthenticated ? (int?)CurrentUser.UserId : null
            );
            return View(
                new HomeIndexModel
                {
                    Courses = courses,
                    LessonCount = courses.Sum(x => x.LessonCount),
                    ExerciseCount = courses.Sum(x => x.ExerciseCount),
                    ChapterCount = courses.Sum(x => x.Chapters.Count),
                    CSharpStartLessonId = FirstLessonId(courses, "C#"),
                    FirstExercise = FirstPublishedExercise(),
                }
            );
        }

        // Summaries are already ordered by course, chapter and lesson sort order.
        private static int? FirstLessonId(List<CourseSummary> courses, string language)
        {
            return courses
                .Where(x => x.Course.Language == language)
                .SelectMany(x => x.Chapters)
                .SelectMany(x => x.Lessons)
                .Select(x => (int?)x.LessonId)
                .FirstOrDefault();
        }

        private Exercise FirstPublishedExercise()
        {
            return Db
                .Exercises.Where(x =>
                    x.IsPublished
                    && x.Lesson.IsPublished
                    && x.Lesson.Chapter.IsPublished
                    && x.Lesson.Chapter.Course.IsPublished
                )
                .OrderBy(x => x.Lesson.Chapter.Course.SortOrder)
                .ThenBy(x => x.Lesson.Chapter.CourseId)
                .ThenBy(x => x.Lesson.Chapter.SortOrder)
                .ThenBy(x => x.Lesson.ChapterId)
                .ThenBy(x => x.Lesson.SortOrder)
                .ThenBy(x => x.LessonId)
                .ThenBy(x => x.ExerciseId)
                .FirstOrDefault();
        }

        public ActionResult Error()
        {
            Response.StatusCode = 500;
            return View();
        }
    }
}
