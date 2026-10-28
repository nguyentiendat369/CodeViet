"""Compile trusted curriculum examples and verify their exercise I/O offline.

This checks authored samples only; it is not the website's submission runner.
Export the fixture using export-curriculum.ps1 before running this script.
"""
from pathlib import Path
import json
import subprocess
import tempfile
import argparse
import sys

sys.stdout.reconfigure(encoding='utf-8')

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_CSC = Path(r'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe')
DEFAULT_JDK = Path(r'C:\Program Files\Android\Android Studio\jbr\bin')
parser = argparse.ArgumentParser()
parser.add_argument('--fixture', type=Path, default=ROOT / 'Tests' / 'curriculum-fixture.json')
parser.add_argument('--compiler', type=Path, default=DEFAULT_CSC)
parser.add_argument('--jdk-bin', type=Path, default=DEFAULT_JDK)
args = parser.parse_args()
fixture = json.loads(args.fixture.read_text(encoding='utf-8-sig'))
lessons = fixture['lessons']
results = []

def normalized(value):
    return value.replace('\r\n', '\n').replace('\r', '\n').rstrip()

# Some Windows Java launchers do not preserve Unicode command-line paths.
# Use an owned temporary directory; the authored sources stay in the project.
temporary_root = Path(tempfile.gettempdir()).resolve()
with tempfile.TemporaryDirectory(prefix='codeviet-curriculum-', dir=temporary_root) as directory:
    work = Path(directory).resolve()
    assert work.parent == temporary_root, 'Unexpected temporary compilation directory'
    for lesson in lessons:
        language = lesson.get('Language', 'C#')
        lesson_directory = work / ('lesson-' + str(lesson['LessonId']))
        lesson_directory.mkdir()
        if language == 'Java':
            source = lesson_directory / 'Main.java'
            source.write_text(lesson['SampleCode'], encoding='utf-8')
            build_command = [str(args.jdk_bin / 'javac.exe'), '--release', '8', '-encoding', 'UTF-8', '-d', str(lesson_directory), str(source)]
            run_command = [str(args.jdk_bin / 'java.exe'), '-cp', str(lesson_directory), 'Main']
        elif language == 'C#':
            source = lesson_directory / 'Program.cs'
            output = lesson_directory / 'Program.exe'
            source.write_text(lesson['SampleCode'], encoding='utf-8-sig')
            build_command = [str(args.compiler), '/nologo', '/langversion:7.3', '/target:exe', '/out:' + str(output), str(source)]
            run_command = [str(output)]
        else:
            raise ValueError('Unsupported curriculum language: ' + language)
        build = subprocess.run(build_command, capture_output=True, text=True, timeout=30)
        assert build.returncode == 0, lesson['Title'] + '\n' + build.stdout + build.stderr
        case_count = 0
        for case in lesson['tests']:
            run = subprocess.run(run_command, input=case['InputData'] + '\n', capture_output=True, text=True, timeout=5)
            assert run.returncode == 0, lesson['Title'] + '\n' + run.stderr
            assert normalized(run.stdout) == normalized(case['ExpectedOutput']), (lesson['Title'], case['InputData'], case['ExpectedOutput'], run.stdout)
            case_count += 1
        results.append({'lesson_id': lesson['LessonId'], 'title': lesson['Title'], 'language': language, 'compiled': True, 'passed_cases': case_count})
        print('PASS', lesson['Title'], '(' + str(case_count) + ' cases)', flush=True)

result = {'compiled_lessons': len(results), 'passed_cases': sum(item['passed_cases'] for item in results), 'languages': {language: {'compiled_lessons': sum(item['language']==language for item in results), 'passed_cases':sum(item['passed_cases'] for item in results if item['language']==language)} for language in ['C#','Java']}, 'results': results}
(ROOT / 'Tests' / 'last-curriculum-check.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({key: value for key, value in result.items() if key != 'results'}))
