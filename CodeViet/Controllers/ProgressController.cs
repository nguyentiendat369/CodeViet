using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    [Authorize]
    public class ProgressController : BaseController
    {
        public ActionResult Index()
        {
            var user = CurrentUser;
            var published = Db
                .Lessons.Include(x => x.Chapter.Course)
                .Where(x => x.IsPublished && x.Chapter.IsPublished && x.Chapter.Course.IsPublished);
            var completed = Db
                .LessonProgress.Where(x => x.UserId == user.UserId && x.IsCompleted)
                .Select(x => x.LessonId)
                .ToList();
            return View(
                new ProgressPage
                {
                    User = user,
                    Courses = CourseCatalog.Summaries(Db, user.UserId),
                    TotalLessons = published.Count(),
                    CompletedLessons = published.Count(x => completed.Contains(x.LessonId)),
                    TotalExercises = Db.Exercises.Count(x =>
                        x.IsPublished
                        && x.Lesson.IsPublished
                        && x.Lesson.Chapter.IsPublished
                        && x.Lesson.Chapter.Course.IsPublished
                    ),
                    AcceptedExercises = Db
                        .Submissions.Where(x =>
                            x.UserId == user.UserId
                            && x.Status == "Accepted"
                            && x.Exercise.IsPublished
                            && x.Exercise.Lesson.IsPublished
                            && x.Exercise.Lesson.Chapter.IsPublished
                            && x.Exercise.Lesson.Chapter.Course.IsPublished
                        )
                        .Select(x => x.ExerciseId)
                        .Distinct()
                        .Count(),
                    NextLesson = published
                        .Where(x => !completed.Contains(x.LessonId))
                        .OrderBy(x => x.Chapter.Course.SortOrder)
                        .ThenBy(x => x.Chapter.CourseId)
                        .ThenBy(x => x.Chapter.SortOrder)
                        .ThenBy(x => x.SortOrder)
                        .FirstOrDefault(),
                    History = Db
                        .Submissions.Include(x => x.Exercise.Lesson.Chapter.Course)
                        .Where(x => x.UserId == user.UserId)
                        .OrderByDescending(x => x.SubmittedAt)
                        .Take(30)
                        .ToList(),
                }
            );
        }

        public ActionResult Submission(int id)
        {
            int uid = CurrentUser.UserId;
            var submission = Db
                .Submissions.Include(x => x.Exercise.Lesson.Chapter.Course)
                .SingleOrDefault(x => x.SubmissionId == id && x.UserId == uid);
            if (submission == null)
                return HttpNotFound();
            return View(submission);
        }
    }
}
