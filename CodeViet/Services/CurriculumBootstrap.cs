using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using CodeViet.Models;

namespace CodeViet.Services
{
    // This initializer upgrades the existing schema in place. It never drops a database.
    // EF's old model snapshot is deliberately not used: versioned changes are applied below.
    public sealed class CodeVietInitializer : IDatabaseInitializer<CodeVietDb>
    {
        public void InitializeDatabase(CodeVietDb db)
        {
            bool created = !db.Database.Exists();
            if (created)
                db.Database.Create();
            using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                db.Database.ExecuteSqlCommand(
                    @"DECLARE @result int;
EXEC @result = sys.sp_getapplock @Resource=N'CodeViet:CurriculumUpgrade', @LockMode=N'Exclusive', @LockOwner=N'Transaction', @LockTimeout=15000;
IF @result < 0 THROW 51000, 'Cannot acquire CodeViet curriculum upgrade lock.', 1;"
                );
                if (created)
                    SeedData.SeedBaseline(db);
                else
                    CurriculumBootstrap.UpgradeSchema(db);
                CurriculumBootstrap.SeedAdditionalCourses(db);
                SeedData.AddBasicHiddenTests(db);
                db.Database.ExecuteSqlCommand(
                    @"IF OBJECT_ID(N'dbo.CodeVietSchemaVersions', N'U') IS NULL
CREATE TABLE dbo.CodeVietSchemaVersions (Version int NOT NULL CONSTRAINT PK_CodeVietSchemaVersions PRIMARY KEY, AppliedAtUtc datetime2 NOT NULL);
IF NOT EXISTS (SELECT 1 FROM dbo.CodeVietSchemaVersions WHERE Version=1)
INSERT dbo.CodeVietSchemaVersions (Version, AppliedAtUtc) VALUES (1, SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.CodeVietSchemaVersions WHERE Version=2)
INSERT dbo.CodeVietSchemaVersions (Version, AppliedAtUtc) VALUES (2, SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.CodeVietSchemaVersions WHERE Version=3)
INSERT dbo.CodeVietSchemaVersions (Version, AppliedAtUtc) VALUES (3, SYSUTCDATETIME());
IF NOT EXISTS (SELECT 1 FROM dbo.CodeVietSchemaVersions WHERE Version=4)
INSERT dbo.CodeVietSchemaVersions (Version, AppliedAtUtc) VALUES (4, SYSUTCDATETIME());"
                );
                transaction.Commit();
            }
        }
    }

    public static class CurriculumBootstrap
    {
        public static Course NewCourse(CourseDefinition definition)
        {
            return new Course
            {
                Slug = definition.Slug,
                Title = definition.Title,
                Language = definition.Language,
                Description = definition.Description,
                Level = definition.Level,
                Prerequisites = definition.Prerequisites,
                ReferenceTitle = definition.ReferenceTitle,
                ReferenceUrl = definition.ReferenceUrl,
                ReferenceNote = definition.ReferenceNote,
                SortOrder = definition.SortOrder,
                IsPublished = true,
            };
        }

        public static void UpgradeSchema(CodeVietDb db)
        {
            db.Database.ExecuteSqlCommand(
                @"IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Courses (
 CourseId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_dbo_Courses PRIMARY KEY,
 Slug nvarchar(80) NOT NULL, Title nvarchar(180) NOT NULL, Language nvarchar(20) NOT NULL CONSTRAINT DF_dbo_Courses_Language DEFAULT N'C#', Description nvarchar(1000) NOT NULL,
 Level nvarchar(80) NOT NULL, Prerequisites nvarchar(500) NULL,
 ReferenceTitle nvarchar(250) NULL, ReferenceUrl nvarchar(500) NULL, ReferenceNote nvarchar(1000) NULL,
 SortOrder int NOT NULL, IsPublished bit NOT NULL);
 CREATE UNIQUE INDEX IX_CourseSlug ON dbo.Courses(Slug);
END"
            );
            // Add metadata before the EF model or the basic-course insert reads these columns.
            // WITH VALUES gives every existing course its original C# language in place.
            db.Database.ExecuteSqlCommand(
                @"IF COL_LENGTH(N'dbo.Courses', N'Language') IS NULL
 EXEC(N'ALTER TABLE dbo.Courses ADD Language nvarchar(20) NOT NULL CONSTRAINT DF_dbo_Courses_Language DEFAULT N''C#'' WITH VALUES');
IF COL_LENGTH(N'dbo.Courses', N'ReferenceNote') IS NULL
 EXEC(N'ALTER TABLE dbo.Courses ADD ReferenceNote nvarchar(1000) NULL');"
            );
            var basic = CurriculumData.BasicCourse();
            db.Database.ExecuteSqlCommand(
                @"IF NOT EXISTS (SELECT 1 FROM dbo.Courses WHERE Slug=@slug)
INSERT dbo.Courses (Slug,Title,Language,Description,Level,Prerequisites,ReferenceTitle,ReferenceUrl,ReferenceNote,SortOrder,IsPublished)
VALUES (@slug,@title,@language,@description,@level,@prerequisites,@referenceTitle,@referenceUrl,@referenceNote,@sortOrder,1);",
                new SqlParameter("@slug", basic.Slug),
                new SqlParameter("@title", basic.Title),
                new SqlParameter("@language", basic.Language),
                new SqlParameter("@description", basic.Description),
                new SqlParameter("@level", basic.Level),
                new SqlParameter("@prerequisites", (object)basic.Prerequisites ?? DBNull.Value),
                new SqlParameter("@referenceTitle", (object)basic.ReferenceTitle ?? DBNull.Value),
                new SqlParameter("@referenceUrl", (object)basic.ReferenceUrl ?? DBNull.Value),
                new SqlParameter("@referenceNote", (object)basic.ReferenceNote ?? DBNull.Value),
                new SqlParameter("@sortOrder", basic.SortOrder)
            );
            db.Database.ExecuteSqlCommand(
                @"IF COL_LENGTH(N'dbo.Chapters', N'CourseId') IS NULL
BEGIN
 EXEC(N'ALTER TABLE dbo.Chapters ADD CourseId int NULL');
 EXEC(N'UPDATE dbo.Chapters SET CourseId=(SELECT CourseId FROM dbo.Courses WHERE Slug=N''csharp-co-ban'')');
 EXEC(N'ALTER TABLE dbo.Chapters ALTER COLUMN CourseId int NOT NULL');
END
IF NOT EXISTS (SELECT 1 FROM sys.foreign_key_columns f WHERE f.parent_object_id=OBJECT_ID(N'dbo.Chapters') AND COL_NAME(f.parent_object_id,f.parent_column_id)=N'CourseId')
 EXEC(N'ALTER TABLE dbo.Chapters ADD CONSTRAINT FK_dbo_Chapters_dbo_Courses_CourseId FOREIGN KEY (CourseId) REFERENCES dbo.Courses(CourseId)');
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Chapters') AND name=N'IX_CourseId')
 EXEC(N'CREATE INDEX IX_CourseId ON dbo.Chapters(CourseId)');"
            );
            // Version 3: the judge worker. Same shape as the EF model creates for a new database.
            db.Database.ExecuteSqlCommand(
                @"IF COL_LENGTH(N'dbo.Submissions', N'JudgeMessage') IS NULL
 EXEC(N'ALTER TABLE dbo.Submissions ADD JudgeMessage nvarchar(max) NULL');
IF OBJECT_ID(N'dbo.CodeRuns', N'U') IS NULL
BEGIN
 CREATE TABLE dbo.CodeRuns (
 CodeRunId int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_dbo.CodeRuns] PRIMARY KEY,
 UserId int NOT NULL CONSTRAINT [FK_dbo.CodeRuns_dbo.Users_UserId] FOREIGN KEY REFERENCES dbo.Users(UserId),
 ExerciseId int NOT NULL CONSTRAINT [FK_dbo.CodeRuns_dbo.Exercises_ExerciseId] FOREIGN KEY REFERENCES dbo.Exercises(ExerciseId),
 SourceCode nvarchar(max) NOT NULL, Status nvarchar(40) NOT NULL, Message nvarchar(max) NULL, ResultsJson nvarchar(max) NULL,
 CreatedAt datetime NOT NULL);
 CREATE INDEX IX_UserId ON dbo.CodeRuns(UserId);
 CREATE INDEX IX_ExerciseId ON dbo.CodeRuns(ExerciseId);
END"
            );
            // Version 4: user management. WITH VALUES leaves every existing account unlocked.
            db.Database.ExecuteSqlCommand(
                @"IF COL_LENGTH(N'dbo.Users', N'IsLocked') IS NULL
 EXEC(N'ALTER TABLE dbo.Users ADD IsLocked bit NOT NULL CONSTRAINT DF_dbo_Users_IsLocked DEFAULT 0 WITH VALUES');
IF COL_LENGTH(N'dbo.Users', N'LastLoginAt') IS NULL
 EXEC(N'ALTER TABLE dbo.Users ADD LastLoginAt datetime NULL');"
            );
        }

        public static void SeedAdditionalCourses(CodeVietDb db)
        {
            foreach (var definition in CurriculumData.Definitions().OrderBy(x => x.SortOrder))
            {
                // Course slug is the seed identity. Existing rows and administrator edits are retained.
                if (db.Courses.Any(x => x.Slug == definition.Slug))
                    continue;
                var course = NewCourse(definition);
                db.Courses.Add(course);
                db.SaveChanges();
                foreach (var chapterDefinition in definition.Chapters.OrderBy(x => x.SortOrder))
                {
                    var chapter = new Chapter
                    {
                        CourseId = course.CourseId,
                        Title = chapterDefinition.Title,
                        SortOrder = chapterDefinition.SortOrder,
                        IsPublished = true,
                    };
                    db.Chapters.Add(chapter);
                    db.SaveChanges();
                    foreach (
                        var lessonDefinition in chapterDefinition.Lessons.OrderBy(x => x.SortOrder)
                    )
                    {
                        var lesson = new Lesson
                        {
                            ChapterId = chapter.ChapterId,
                            Title = lessonDefinition.Title,
                            ContentHtml = lessonDefinition.Content,
                            SampleCode = lessonDefinition.SampleCode,
                            SortOrder = lessonDefinition.SortOrder,
                            IsPublished = true,
                        };
                        db.Lessons.Add(lesson);
                        db.SaveChanges();
                        foreach (var exerciseDefinition in lessonDefinition.Exercises)
                        {
                            var exercise = new Exercise
                            {
                                LessonId = lesson.LessonId,
                                Title = exerciseDefinition.Title,
                                Statement = exerciseDefinition.Statement,
                                StarterCode = exerciseDefinition.StarterCode,
                                TimeLimitMs = exerciseDefinition.TimeLimitMs,
                                MemoryLimitMb = exerciseDefinition.MemoryLimitMb,
                                IsPublished = true,
                            };
                            db.Exercises.Add(exercise);
                            db.SaveChanges();
                            foreach (var test in exerciseDefinition.Tests.OrderBy(x => x.SortOrder))
                                db.TestCases.Add(
                                    new TestCase
                                    {
                                        ExerciseId = exercise.ExerciseId,
                                        InputData = test.Input ?? "",
                                        ExpectedOutput = test.Output ?? "",
                                        IsSample = test.IsSample,
                                        SortOrder = test.SortOrder,
                                    }
                                );
                            db.SaveChanges();
                        }
                    }
                }
            }
        }
    }

    public static class CourseCatalog
    {
        public static List<CourseSummary> Summaries(CodeVietDb db, int? userId)
        {
            var courses = db
                .Courses.AsNoTracking()
                .Where(x => x.IsPublished)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.CourseId)
                .ToList();
            // Plain objects prevent a lazy-loading proxy from appending database rows to the assigned lesson list.
            var chapters = db
                .Chapters.AsNoTracking()
                .Where(x => x.IsPublished && x.Course.IsPublished)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ChapterId)
                .ToList()
                .Select(x => new Chapter
                {
                    ChapterId = x.ChapterId,
                    CourseId = x.CourseId,
                    Title = x.Title,
                    SortOrder = x.SortOrder,
                    IsPublished = x.IsPublished,
                })
                .ToList();
            // Summaries only count and order lessons, so ContentHtml and SampleCode stay in the database.
            var lessons = db
                .Lessons.Where(x => x.IsPublished && x.Chapter.IsPublished && x.Chapter.Course.IsPublished)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.LessonId)
                .Select(x => new { x.LessonId, x.ChapterId, x.Title, x.SortOrder })
                .ToList()
                .Select(x => new Lesson
                {
                    LessonId = x.LessonId,
                    ChapterId = x.ChapterId,
                    Title = x.Title,
                    SortOrder = x.SortOrder,
                    IsPublished = true,
                })
                .ToList();
            var exercises = db
                .Exercises.Where(x =>
                    x.IsPublished
                    && x.Lesson.IsPublished
                    && x.Lesson.Chapter.IsPublished
                    && x.Lesson.Chapter.Course.IsPublished
                )
                .Select(x => new { x.ExerciseId, x.Lesson.Chapter.CourseId })
                .ToList();
            var completed = userId.HasValue
                ? new HashSet<int>(
                    db.LessonProgress.Where(x => x.UserId == userId.Value && x.IsCompleted)
                        .Select(x => x.LessonId)
                )
                : new HashSet<int>();
            foreach (var chapter in chapters)
                chapter.Lessons = lessons.Where(x => x.ChapterId == chapter.ChapterId).ToList();
            return courses
                .Select(course => new CourseSummary
                {
                    Course = course,
                    Chapters = chapters.Where(x => x.CourseId == course.CourseId).ToList(),
                    LessonCount = chapters
                        .Where(x => x.CourseId == course.CourseId)
                        .Sum(x => x.Lessons.Count),
                    ExerciseCount = exercises.Count(x => x.CourseId == course.CourseId),
                    CompletedLessons = chapters
                        .Where(x => x.CourseId == course.CourseId)
                        .Sum(x => x.Lessons.Count(lesson => completed.Contains(lesson.LessonId))),
                })
                .ToList();
        }
    }
}
