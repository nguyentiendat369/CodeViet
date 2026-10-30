$ErrorActionPreference = 'Stop'
$codeVietSolution = Join-Path $PSScriptRoot 'CodeViet.sln'
$codeVietJudge = Join-Path $PSScriptRoot 'Judge\bin\CodeViet.Judge.exe'
$codeVietMsBuild = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
$codeVietIis = 'C:\Program Files\IIS Express\iisexpress.exe'
if (-not (Test-Path -LiteralPath $codeVietMsBuild)) { throw 'Open CodeViet.sln in Visual Studio and build the project.' }
if (-not (Test-Path -LiteralPath $codeVietIis)) { throw 'IIS Express is required.' }
& $codeVietMsBuild $codeVietSolution /t:Build /p:Configuration=Debug /p:UseSharedCompilation=false /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'The project could not be built.' }
# The judge runs learner code in its own window; stopping IIS Express below stops it too.
$codeVietJudgeProcess = Start-Process -FilePath $codeVietJudge -WorkingDirectory (Split-Path $codeVietJudge) -PassThru
Write-Output 'CodeViet: http://localhost:5085/'
Write-Output 'Press Q in the IIS Express console to stop.'
try { & $codeVietIis ('/path:' + $PSScriptRoot) /port:5085 /systray:false }
finally { if (-not $codeVietJudgeProcess.HasExited) { Stop-Process -Id $codeVietJudgeProcess.Id } }
