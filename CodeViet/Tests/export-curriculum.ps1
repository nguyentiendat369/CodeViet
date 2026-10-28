param([string]$Database = 'CodeVietMvc5')
$ErrorActionPreference = 'Stop'
if ($Database -notmatch '^CodeViet[A-Za-z0-9_]*$') { throw 'Only a CodeViet database may be exported.' }
$curriculumConnectionBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$curriculumConnectionBuilder['Data Source'] = '.\SQLEXPRESS'
$curriculumConnectionBuilder['Initial Catalog'] = $Database
$curriculumConnectionBuilder['Integrated Security'] = $true
$curriculumConnectionBuilder['Encrypt'] = $false
$curriculumConnection = New-Object System.Data.SqlClient.SqlConnection $curriculumConnectionBuilder.ConnectionString
try {
    $curriculumConnection.Open()
    $curriculumCommand = $curriculumConnection.CreateCommand()
    $curriculumCommand.CommandText = @'
SELECT l.LessonId, l.Title, l.SampleCode, t.InputData, t.ExpectedOutput, co.Language
FROM dbo.Lessons l
INNER JOIN dbo.Chapters c ON c.ChapterId = l.ChapterId
INNER JOIN dbo.Courses co ON co.CourseId = c.CourseId
INNER JOIN dbo.Exercises e ON e.LessonId = l.LessonId
INNER JOIN dbo.TestCases t ON t.ExerciseId = e.ExerciseId
WHERE co.Slug <> 'csharp-co-ban'
ORDER BY co.SortOrder, c.SortOrder, l.SortOrder, t.SortOrder;
'@
    $curriculumReader = $curriculumCommand.ExecuteReader()
    $curriculumRows = [ordered]@{}
    while ($curriculumReader.Read()) {
        $curriculumLessonId = $curriculumReader.GetInt32(0)
        $curriculumLessonKey = [string]$curriculumLessonId
        if (-not $curriculumRows.Contains($curriculumLessonKey)) {
            $curriculumRows[$curriculumLessonKey] = [ordered]@{LessonId=$curriculumLessonId;Title=$curriculumReader.GetString(1);SampleCode=$curriculumReader.GetString(2);Language=$curriculumReader.GetString(5);tests=New-Object System.Collections.Generic.List[object]}
        }
        $curriculumRows[$curriculumLessonKey].tests.Add([ordered]@{InputData=$curriculumReader.GetString(3);ExpectedOutput=$curriculumReader.GetString(4)})
    }
    $curriculumReader.Close()
    $curriculumFixture = [ordered]@{lessons=@($curriculumRows.Values)} | ConvertTo-Json -Depth 8
    [IO.File]::WriteAllText((Join-Path $PSScriptRoot 'curriculum-fixture.json'), $curriculumFixture, (New-Object Text.UTF8Encoding $false))
    Write-Output ('Exported ' + $curriculumRows.Count + ' original lesson samples.')
} finally { $curriculumConnection.Dispose() }
