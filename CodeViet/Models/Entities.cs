using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Web.Mvc;

namespace CodeViet.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, StringLength(254), Index(IsUnique = true)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        // A locked account cannot sign in, and its open sessions end at their next request.
        public bool IsLocked { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }

    public class Course
    {
        public int CourseId { get; set; }

        [
            Required,
            StringLength(80),
            Index("IX_CourseSlug", IsUnique = true),
            RegularExpression(
                @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
                ErrorMessage = "Mã học phần chỉ gồm chữ thường, số và dấu gạch ngang."
            )
        ]
        public string Slug { get; set; }

        [Required, StringLength(180)]
        public string Title { get; set; }

        [
            Required,
            StringLength(20),
            RegularExpression(@"^(C#|Java)$", ErrorMessage = "Chọn ngôn ngữ C# hoặc Java.")
        ]
        public string Language { get; set; } = "C#";

        [Required, StringLength(1000)]
        public string Description { get; set; }

        [Required, StringLength(80)]
        public string Level { get; set; }

        [StringLength(500)]
        public string Prerequisites { get; set; }

        [StringLength(250)]
        public string ReferenceTitle { get; set; }

        [StringLength(500), Url]
        public string ReferenceUrl { get; set; }

        [StringLength(1000)]
        public string ReferenceNote { get; set; }
        public int SortOrder { get; set; }
        public bool IsPublished { get; set; }
        public virtual ICollection<Chapter> Chapters { get; set; }
    }

    public class Chapter
    {
        public int ChapterId { get; set; }
        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        [Required, StringLength(180)]
        public string Title { get; set; }
        public int SortOrder { get; set; }
        public bool IsPublished { get; set; }
        public virtual ICollection<Lesson> Lessons { get; set; }
    }

    public class Lesson
    {
        public int LessonId { get; set; }
        public int ChapterId { get; set; }
        public virtual Chapter Chapter { get; set; }

        [Required, StringLength(180)]
        public string Title { get; set; }

        // Lesson text quotes generic types such as HashSet<T>; views encode it on output.
        [AllowHtml, Required]
        public string ContentHtml { get; set; }

        [AllowHtml]
        public string SampleCode { get; set; }
        public int SortOrder { get; set; }
        public bool IsPublished { get; set; }
    }

    public class Exercise
    {
        public int ExerciseId { get; set; }
        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; }

        [Required, StringLength(180)]
        public string Title { get; set; }

        [AllowHtml, Required]
        public string Statement { get; set; }

        [AllowHtml]
        public string StarterCode { get; set; }

        [Range(100, 10000)]
        public int TimeLimitMs { get; set; }

        [Range(16, 512)]
        public int MemoryLimitMb { get; set; }
        public bool IsPublished { get; set; }
    }

    public class TestCase
    {
        public int TestCaseId { get; set; }
        public int ExerciseId { get; set; }
        public virtual Exercise Exercise { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string InputData { get; set; }

        [Required(AllowEmptyStrings = true)]
        public string ExpectedOutput { get; set; }
        public bool IsSample { get; set; }
        public int SortOrder { get; set; }
    }

    public class Submission
    {
        public int SubmissionId { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public int ExerciseId { get; set; }
        public virtual Exercise Exercise { get; set; }

        [AllowHtml, Required, MaxLength(20000)]
        public string SourceCode { get; set; }

        [Required, StringLength(40)]
        public string Status { get; set; }

        [Range(0, 100)]
        public decimal? Score { get; set; }
        public DateTime SubmittedAt { get; set; }

        // Compiler output, the error a sample test printed, or why the judge could not run the code.
        public string JudgeMessage { get; set; }
    }

    // "Chạy thử": the judge runs the code on the sample tests only and keeps the result for an hour.
    public class CodeRun
    {
        public int CodeRunId { get; set; }
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public int ExerciseId { get; set; }
        public virtual Exercise Exercise { get; set; }

        [AllowHtml, Required, MaxLength(20000)]
        public string SourceCode { get; set; }

        [Required, StringLength(40)]
        public string Status { get; set; }
        public string Message { get; set; }

        // One entry per sample test, written by the judge worker.
        public string ResultsJson { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SubmissionResult
    {
        public int SubmissionResultId { get; set; }

        [Index("IX_SubmissionTest", 1, IsUnique = true)]
        public int SubmissionId { get; set; }
        public virtual Submission Submission { get; set; }

        [Index("IX_SubmissionTest", 2, IsUnique = true)]
        public int TestCaseId { get; set; }
        public virtual TestCase TestCase { get; set; }

        [Required, StringLength(40)]
        public string Status { get; set; }
        public string ActualOutput { get; set; }
        public int ExecutionTimeMs { get; set; }
        public long MemoryUsedKb { get; set; }
    }

    public class LessonProgress
    {
        [Key, Column(Order = 0)]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Key, Column(Order = 1)]
        public int LessonId { get; set; }
        public virtual Lesson Lesson { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class CodeVietDb : DbContext
    {
        public CodeVietDb()
            : base("CodeVietDb") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Chapter> Chapters { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<TestCase> TestCases { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<SubmissionResult> SubmissionResults { get; set; }
        public DbSet<CodeRun> CodeRuns { get; set; }
        public DbSet<LessonProgress> LessonProgress { get; set; }

        protected override void OnModelCreating(DbModelBuilder b)
        {
            b.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.OneToManyCascadeDeleteConvention>();
            b.Entity<Submission>().Property(x => x.Score).HasPrecision(5, 2);
            base.OnModelCreating(b);
        }
    }
}
