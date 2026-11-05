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
                            && x.Status == JudgeStatus.Accepted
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
                    History = SubmissionHistory.Recent(Db, user.UserId, 30),
                }
            );
        }

        // Learners open their own submissions; administrators also open any learner's from user management.
        public ActionResult Submission(int id)
        {
            int uid = CurrentUser.UserId;
            bool admin = User.IsInRole("Admin");
            var submission = Db
                .Submissions.Include(x => x.Exercise.Lesson.Chapter.Course)
                .Include(x => x.User)
                .SingleOrDefault(x => x.SubmissionId == id && (admin || x.UserId == uid));
            if (submission == null)
                return HttpNotFound();
            return View(
                new SubmissionPage
                {
                    Submission = submission,
                    // The view shows input and output for sample tests only; hidden tests show their verdict.
                    Results = Db
                        .SubmissionResults.Include(x => x.TestCase)
                        .Where(x => x.SubmissionId == id)
                        .OrderBy(x => x.TestCase.SortOrder)
                        .ThenBy(x => x.TestCaseId)
                        .ToList(),
                }
            );
        }

        // Polled by pages that show a submission the judge has not finished.
        public ActionResult SubmissionStatus(int id)
        {
            int uid = CurrentUser.UserId;
            bool admin = User.IsInRole("Admin");
            var submission = Db
                .Submissions.Where(x => x.SubmissionId == id && (admin || x.UserId == uid))
                .Select(x => new { x.Status, x.Score })
                .SingleOrDefault();
            if (submission == null)
                return HttpNotFound();
            return Json(
                new
                {
                    status = submission.Status,
                    label = JudgeStatus.Label(submission.Status),
                    tone = JudgeStatus.Tone(submission.Status),
                    pending = JudgeStatus.IsPending(submission.Status),
                    score = submission.Score,
                },
                JsonRequestBehavior.AllowGet
            );
        }

    }
}
