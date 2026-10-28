$ErrorActionPreference = 'Stop'
$codeVietProject = Join-Path $PSScriptRoot 'CodeViet.csproj'
$codeVietMsBuild = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
$codeVietIis = 'C:\Program Files\IIS Express\iisexpress.exe'
if (-not (Test-Path -LiteralPath $codeVietMsBuild)) { throw 'Open CodeViet.sln in Visual Studio and build the project.' }
if (-not (Test-Path -LiteralPath $codeVietIis)) { throw 'IIS Express is required.' }
& $codeVietMsBuild $codeVietProject /t:Build /p:Configuration=Debug /p:UseSharedCompilation=false /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'The project could not be built.' }
Write-Output 'CodeViet: http://localhost:5085/'
Write-Output 'Press Q in the IIS Express console to stop.'
& $codeVietIis ('/path:' + $PSScriptRoot) /port:5085 /systray:false
