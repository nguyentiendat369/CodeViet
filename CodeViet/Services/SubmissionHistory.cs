using System.Collections.Generic;
using System.Linq;
using CodeViet.Models;

namespace CodeViet.Services
{
    public static class SubmissionHistory
    {
        // History tables show status and exercise names only, so source code and lesson text stay in the database.
        public static List<Submission> Recent(CodeVietDb db, int userId, int count)
        {
            return db
                .Submissions.Where(x => x.UserId == userId)
                .OrderByDescending(x => x.SubmittedAt)
                .Take(count)
                .Select(x => new
                {
                    x.SubmissionId,
                    x.ExerciseId,
                    x.Status,
                    x.Score,
                    x.SubmittedAt,
                    ExerciseTitle = x.Exercise.Title,
                    CourseLanguage = x.Exercise.Lesson.Chapter.Course.Language,
                })
                .ToList()
                .Select(x => new Submission
                {
                    SubmissionId = x.SubmissionId,
                    UserId = userId,
                    ExerciseId = x.ExerciseId,
                    Status = x.Status,
                    Score = x.Score,
                    SubmittedAt = x.SubmittedAt,
                    Exercise = new Exercise
                    {
                        ExerciseId = x.ExerciseId,
                        Title = x.ExerciseTitle,
                        Lesson = new Lesson { Chapter = new Chapter { Course = new Course { Language = x.CourseLanguage } } },
                    },
                })
                .ToList();
        }
    }
}
