using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace CodeViet.Models
{
    public class LoginModel
    {
        [
            Required(ErrorMessage = "Vui lòng nhập email."),
            EmailAddress(ErrorMessage = "Email chưa đúng định dạng.")
        ]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu."), DataType(DataType.Password)]
        public string Password { get; set; }
        public string ReturnUrl { get; set; }
    }

    public class RegisterModel
    {
        [
            Required(ErrorMessage = "Vui lòng nhập họ tên."),
            StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")
        ]
        public string FullName { get; set; }

        [
            Required(ErrorMessage = "Vui lòng nhập email."),
            EmailAddress(ErrorMessage = "Email chưa đúng định dạng."),
            StringLength(254)
        ]
        public string Email { get; set; }

        [
            Required,
            StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu cần từ 8 đến 100 ký tự."),
            RegularExpression(
                @"^(?=.*\p{L})(?=.*\d).{8,100}$",
                ErrorMessage = "Mật khẩu cần có chữ và số."
            ),
            DataType(DataType.Password)
        ]
        public string Password { get; set; }

        [
            System.ComponentModel.DataAnnotations.Compare(
                "Password",
                ErrorMessage = "Mật khẩu nhập lại chưa khớp."
            ),
            DataType(DataType.Password)
        ]
        public string ConfirmPassword { get; set; }
    }

    public class ChangePasswordModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại."), DataType(DataType.Password)]
        public string CurrentPassword { get; set; }

        [
            Required(ErrorMessage = "Vui lòng nhập mật khẩu mới."),
            StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu cần từ 8 đến 100 ký tự."),
            RegularExpression(
                @"^(?=.*\p{L})(?=.*\d).{8,100}$",
                ErrorMessage = "Mật khẩu cần có chữ và số."
            ),
            DataType(DataType.Password)
        ]
        public string NewPassword { get; set; }

        [
            System.ComponentModel.DataAnnotations.Compare(
                "NewPassword",
                ErrorMessage = "Mật khẩu nhập lại chưa khớp."
            ),
            DataType(DataType.Password)
        ]
        public string ConfirmPassword { get; set; }
    }

    public class CourseSummary
    {
        public Course Course { get; set; }
        public List<Chapter> Chapters { get; set; }
        public int LessonCount { get; set; }
        public int ExerciseCount { get; set; }
        public int CompletedLessons { get; set; }
    }

    public class CoursePage
    {
        public Course Course { get; set; }
        public List<Chapter> Chapters { get; set; }
        public List<Lesson> Lessons { get; set; }
        public HashSet<int> Completed { get; set; }
        public int ExerciseCount { get; set; }
    }

    public class HomeIndexModel
    {
        public List<CourseSummary> Courses { get; set; }
        public int LessonCount { get; set; }
        public int ExerciseCount { get; set; }
        public int ChapterCount { get; set; }

        // First published lesson of the first C# course; null when none is published.
        public int? CSharpStartLessonId { get; set; }

        // First published exercise in curriculum order; null when none is published.
        public Exercise FirstExercise { get; set; }
    }

    public class LessonPage
    {
        public Course Course { get; set; }
        public Lesson Lesson { get; set; }
        public List<Lesson> AllLessons { get; set; }
        public List<Exercise> Exercises { get; set; }
        public HashSet<int> Completed { get; set; }
    }

    public class ExercisePage
    {
        public Exercise Exercise { get; set; }
        public List<TestCase> Samples { get; set; }
        public string SourceCode { get; set; }
        public List<Submission> History { get; set; }
    }

    public class SubmissionPage
    {
        public Submission Submission { get; set; }
        public List<SubmissionResult> Results { get; set; }
    }

    public class SubmitModel
    {
        public int ExerciseId { get; set; }

        [AllowHtml, Required, StringLength(20000)]
        public string SourceCode { get; set; }
    }

    public class ProgressPage
    {
        public User User { get; set; }
        public List<CourseSummary> Courses { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalExercises { get; set; }
        public int AcceptedExercises { get; set; }
        public List<Submission> History { get; set; }
        public Lesson NextLesson { get; set; }
    }

    public class AdminPage
    {
        public List<Course> Courses { get; set; }
        public List<Chapter> Chapters { get; set; }
        public List<Lesson> Lessons { get; set; }
        public List<Exercise> Exercises { get; set; }
        public int Users { get; set; }
        public int Submissions { get; set; }
    }

    public class SearchPage
    {
        public string Query { get; set; }

        // False when the query was empty or shorter than two characters.
        public bool Searched { get; set; }
        public List<SearchHit> Courses { get; set; } = new List<SearchHit>();
        public List<SearchHit> Lessons { get; set; } = new List<SearchHit>();
        public List<SearchHit> Exercises { get; set; } = new List<SearchHit>();
        public int Total => Courses.Count + Lessons.Count + Exercises.Count;
    }

    public class SearchHit
    {
        public int Id { get; set; }
        public string Language { get; set; }
        public string Context { get; set; }

        // Every term matched the title, so the hit is listed before matches found only in the text.
        public bool InTitle { get; set; }
        public List<TextPart> Title { get; set; }
        public List<TextPart> Snippet { get; set; }
    }

    public class TextPart
    {
        public string Text { get; set; }
        public bool IsMatch { get; set; }
    }

    public class UserListPage
    {
        public List<UserRow> Rows { get; set; }
        public string Query { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public int Page { get; set; }
        public int Pages { get; set; }
        public int PageSize { get; set; }

        // Rows matching the filters, and counts over every account for the summary cards.
        public int Total { get; set; }
        public int AllUsers { get; set; }
        public int Admins { get; set; }
        public int Locked { get; set; }
        public int ActiveThisWeek { get; set; }
    }

    public class UserRow
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public int CompletedLessons { get; set; }
        public int Submissions { get; set; }
    }

    public class UserDetailsPage
    {
        public User Account { get; set; }
        public List<CourseSummary> Courses { get; set; }
        public int AcceptedExercises { get; set; }
        public int SubmissionCount { get; set; }
        public List<Submission> Recent { get; set; }

        // The administrator is looking at their own account and cannot lock or demote it.
        public bool IsSelf { get; set; }
    }

    public class TestEditModel
    {
        public int TestCaseId { get; set; }
        public int ExerciseId { get; set; }

        [AllowHtml]
        public string InputData { get; set; }

        [AllowHtml]
        public string ExpectedOutput { get; set; }
        public bool IsSample { get; set; }

        [Range(1, 1000)]
        public int SortOrder { get; set; }
    }
}
