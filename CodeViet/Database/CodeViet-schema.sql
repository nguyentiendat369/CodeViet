create table [dbo].[CodeRuns] (
    [CodeRunId] [int] not null identity,
    [UserId] [int] not null,
    [ExerciseId] [int] not null,
    [SourceCode] [nvarchar](max) not null,
    [Status] [nvarchar](40) not null,
    [Message] [nvarchar](max) null,
    [ResultsJson] [nvarchar](max) null,
    [CreatedAt] [datetime] not null,
    primary key ([CodeRunId])
);
create table [dbo].[Courses] (
    [CourseId] [int] not null identity,
    [Slug] [nvarchar](80) not null,
    [Title] [nvarchar](180) not null,
    [Language] [nvarchar](20) not null,
    [Description] [nvarchar](1000) not null,
    [Level] [nvarchar](80) not null,
    [Prerequisites] [nvarchar](500) null,
    [ReferenceTitle] [nvarchar](250) null,
    [ReferenceUrl] [nvarchar](500) null,
    [ReferenceNote] [nvarchar](1000) null,
    [SortOrder] [int] not null,
    [IsPublished] [bit] not null,
    primary key ([CourseId])
);
create table [dbo].[Chapters] (
    [ChapterId] [int] not null identity,
    [CourseId] [int] not null,
    [Title] [nvarchar](180) not null,
    [SortOrder] [int] not null,
    [IsPublished] [bit] not null,
    primary key ([ChapterId])
);
create table [dbo].[Exercises] (
    [ExerciseId] [int] not null identity,
    [LessonId] [int] not null,
    [Title] [nvarchar](180) not null,
    [Statement] [nvarchar](max) not null,
    [StarterCode] [nvarchar](max) null,
    [TimeLimitMs] [int] not null,
    [MemoryLimitMb] [int] not null,
    [IsPublished] [bit] not null,
    primary key ([ExerciseId])
);
create table [dbo].[Lessons] (
    [LessonId] [int] not null identity,
    [ChapterId] [int] not null,
    [Title] [nvarchar](180) not null,
    [ContentHtml] [nvarchar](max) not null,
    [SampleCode] [nvarchar](max) null,
    [SortOrder] [int] not null,
    [IsPublished] [bit] not null,
    primary key ([LessonId])
);
create table [dbo].[LessonProgresses] (
    [UserId] [int] not null,
    [LessonId] [int] not null,
    [IsCompleted] [bit] not null,
    [CompletedAt] [datetime] null,
    primary key ([UserId], [LessonId])
);
create table [dbo].[Submissions] (
    [SubmissionId] [int] not null identity,
    [UserId] [int] not null,
    [ExerciseId] [int] not null,
    [SourceCode] [nvarchar](max) not null,
    [Status] [nvarchar](40) not null,
    [Score] [decimal](5, 2) null,
    [SubmittedAt] [datetime] not null,
    [JudgeMessage] [nvarchar](max) null,
    primary key ([SubmissionId])
);
create table [dbo].[SubmissionResults] (
    [SubmissionResultId] [int] not null identity,
    [SubmissionId] [int] not null,
    [TestCaseId] [int] not null,
    [Status] [nvarchar](40) not null,
    [ActualOutput] [nvarchar](max) null,
    [ExecutionTimeMs] [int] not null,
    [MemoryUsedKb] [bigint] not null,
    primary key ([SubmissionResultId])
);
create table [dbo].[TestCases] (
    [TestCaseId] [int] not null identity,
    [ExerciseId] [int] not null,
    [InputData] [nvarchar](max) not null,
    [ExpectedOutput] [nvarchar](max) not null,
    [IsSample] [bit] not null,
    [SortOrder] [int] not null,
    primary key ([TestCaseId])
);
create table [dbo].[Users] (
    [UserId] [int] not null identity,
    [FullName] [nvarchar](100) not null,
    [Email] [nvarchar](254) not null,
    [PasswordHash] [nvarchar](max) not null,
    [Role] [nvarchar](20) not null,
    [CreatedAt] [datetime] not null,
    [IsLocked] [bit] not null,
    [LastLoginAt] [datetime] null,
    primary key ([UserId])
);
alter table [dbo].[CodeRuns] add constraint [CodeRun_Exercise] foreign key ([ExerciseId]) references [dbo].[Exercises]([ExerciseId]);
alter table [dbo].[CodeRuns] add constraint [CodeRun_User] foreign key ([UserId]) references [dbo].[Users]([UserId]);
alter table [dbo].[Chapters] add constraint [Course_Chapters] foreign key ([CourseId]) references [dbo].[Courses]([CourseId]);
alter table [dbo].[Lessons] add constraint [Chapter_Lessons] foreign key ([ChapterId]) references [dbo].[Chapters]([ChapterId]);
alter table [dbo].[Exercises] add constraint [Exercise_Lesson] foreign key ([LessonId]) references [dbo].[Lessons]([LessonId]);
alter table [dbo].[LessonProgresses] add constraint [LessonProgress_Lesson] foreign key ([LessonId]) references [dbo].[Lessons]([LessonId]);
alter table [dbo].[LessonProgresses] add constraint [LessonProgress_User] foreign key ([UserId]) references [dbo].[Users]([UserId]);
alter table [dbo].[Submissions] add constraint [Submission_Exercise] foreign key ([ExerciseId]) references [dbo].[Exercises]([ExerciseId]);
alter table [dbo].[Submissions] add constraint [Submission_User] foreign key ([UserId]) references [dbo].[Users]([UserId]);
alter table [dbo].[SubmissionResults] add constraint [SubmissionResult_Submission] foreign key ([SubmissionId]) references [dbo].[Submissions]([SubmissionId]);
alter table [dbo].[SubmissionResults] add constraint [SubmissionResult_TestCase] foreign key ([TestCaseId]) references [dbo].[TestCases]([TestCaseId]);
alter table [dbo].[TestCases] add constraint [TestCase_Exercise] foreign key ([ExerciseId]) references [dbo].[Exercises]([ExerciseId]);
