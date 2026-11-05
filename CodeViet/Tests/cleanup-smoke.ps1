param([Parameter(Mandatory=$true)][ValidatePattern('^[a-f0-9]{12}$')][string]$Nonce)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Data
$qaConnection = New-Object System.Data.SqlClient.SqlConnection 'Data Source=.\SQLEXPRESS;Initial Catalog=CodeVietMvc5;Integrated Security=True;Encrypt=False;Connect Timeout=10'
try {
    $qaConnection.Open()
    $qaCommand = $qaConnection.CreateCommand()
    $qaCommand.CommandText = @'
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DECLARE @Users TABLE (UserId int PRIMARY KEY);
INSERT @Users SELECT UserId FROM dbo.Users WHERE Email LIKE @Email;
DELETE r FROM dbo.SubmissionResults r INNER JOIN dbo.Submissions s ON r.SubmissionId = s.SubmissionId WHERE s.UserId IN (SELECT UserId FROM @Users);
DELETE FROM dbo.Submissions WHERE UserId IN (SELECT UserId FROM @Users);
IF OBJECT_ID(N'dbo.CodeRuns', N'U') IS NOT NULL DELETE FROM dbo.CodeRuns WHERE UserId IN (SELECT UserId FROM @Users);
DELETE FROM dbo.LessonProgresses WHERE UserId IN (SELECT UserId FROM @Users);
DELETE FROM dbo.Users WHERE UserId IN (SELECT UserId FROM @Users);
DELETE e FROM dbo.Exercises e INNER JOIN dbo.Lessons l ON e.LessonId = l.LessonId INNER JOIN dbo.Chapters c ON l.ChapterId = c.ChapterId WHERE e.Title = @ExerciseTitle AND c.Title = @ChapterTitle AND NOT EXISTS (SELECT 1 FROM dbo.TestCases t WHERE t.ExerciseId = e.ExerciseId) AND NOT EXISTS (SELECT 1 FROM dbo.Submissions s WHERE s.ExerciseId = e.ExerciseId);
DELETE l FROM dbo.Lessons l INNER JOIN dbo.Chapters c ON l.ChapterId = c.ChapterId WHERE l.Title = @LessonTitle AND c.Title = @ChapterTitle AND NOT EXISTS (SELECT 1 FROM dbo.Exercises e WHERE e.LessonId = l.LessonId) AND NOT EXISTS (SELECT 1 FROM dbo.LessonProgresses p WHERE p.LessonId = l.LessonId);
DELETE c FROM dbo.Chapters c WHERE c.Title = @ChapterTitle AND NOT EXISTS (SELECT 1 FROM dbo.Lessons l WHERE l.ChapterId = c.ChapterId);
DELETE co FROM dbo.Courses co WHERE co.Slug = @CourseSlug AND co.Title = @CourseTitle AND NOT EXISTS (SELECT 1 FROM dbo.Chapters c WHERE c.CourseId = co.CourseId);
COMMIT TRANSACTION;
'@
    # The pattern covers the main test account and the other learners of the same run; the nonce is hexadecimal.
    [void]$qaCommand.Parameters.AddWithValue('@Email', ('qa-' + $Nonce + '%@codeviet.local'))
    [void]$qaCommand.Parameters.AddWithValue('@ChapterTitle', ('QA ' + $Nonce))
    [void]$qaCommand.Parameters.AddWithValue('@LessonTitle', ('QA lesson ' + $Nonce))
    [void]$qaCommand.Parameters.AddWithValue('@ExerciseTitle', ('QA exercise ' + $Nonce))
    [void]$qaCommand.Parameters.AddWithValue('@CourseSlug', ('qa-' + $Nonce))
    [void]$qaCommand.Parameters.AddWithValue('@CourseTitle', ('QA Course ' + $Nonce))
    [void]$qaCommand.ExecuteNonQuery()
    Write-Output 'Removed only the fixtures from this smoke test.'
} finally { $qaConnection.Dispose() }
