$ErrorActionPreference = 'Stop'
$bootstrapRoot = Split-Path -Parent $PSScriptRoot
$bootstrapNonce = [Guid]::NewGuid().ToString('N').Substring(0,12)
$bootstrapDatabase = 'CodeVietMvc5Qa' + $bootstrapNonce
$bootstrapDirectory = Join-Path $PSScriptRoot ('bootstrap-' + $bootstrapNonce)
$bootstrapCompiler = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe'
[void](New-Item -ItemType Directory -Path $bootstrapDirectory)
try {
    Get-ChildItem -LiteralPath (Join-Path $bootstrapRoot 'bin') -Filter '*.dll' | Copy-Item -Destination $bootstrapDirectory
    $bootstrapSource = @'
using System;
using System.Data.Entity;
using CodeViet.Models;
using CodeViet.Services;
using System.Linq;
class BootstrapCheck {
    static void Expect(bool value, string message) { if (!value) throw new Exception(message); }
    static void Counts(CodeVietDb db) {
        Expect(db.Courses.Count()==5 && db.Chapters.Count()==22 && db.Lessons.Count()==44 && db.Exercises.Count()==49 && db.TestCases.Count()==145 && db.TestCases.Count(x=>!x.IsSample)==96, "Unexpected curriculum counts");
        Expect(db.Users.Count()==2, "Unexpected seeded user count");
        Expect(db.Courses.Count(x=>x.Language=="Java")==1 && db.Courses.Count(x=>x.Language=="C#")==4, "Unexpected course languages");
    }
    static void Main() {
        Database.SetInitializer(new CodeVietInitializer());
        using(var db = new CodeVietDb()) {
            db.Database.Initialize(false); Counts(db);
            db.LessonProgress.Add(new LessonProgress {UserId=2, LessonId=1, IsCompleted=true, CompletedAt=DateTime.UtcNow});
            db.Submissions.Add(new Submission {UserId=2, ExerciseId=2, SourceCode="// Authored bootstrap fixture", Status="AwaitingJudge", SubmittedAt=DateTime.UtcNow});
            db.SaveChanges();
        }
        using(var db = new CodeVietDb()) {
            db.Database.Initialize(true); Counts(db);
            Expect(db.LessonProgress.Count()==1 && db.Submissions.Count()==1, "Restart changed learner data");
            // A database from before the hidden tests: exercise 3 gets them; exercise 4 has a submission and stays as it is.
            db.TestCases.RemoveRange(db.TestCases.Where(x=>!x.IsSample && (x.ExerciseId==3 || x.ExerciseId==4)));
            db.Submissions.Add(new Submission {UserId=2, ExerciseId=4, SourceCode="// Authored bootstrap fixture", Status="AwaitingJudge", SubmittedAt=DateTime.UtcNow});
            db.SaveChanges();
        }
        using(var db = new CodeVietDb()) {
            db.Database.Initialize(true);
            Expect(db.TestCases.Count(x=>x.ExerciseId==3 && !x.IsSample)==2, "Existing database did not get the hidden tests");
            Expect(db.TestCases.Count(x=>x.ExerciseId==4 && !x.IsSample)==0, "Tests changed on an exercise with a submission");
        }
        Console.WriteLine("PASS fresh database: 5 courses, 22 chapters, 44 lessons, 49 exercises, 145 tests");
        Console.WriteLine("PASS reinitialization: no duplicate curriculum; progress and submission preserved");
        Console.WriteLine("PASS upgrade: hidden tests added once, none on an exercise with a submission");
    }
}
'@
    $bootstrapSourcePath = Join-Path $bootstrapDirectory 'BootstrapCheck.cs'
    [IO.File]::WriteAllText($bootstrapSourcePath, $bootstrapSource, (New-Object Text.UTF8Encoding $false))
    $bootstrapOutput = Join-Path $bootstrapDirectory 'BootstrapCheck.exe'
    & $bootstrapCompiler /nologo /langversion:7.3 /target:exe (('/out:' + $bootstrapOutput)) (('/reference:' + (Join-Path $bootstrapDirectory 'CodeViet.dll'))) (('/reference:' + (Join-Path $bootstrapDirectory 'EntityFramework.dll'))) /reference:System.Data.dll $bootstrapSourcePath
    if ($LASTEXITCODE -ne 0) { throw 'Bootstrap verifier did not compile.' }
    [xml]$bootstrapWebConfig = Get-Content -LiteralPath (Join-Path $bootstrapRoot 'Web.config') -Raw
    [xml]$bootstrapConfig = '<configuration></configuration>'
    foreach ($bootstrapSection in @('configSections','connectionStrings','entityFramework','runtime')) {
        $bootstrapNode = $bootstrapWebConfig.configuration.SelectSingleNode($bootstrapSection)
        if ($null -ne $bootstrapNode) { [void]$bootstrapConfig.DocumentElement.AppendChild($bootstrapConfig.ImportNode($bootstrapNode,$true)) }
    }
    $bootstrapConnectionBuilder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $bootstrapConfig.configuration.connectionStrings.add.connectionString
    $bootstrapConnectionBuilder['Initial Catalog'] = $bootstrapDatabase
    $bootstrapConfig.configuration.connectionStrings.add.connectionString = $bootstrapConnectionBuilder.ConnectionString
    $bootstrapConfig.Save($bootstrapOutput + '.config')
    & $bootstrapOutput
    if ($LASTEXITCODE -ne 0) { throw 'Fresh database verification failed.' }
    [IO.File]::WriteAllText((Join-Path $PSScriptRoot 'last-bootstrap-check.json'), '{"fresh_database":true,"reinitialization":true,"learner_data_preserved":true,"hidden_tests_upgrade":true}', (New-Object Text.UTF8Encoding $false))
} finally {
    # Cleanup is limited to this invocation's GUID-named database and directory.
    if ($bootstrapDatabase -notmatch '^CodeVietMvc5Qa[a-f0-9]{12}$') { throw 'Unexpected test database name.' }
    $bootstrapMaster = New-Object System.Data.SqlClient.SqlConnection 'Data Source=.\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Encrypt=False;Connect Timeout=10'
    try {
        $bootstrapMaster.Open()
        $bootstrapCleanup = $bootstrapMaster.CreateCommand()
        $bootstrapCleanup.CommandText = "IF DB_ID(@Name) IS NOT NULL DROP DATABASE [$bootstrapDatabase];"
        [void]$bootstrapCleanup.Parameters.AddWithValue('@Name', $bootstrapDatabase)
        [void]$bootstrapCleanup.ExecuteNonQuery()
    } finally { $bootstrapMaster.Dispose() }
    $bootstrapResolvedDirectory = [IO.Path]::GetFullPath($bootstrapDirectory)
    $bootstrapAllowedRoot = [IO.Path]::GetFullPath($PSScriptRoot) + [IO.Path]::DirectorySeparatorChar
    if (-not $bootstrapResolvedDirectory.StartsWith($bootstrapAllowedRoot,[StringComparison]::OrdinalIgnoreCase)) { throw 'Test directory is outside Tests.' }
    Remove-Item -LiteralPath $bootstrapResolvedDirectory -Recurse -Force
}
