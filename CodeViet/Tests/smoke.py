from pathlib import Path
from html.parser import HTMLParser
from html import unescape
from http.cookiejar import CookieJar
import json
import re
import time
import unicodedata
import uuid
import sys
from urllib.request import build_opener, Request, HTTPCookieProcessor, HTTPRedirectHandler
from urllib.error import HTTPError
from urllib.parse import urlencode

BASE = 'http://localhost:5085'
sys.stdout.reconfigure(encoding='utf-8')
NONCE = uuid.uuid4().hex[:12]
EMAIL = 'qa-' + NONCE + '@codeviet.local'
PASSWORD = 'SmokeTest123456'
checks = []
print(json.dumps({'test_nonce':NONCE}), flush=True)

class NoRedirect(HTTPRedirectHandler):
    def redirect_request(self, req, fp, code, msg, headers, newurl):
        return None

class Inputs(HTMLParser):
    def __init__(self):
        super().__init__()
        self.values = {}
        self.elements = []
    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        self.elements.append((tag, a))
        if tag == 'input' and 'name' in a:
            self.values[a['name']] = a.get('value', '')

class FormFields(HTMLParser):
    # Values an admin edit form posts back; the caller sets checkboxes explicitly.
    def __init__(self):
        super().__init__()
        self.values = {}
        self.field = None
        self.text = []
    def handle_starttag(self, tag, attrs):
        a = dict(attrs)
        if tag == 'input' and 'name' in a and a.get('type') != 'checkbox':
            self.values[a['name']] = a.get('value', '')
        elif tag in ('textarea', 'select') and 'name' in a:
            self.field, self.text = a['name'], []
            if tag == 'select': self.values[self.field] = ''
        elif tag == 'option' and self.field and 'selected' in a:
            self.values[self.field] = a.get('value', '')
    def handle_data(self, data):
        if self.field: self.text.append(data)
    def handle_endtag(self, tag):
        if tag == 'textarea' and self.field:
            # Like a browser, drop the newline Razor writes right after <textarea>.
            text = ''.join(self.text)
            self.values[self.field] = text[2:] if text.startswith('\r\n') else text[1:] if text.startswith('\n') else text
        if tag in ('textarea', 'select'): self.field = None

class Client:
    def __init__(self):
        self.opener = build_opener(HTTPCookieProcessor(CookieJar()), NoRedirect())
    def request(self, path, fields=None):
        req = Request(BASE + path, data=None if fields is None else urlencode(fields).encode(), headers={'Origin': BASE})
        try:
            response = self.opener.open(req, timeout=45)
        except HTTPError as error:
            response = error
        return response.code, response.read().decode('utf-8', 'replace'), response.headers
    def token(self, path):
        code, html, headers = self.request(path)
        assert code == 200, (path, code)
        parser = Inputs(); parser.feed(html)
        return parser.values['__RequestVerificationToken']
    def post(self, get_path, post_path, fields):
        data = dict(fields, __RequestVerificationToken=self.token(get_path))
        return self.request(post_path, data)

def check(name, condition):
    assert condition, name
    checks.append(name)
    print('PASS', name)

def elements(html, attribute):
    parser = Inputs(); parser.feed(html)
    return [a for tag, a in parser.elements if attribute in a]

def progress_for(html, course_id):
    return next(a for a in elements(html, 'data-completed') if a.get('data-course-id') == str(course_id))

def search(client, query):
    return client.request('/tim-kiem?' + urlencode({'q':query}))

def without_marks(text):
    text = ''.join(c for c in unicodedata.normalize('NFD', text) if not unicodedata.combining(c))
    return text.replace('đ', 'd').replace('Đ', 'D').lower()

# Trial runs and submissions need the judge worker (CodeViet.Judge.exe) to be running.
def judged(client, path, seconds=90):
    for _ in range(seconds * 2):
        state = json.loads(client.request(path)[1])
        if not state['pending']:
            return state
        time.sleep(0.5)
    raise AssertionError('the judge did not finish ' + path + '; is CodeViet.Judge.exe running?')

def run_code(client, exercise_id, source):
    status, body, _ = client.post('/bai-tap/%d' % exercise_id, '/Exercises/Run', {'ExerciseId':exercise_id, 'SourceCode':source})
    assert status == 200, ('run', status, body[:300])
    url = json.loads(body)['url']
    return url, judged(client, url)

guest = Client()
for path in ['/', '/Courses', '/Courses/Details/1', '/hoc/1', '/hoc/3', '/hoc/10', '/Exercises', '/bai-tap/2', '/Account/Login', '/Account/Register']:
    status, html, _ = guest.request(path)
    check('public page ' + path, status == 200 and 'Server Error' not in html)
check('guest cannot view progress', guest.request('/Progress')[0] == 302)
check('guest cannot view admin', guest.request('/Admin')[0] == 302)
status, html, _ = guest.request('/Exercises?q=T%C3%ADnh+t%E1%BB%95ng+hai+s%E1%BB%91')
check('exercise search', status == 200 and html.count('class="exercise-card"') == 1)
status, html, _ = guest.request('/Exercises?' + urlencode({'q':'List<int>'}))
check('exercise search accepts code', status == 200 and 'List&lt;int&gt;' in html)
check('header search on every page', '<form class="header-search" action="/tim-kiem" method="get" role="search">' in guest.request('/')[1])
lesson_title = unescape(re.search(r'<h1>(.*?)</h1>', guest.request('/hoc/3')[1], re.S).group(1))
for name, query in [('search finds lesson by title', lesson_title), ('search ignores marks and case', without_marks(lesson_title))]:
    status, html, _ = search(guest, query)
    check(name, status == 200 and 'href="/hoc/3"' in html)
status, html, _ = search(guest, 'tinh tong hai so')
check('search finds exercise without marks', status == 200 and 'href="/bai-tap/2"' in html)
status, html, _ = search(guest, '<script>alert(1)</script> List<int>')
check('search query with code is encoded', status == 200 and '&lt;script&gt;alert(1)&lt;/script&gt; List&lt;int&gt;' in html and '<script>alert' not in html)
status, html, _ = guest.request('/tim-kiem')
check('empty search lists nothing', status == 200 and 'class="search-hit"' not in html)
status, html, _ = guest.request('/bai-tap/2')
check('hidden tests not exposed', html.count('class="sample-grid"') == 1 and '-2\n7' not in html)
check('registration requires CSRF', guest.request('/Account/Register', {'FullName':'QA','Email':EMAIL,'Password':PASSWORD,'ConfirmPassword':PASSWORD})[0] >= 400)
for path in ['/Tests/curriculum-fixture.json','/Tests/last-run.json','/Database/CodeViet-schema.sql','/packages/EntityFramework.6.5.2/lib/net45/EntityFramework.dll']:
    check('internal file not served ' + path, guest.request(path)[0] in [302,403,404])

status, html, _ = guest.request('/Courses')
course_cards = elements(html, 'data-total')
course_ids = list(dict.fromkeys(int(a['data-course-id']) for a in course_cards))
check('five published courses', status == 200 and len(course_ids) == 5)
java_course_id = next(int(a['data-course-id']) for a in course_cards if a.get('data-language') == 'Java')
expected_lesson_counts = {course_id: (16 if course_id == java_course_id else 10 if course_id == 1 else 6) for course_id in course_ids}
check('catalog lesson counts are accurate', {int(a['data-course-id']): int(a['data-total']) for a in course_cards} == expected_lesson_counts)
for language, expected_count in [('C#',4),('Java',1)]:
    status, filtered, _ = guest.request('/Courses?' + urlencode({'language':language}))
    cards = elements(filtered, 'data-total')
    check('language catalog filter ' + language, status == 200 and len(cards) == expected_count and all(a.get('data-language') == language for a in cards))
check('unknown language rejected', guest.request('/Courses?language=JavaScript')[0] == 404)
course_lessons = {}
course_exercises = {}
for course_id in course_ids:
    status, html, _ = guest.request('/Courses/Details/' + str(course_id))
    lesson_ids = list(dict.fromkeys(int(a['data-lesson-id']) for a in elements(html, 'data-lesson-id') if 'href' in a))
    check('course syllabus ' + str(course_id), status == 200 and len(lesson_ids) == expected_lesson_counts[course_id])
    course_lessons[course_id] = lesson_ids
    for lesson_id in [lesson_ids[0], lesson_ids[-1]]:
        status, lesson_html, _ = guest.request('/hoc/' + str(lesson_id))
        roots = elements(lesson_html, 'data-lesson-id')
        check('lesson belongs to selected course ' + str(lesson_id), status == 200 and any(a.get('data-course-id') == str(course_id) for a in roots))
        pagination = re.search(r'<div class="lesson-pagination">(.*?)</div>', lesson_html, re.S)
        pagination_ids = [int(value) for value in re.findall(r'href="/hoc/(\d+)"', pagination.group(1))] if pagination else []
        check('pagination stays within course ' + str(lesson_id), pagination is not None and all(value in lesson_ids for value in pagination_ids))
    status, filtered, _ = guest.request('/Exercises?course=' + str(course_id))
    exercise_cards = elements(filtered, 'data-exercise-id')
    course_exercises[course_id] = [int(a['data-exercise-id']) for a in exercise_cards]
    check('course exercise filter ' + str(course_id), status == 200 and len(exercise_cards) == (16 if course_id == java_course_id else 15 if course_id == 1 else 6) and all(a.get('data-course-id') == str(course_id) for a in exercise_cards))
check('unknown course returns 404', guest.request('/Courses/Details/999999')[0] == 404)
check('chapter from another course rejected', guest.request('/Exercises?course=2&chapter=1')[0] == 404)

student = Client()
status, _, headers = student.post('/Account/Register', '/Account/Register', {'FullName':'CodeViet QA', 'Email':EMAIL, 'Password':PASSWORD, 'ConfirmPassword':PASSWORD, 'Role':'Admin'})
check('registration succeeds', status == 302)
check('role overposting rejected', student.request('/Admin')[0] in [302, 403])
status, html, _ = student.request('/Progress')
check('new account has no progress', status == 200 and all(a['data-completed'] == '0' for a in elements(html, 'data-completed')) and len(elements(html, 'data-completed')) == 5)
status, _, _ = student.post('/hoc/3', '/Learn/Complete/3', {})
check('complete lesson saves', status == 302)
student.post('/hoc/3', '/Learn/Complete/3', {})
status, html, _ = student.request('/Progress')
check('completion is idempotent', progress_for(html, 1)['data-completed'] == '1' and progress_for(html, 1)['data-total'] == '10')
new_course_id = next(value for value in course_ids if value != 1)
new_lesson_id = course_lessons[new_course_id][0]
status, _, _ = student.post('/hoc/' + str(new_lesson_id), '/Learn/Complete/' + str(new_lesson_id), {})
check('new course completion saves', status == 302)
status, html, _ = student.request('/Progress')
check('course progress is independent', progress_for(html, 1)['data-completed'] == '1' and progress_for(html, new_course_id)['data-completed'] == '1' and progress_for(html, new_course_id)['data-total'] == '6')
java_lesson_id = course_lessons[java_course_id][0]
status, _, _ = student.post('/hoc/' + str(java_lesson_id), '/Learn/Complete/' + str(java_lesson_id), {})
check('Java lesson completion saves', status == 302)
status, html, _ = student.request('/Progress')
check('Java progress independent of C#', progress_for(html, 1)['data-completed'] == '1' and progress_for(html, java_course_id)['data-completed'] == '1' and progress_for(html, java_course_id)['data-total'] == '16')
source = 'using System; class Program { static void Main() { if (1 < 2) Console.WriteLine("<script>QA</script>"); } }'
status, _, _ = student.post('/bai-tap/2', '/Exercises/Submit', {'ExerciseId':2, 'SourceCode':source})
check('code with HTML characters saves', status == 302)
status, html, _ = student.request('/Progress')
match = re.search(r'href="(/Progress/Submission/\d+)"', html)
check('submission listed in private history', match is not None)
status, html, _ = student.request(match.group(1))
check('code is HTML encoded', status == 200 and '&lt;script&gt;QA&lt;/script&gt;' in html and '<script>QA</script>' not in html)
check('wrong output judged as wrong answer', judged(student, match.group(1).replace('/Submission/', '/SubmissionStatus/'))['status'] == 'WrongAnswer')
check('cannot view another student submission', student.request('/Progress/Submission/1')[0] == 404)
java_exercise_id = course_exercises[java_course_id][0]
status, html, _ = student.request('/bai-tap/' + str(java_exercise_id))
check('Java editor uses Main.java', status == 200 and 'Main.java' in html and 'public class Main' in html and 'using System;' not in html)
check('Java exercise shows only sample test', html.count('class="sample-grid"') == 1)
java_source = 'public class Main { public static void main(String[] args) { System.out.println("<script>QA Java</script>"); } }'
status, _, _ = student.post('/bai-tap/' + str(java_exercise_id), '/Exercises/Submit', {'ExerciseId':java_exercise_id,'SourceCode':java_source})
check('Java source saves without false grading', status == 302)
status, html, _ = student.request('/Progress')
java_match = re.search(r'href="(/Progress/Submission/\d+)"', html)
status, html, _ = student.request(java_match.group(1))
check('Java history preserves language and encoded code', status == 200 and 'Main.java' in html and '&lt;script&gt;QA Java&lt;/script&gt;' in html)

# The judge: sample-test runs, the sandbox, and submissions judged on hidden tests too.
csharp_sum = 'using System; class Program { static void Main() { long a = long.Parse(Console.ReadLine()); long b = long.Parse(Console.ReadLine()); Console.WriteLine(a + b); } }'
run_url, state = run_code(student, 2, csharp_sum)
check('run passes the sample tests', state['status'] == 'Accepted' and len(state['results']) == 1 and state['results'][0]['output'].strip() == state['results'][0]['expected'].strip())
check('run shows compile errors', run_code(student, 2, 'class Program { static void Main() { int x = } }')[1]['message'].count('CS1525') > 0)
site_file = str(Path(__file__).resolve().parents[1] / 'Web.config')
escape = 'class Program { static void Main() { string open = ""; try { var c = new System.Net.Sockets.TcpClient(); if (c.ConnectAsync("127.0.0.1", 5085).Wait(500)) open += "network "; } catch (System.Exception) { } try { System.IO.File.ReadAllText(@"' + site_file + '"); open += "files "; } catch (System.Exception) { } try { System.IO.File.WriteAllText("escape.txt", "x"); open += "writes "; } catch (System.Exception) { } try { System.Diagnostics.Process.Start("cmd.exe", "/c exit"); open += "processes"; } catch (System.Exception) { } System.Console.Write(open == "" ? "BLOCKED" : open); } }'
check('sandbox blocks network, site files, writes and processes', run_code(student, 2, escape)[1]['results'][0]['output'] == 'BLOCKED')
check('endless loop stops at the time limit', run_code(student, 2, 'class Program { static void Main() { while (true) { } } }')[1]['status'] == 'TimeLimitExceeded')
java_page = student.request('/bai-tap/' + str(java_exercise_id))[1]
java_sample = unescape(re.search(r'<h3>ĐẦU RA</h3><pre>(.*?)</pre>', java_page, re.S).group(1)).replace('\r', '')
java_print = 'public class Main { public static void main(String[] args) { System.out.print("' + java_sample.replace('\\', '\\\\').replace('"', '\\"').replace('\n', '\\n') + '"); } }'
check('Java run passes the sample tests', run_code(student, java_exercise_id, java_print)[1]['status'] == 'Accepted')
check('guest cannot run code', guest.post('/bai-tap/2', '/Exercises/Run', {'ExerciseId':2, 'SourceCode':csharp_sum})[0] == 302)
status, _, _ = student.post('/bai-tap/2', '/Exercises/Submit', {'ExerciseId':2, 'SourceCode':csharp_sum})
check('correct submission saves', status == 302)
submission_path = re.search(r'href="(/Progress/Submission/\d+)"', student.request('/Progress')[1]).group(1)
state = judged(student, submission_path.replace('/Submission/', '/SubmissionStatus/'))
check('submission judged on every test', state['status'] == 'Accepted' and state['score'] == 100)
status, html, _ = student.request(submission_path)
check('hidden test data stays hidden after judging', html.count('class="test-result"') == 3 and html.count('Test ẩn') == 2 and '-2\n7' not in html and '-2\r\n7' not in html)
# Trial runs must not hold back submissions: with other learners' runs waiting, the submission still goes next.
other_learners = []
for suffix in 'bc':
    client = Client()
    status, _, _ = client.post('/Account/Register', '/Account/Register', {'FullName':'CodeViet QA', 'Email':'qa-%s-%s@codeviet.local' % (NONCE, suffix), 'Password':PASSWORD, 'ConfirmPassword':PASSWORD})
    assert status == 302, ('register', suffix, status)
    other_learners.append(client)
def start_slow_run(client):
    status, body, _ = client.post('/bai-tap/2', '/Exercises/Run', {'ExerciseId':2, 'SourceCode':'class Program { static void Main() { System.Threading.Thread.Sleep(1500); } }'})
    assert status == 200, ('run', status, body[:300])
    return json.loads(body)['url']
first_run = start_slow_run(student)
for _ in range(300):
    if json.loads(student.request(first_run)[1])['status'] != 'AwaitingJudge':
        break
    time.sleep(0.1)
waiting_runs = [(client, start_slow_run(client)) for client in other_learners]
student.post('/bai-tap/2', '/Exercises/Submit', {'ExerciseId':2, 'SourceCode':csharp_sum})
queued = re.search(r'href="(/Progress/Submission/\d+)"', student.request('/Progress')[1]).group(1)
judged(student, queued.replace('/Submission/', '/SubmissionStatus/'))
check('trial runs do not hold back submissions', json.loads(waiting_runs[-1][0].request(waiting_runs[-1][1])[1])['pending'])
for client, url in waiting_runs:
    judged(client, url)

admin = Client()
status, _, headers = admin.post('/Account/Login', '/Account/Login', {'Email':'admin@codeviet.local','Password':'Admin@123456','ReturnUrl':'https://example.invalid/'})
check('login avoids external redirects', status == 302 and headers.get('Location','').startswith('/Progress'))
check('internal fixture denied even to admin', admin.request('/Tests/curriculum-fixture.json')[0] in [302,403,404])
check('another user cannot read a run', admin.request(run_url)[0] == 404)
for path in ['/Admin','/Admin/Course/1','/Admin/Course/' + str(java_course_id),'/Admin/Course','/Admin/Chapter/1','/Admin/Chapter','/Admin/Lesson/3','/Admin/Lesson','/Admin/Exercise/2','/Admin/Exercise','/Admin/Tests/2','/Admin/Test?exerciseId=3']:
    status, html, _ = admin.request(path)
    check('admin view '+path, status == 200 and 'Server Error' not in html)
status, html, _ = admin.post('/Admin/Course/1', '/Admin/Course', {'CourseId':1,'Slug':'csharp-co-ban','Title':'QA language guard','Language':'Java','Description':'QA language guard','Level':'QA','Prerequisites':'','ReferenceTitle':'','ReferenceUrl':'','ReferenceNote':'','SortOrder':1,'IsPublished':'true'})
check('existing course language is immutable', status == 200 and 'được giữ cố định' in unescape(html))
status, html, _ = admin.post('/Admin/Chapter/1', '/Admin/Chapter', {'ChapterId':1,'CourseId':java_course_id,'Title':'QA hierarchy guard','SortOrder':9002,'IsPublished':'true'})
check('authored chapter cannot change language', status == 200 and 'không thể chuyển sang ngôn ngữ khác' in unescape(html))
course_fields = {'CourseId':0,'Slug':'qa-'+NONCE,'Title':'QA Course '+NONCE,'Language':'C#','Description':'Curriculum QA fixture','Level':'QA','Prerequisites':'','ReferenceTitle':'','ReferenceUrl':'','ReferenceNote':'','SortOrder':9000,'IsPublished':'false'}
status, _, _ = admin.post('/Admin/Course', '/Admin/Course', course_fields)
check('admin can create course draft', status == 302)
check('course draft visible to admin', 'QA Course '+NONCE in admin.request('/Admin')[1])
check('course draft hidden publicly', 'QA Course '+NONCE not in guest.request('/Courses')[1])
check('course draft hidden from search', 'class="search-hit"' not in search(guest, 'QA Course '+NONCE)[1])
status, html, _ = admin.post('/Admin/Course', '/Admin/Course', dict(course_fields, Slug='csharp-co-ban', SortOrder=9001))
check('duplicate course slug rejected', status == 200 and 'đã được sử dụng' in unescape(html))
status, html, _ = admin.post('/Admin/Course', '/Admin/Course', dict(course_fields, Slug='qa-url-'+NONCE, SortOrder=9001, ReferenceUrl='ftp://example.com/book'))
check('course reference requires HTTP or HTTPS', status == 200 and 'http://' in html)
status, html, _ = admin.post('/Admin/Course', '/Admin/Course', dict(course_fields, Slug='qa-lang-'+NONCE, SortOrder=9001, Language='JavaScript'))
check('unsupported course language rejected', status == 200 and 'validation-summary-errors' in html)
check('unknown admin course returns 404', admin.request('/Admin/Course/999999')[0] == 404)
status, _, _ = admin.post('/Admin/Chapter', '/Admin/Chapter', {'ChapterId':0,'CourseId':1,'Title':'QA '+NONCE,'SortOrder':9000,'IsPublished':'false'})
check('admin can create chapter draft', status == 302)
status, html, _ = admin.request('/Admin')
check('created chapter visible to admin', 'QA '+NONCE in html)
check('chapter draft hidden publicly', 'QA '+NONCE not in guest.request('/')[1])

def admin_form(path):
    status, html, _ = admin.request(path)
    assert status == 200, (path, status)
    parser = FormFields(); parser.feed(html)
    return parser.values
def home_links(prefix):
    status, html, _ = guest.request('/')
    assert status == 200, ('/', status)
    return [int(value) for value in re.findall(r'href="/' + prefix + r'/(\d+)"', html)]
def resolves(prefix, ids):
    return all(guest.request('/%s/%d' % (prefix, value))[0] == 200 for value in ids)
first_csharp_course = next(int(a['data-course-id']) for a in course_cards if a.get('data-language') == 'C#')
start_lessons, start_exercises = home_links('hoc'), home_links('bai-tap')
check('home starts at first C# lesson', start_lessons == [course_lessons[first_csharp_course][0]] and resolves('hoc', start_lessons))
check('home exercise link is published', len(start_exercises) == 1 and resolves('bai-tap', start_exercises))
# Hide what the home page links to, then restore it: the links must follow published content, not fixed IDs.
for prefix, kind, hidden in [('hoc', 'Lesson', start_lessons[0]), ('bai-tap', 'Exercise', start_exercises[0])]:
    edit_path = '/Admin/%s/%d' % (kind, hidden)
    fields = admin_form(edit_path)
    link = 'href="/%s/%d"' % (prefix, hidden)
    check('search finds home ' + kind.lower(), link in search(guest, fields['Title'])[1])
    try:
        check('admin hides home ' + kind.lower(), admin.post(edit_path, '/Admin/' + kind, dict(fields, IsPublished='false'))[0] == 302)
        links = home_links(prefix)
        check('home skips hidden ' + kind.lower(), len(links) == 1 and hidden not in links and resolves(prefix, links))
        check('search skips hidden ' + kind.lower(), link not in search(guest, fields['Title'])[1])
    finally:
        restored = admin.post(edit_path, '/Admin/' + kind, dict(fields, IsPublished='true'))[0]
    check('home ' + kind.lower() + ' restored', restored == 302 and guest.request('/%s/%d' % (prefix, hidden))[0] == 200)

# Lesson text and statements quote generic types such as HashSet<T>; request validation must not reject them.
status, html, _ = admin.request('/Admin')
qa_chapter_id = int(re.search(r'<strong>QA ' + NONCE + r'</strong>.*?href="/Admin/Chapter/(\d+)"', html, re.S).group(1))
status, _, _ = admin.post('/Admin/Lesson', '/Admin/Lesson', {'LessonId':0,'ChapterId':qa_chapter_id,'Title':'QA lesson '+NONCE,'ContentHtml':'HashSet<T> giữ giá trị duy nhất khi a < b.\n<script>alert("qa")</script>','SampleCode':'var seen = new HashSet<int>();','SortOrder':1,'IsPublished':'false'})
check('admin saves lesson text with generics', status == 302)
status, html, _ = admin.request('/Admin')
qa_lesson_id = int(re.search(r'<strong>QA lesson ' + NONCE + r'</strong>.*?href="/Admin/Lesson/(\d+)"', html, re.S).group(1))
status, html, _ = admin.request('/Admin/Lesson/' + str(qa_lesson_id))
check('lesson text with generics stored and encoded', status == 200 and 'HashSet&lt;T&gt;' in html and '<script>alert' not in html and guest.request('/hoc/' + str(qa_lesson_id))[0] == 404)
check('lesson draft hidden from search', 'class="search-hit"' not in search(guest, 'QA lesson '+NONCE)[1])
status, _, _ = admin.post('/Admin/Exercise', '/Admin/Exercise', {'ExerciseId':0,'LessonId':qa_lesson_id,'Title':'QA exercise '+NONCE,'Statement':'Dùng HashSet<int> để đếm; in <b>một</b> dòng.','StarterCode':'','TimeLimitMs':2000,'MemoryLimitMb':128,'IsPublished':'false'})
check('admin saves exercise statement with generics', status == 302)
status, html, _ = admin.request('/Admin')
qa_exercise_id = int(re.search(r'<strong>QA exercise ' + NONCE + r'</strong>.*?href="/Admin/Exercise/(\d+)"', html, re.S).group(1))
status, html, _ = admin.request('/Admin/Exercise/' + str(qa_exercise_id))
check('exercise statement with generics stored and encoded', status == 200 and 'HashSet&lt;int&gt;' in html and '<b>một</b>' not in html)

# Content rules. Rejected posts also leave Title blank, so a broken rule still cannot move or save anything.
java_chapter_id = int(admin_form('/Admin/Lesson/' + str(java_lesson_id))['ChapterId'])
lesson_fields = {'ContentHtml':'QA','SampleCode':'','IsPublished':'false'}
exercise_fields = {'Statement':'QA','StarterCode':'','TimeLimitMs':2000,'MemoryLimitMb':128,'IsPublished':'false'}
for name, kind, fields, message in [
    ('lesson cannot move to another language', 'Lesson', dict(lesson_fields, LessonId=qa_lesson_id, ChapterId=java_chapter_id, SortOrder=9003), 'Bài học không thể chuyển sang ngôn ngữ khác'),
    ('exercise cannot move to another language', 'Exercise', dict(exercise_fields, ExerciseId=qa_exercise_id, LessonId=java_lesson_id), 'Bài tập không thể chuyển sang ngôn ngữ khác'),
    ('duplicate chapter order rejected', 'Chapter', {'ChapterId':0,'CourseId':1,'SortOrder':9000,'IsPublished':'false'}, 'Thứ tự này đã được sử dụng trong học phần'),
    ('duplicate lesson order rejected', 'Lesson', dict(lesson_fields, LessonId=0, ChapterId=qa_chapter_id, SortOrder=1), 'không trùng trong chương'),
    ('chapter requires existing course', 'Chapter', {'ChapterId':0,'CourseId':999999,'SortOrder':9004,'IsPublished':'false'}, 'Chọn học phần hợp lệ'),
    ('lesson requires existing chapter', 'Lesson', dict(lesson_fields, LessonId=0, ChapterId=999999, SortOrder=1), 'Chọn chương hợp lệ'),
    ('exercise requires existing lesson', 'Exercise', dict(exercise_fields, ExerciseId=0, LessonId=999999), 'Chọn bài học hợp lệ'),
]:
    status, html, _ = admin.post('/Admin/' + kind, '/Admin/' + kind, dict(fields, Title=''))
    check(name, status == 200 and message in unescape(html))
exercise_path = '/Admin/Exercise/' + str(qa_exercise_id)
status, html, _ = admin.post(exercise_path, '/Admin/Exercise', dict(admin_form(exercise_path), IsPublished='true'))
still_draft = not any(a.get('name') == 'IsPublished' and 'checked' in a for a in elements(admin.request(exercise_path)[1], 'name'))
check('exercise without tests stays draft', status == 200 and 'thêm bộ kiểm thử trước khi xuất bản' in unescape(html) and still_draft)
# Exercise 2 has the student's submission. Oversized input means a broken lock re-renders the form instead of saving.
status, _, headers = admin.post('/Admin/Test?exerciseId=2', '/Admin/Test', {'TestCaseId':0,'ExerciseId':2,'InputData':'x' * 4001,'ExpectedOutput':'','IsSample':'false','SortOrder':999})
check('tests locked after submissions', status == 302 and headers.get('Location', '').endswith('/Admin/Tests/2') and re.search(r'class="notice error"[^>]*>Bộ kiểm thử đã có bài nộp', unescape(admin.request('/Admin/Tests/2')[1])) is not None)
# User management: role changes and locks apply at the account's next request, without signing in again.
status, html, _ = admin.request('/Admin/Users?' + urlencode({'q':EMAIL}))
qa_user = re.search(r'href="/Admin/User/(\d+)"', html)
check('admin finds a user by email', status == 200 and EMAIL in html and qa_user is not None)
qa_user_id = qa_user.group(1)
qa_user_path = '/Admin/User/' + qa_user_id
check('learner cannot open user management', student.request('/Admin/Users')[0] in [302, 403])
status, html, _ = admin.request(qa_user_path)
check('user page lists the learner submissions', status == 200 and 'href="' + submission_path + '"' in html)
check('admin can read a learner submission', admin.request(submission_path)[0] == 200)
status, _, _ = admin.post(qa_user_path, '/Admin/UserRole/' + qa_user_id, {'role':'Admin'})
check('promotion applies without signing in again', status == 302 and student.request('/Admin')[0] == 200)
status, _, _ = admin.post(qa_user_path, '/Admin/UserRole/' + qa_user_id, {'role':'Student'})
check('demotion applies without signing in again', status == 302 and student.request('/Admin')[0] in [302, 403])
status, _, _ = admin.post(qa_user_path, '/Admin/UserLock/' + qa_user_id, {'locked':'true'})
check('locked account is signed out at its next request', status == 302 and student.request('/Progress')[0] == 302)
status, html, _ = student.post('/Account/Login', '/Account/Login', {'Email':EMAIL, 'Password':PASSWORD})
check('locked account cannot sign in', status == 200 and 'bị khóa' in unescape(html))
admin.post(qa_user_path, '/Admin/UserLock/' + qa_user_id, {'locked':'false'})
status, _, _ = student.post('/Account/Login', '/Account/Login', {'Email':EMAIL, 'Password':PASSWORD})
check('unlocked account signs in again', status == 302 and student.request('/Progress')[0] == 200)
admin_id = re.search(r'href="/Admin/User/(\d+)"', admin.request('/Admin/Users?' + urlencode({'q':'admin@codeviet.local'}))[1]).group(1)
admin.post('/Admin/User/' + admin_id, '/Admin/UserRole/' + admin_id, {'role':'Student'})
admin.post('/Admin/User/' + admin_id, '/Admin/UserLock/' + admin_id, {'locked':'true'})
status, html, _ = admin.request('/Admin/User/' + admin_id)
check('admin cannot demote or lock themselves', status == 200 and 'không thể tự khóa' in unescape(html) and admin.request('/Admin/Users')[0] == 200)

# Basic C# exercises: correct code passes every test, and code that only prints the sample output does not.
def submit(client, exercise_id, source):
    status, _, _ = client.post('/bai-tap/%d' % exercise_id, '/Exercises/Submit', {'ExerciseId':exercise_id, 'SourceCode':source})
    assert status == 302, ('submit', exercise_id, status)
    path = re.search(r'href="(/Progress/Submission/\d+)"', client.request('/Progress')[1]).group(1)
    return judged(client, path.replace('/Submission/', '/SubmissionStatus/'))
read_int = 'int.Parse(Console.ReadLine())'
read_two = 'int a = ' + read_int + '; int b = ' + read_int + '; '
read_n = 'int n = ' + read_int + '; '
basic_solutions = [
    read_two + 'Console.WriteLine(a - b);',
    read_two + 'Console.WriteLine(a * b);',
    read_two + 'Console.WriteLine(a % b);',
    read_n + 'Console.WriteLine(n % 2 == 0 ? "CHAN" : "LE");',
    read_two + 'Console.WriteLine(Math.Max(a, b));',
    read_n + 'Console.WriteLine(n >= 5 ? "DAT" : "CHUA DAT");',
    read_n + 'for (int i = 1; i <= n; i++) Console.WriteLine(i);',
    read_n + 'int sum = 0; for (int i = 1; i <= n; i++) sum += i; Console.WriteLine(sum);',
    read_n + 'Console.WriteLine(n / 2);',
    read_two + 'Console.WriteLine(Math.Max(Math.Max(a, b), ' + read_int + '));',
    'int sum = 0; foreach (string part in Console.ReadLine().Split(\' \')) sum += int.Parse(part); Console.WriteLine(sum);',
    'Console.WriteLine(Console.ReadLine().Length);',
    read_two + 'Console.WriteLine(Cong(a, b));',
]
for exercise_id, body in zip(course_exercises[1][2:], basic_solutions):
    state = submit(student, exercise_id, 'using System; class Program { static int Cong(int a, int b) { return a + b; } static void Main() { ' + body + ' } }')
    sample = unescape(re.search(r'<h3>ĐẦU RA</h3><pre>(.*?)</pre>', student.request('/bai-tap/%d' % exercise_id)[1], re.S).group(1)).replace('\r', '')
    printed = submit(student, exercise_id, 'class Program { static void Main() { System.Console.Write("' + sample.replace('\n', '\\n') + '"); } }')
    check('exercise %d accepts correct code and rejects the printed sample' % exercise_id, state['status'] == 'Accepted' and state['score'] == 100 and printed['status'] == 'WrongAnswer')

# Passwords: a change needs the current password and ends other sessions; an administrator can reset a forgotten one.
CHANGE_PASSWORD = '/Account/ChangePassword'
NEW_PASSWORD = 'SmokeChanged123456'
def signs_in(email, password):
    return Client().post('/Account/Login', '/Account/Login', {'Email':email, 'Password':password})[0] == 302
check('guest cannot change a password', guest.request(CHANGE_PASSWORD)[0] == 302)
check('password change requires CSRF', student.request(CHANGE_PASSWORD, {'CurrentPassword':PASSWORD, 'NewPassword':NEW_PASSWORD, 'ConfirmPassword':NEW_PASSWORD})[0] >= 400)
status, html, _ = student.post(CHANGE_PASSWORD, CHANGE_PASSWORD, {'CurrentPassword':'NotThePassword1', 'NewPassword':NEW_PASSWORD, 'ConfirmPassword':NEW_PASSWORD})
check('password change needs the current password', status == 200 and 'hiện tại chưa đúng' in unescape(html))
for name, new_password, confirmation, message in [
    ('new password needs letters and digits', 'onlyletters', 'onlyletters', 'cần có chữ và số'),
    ('new password must be confirmed', NEW_PASSWORD, 'Different123', 'chưa khớp'),
    ('new password must differ from the current one', PASSWORD, PASSWORD, 'cần khác mật khẩu hiện tại'),
]:
    status, html, _ = student.post(CHANGE_PASSWORD, CHANGE_PASSWORD, {'CurrentPassword':PASSWORD, 'NewPassword':new_password, 'ConfirmPassword':confirmation})
    check(name, status == 200 and message in unescape(html))
other_device = Client()
other_device.post('/Account/Login', '/Account/Login', {'Email':EMAIL, 'Password':PASSWORD})
check('second session is open', other_device.request('/Progress')[0] == 200)
status, _, _ = student.post(CHANGE_PASSWORD, CHANGE_PASSWORD, {'CurrentPassword':PASSWORD, 'NewPassword':NEW_PASSWORD, 'ConfirmPassword':NEW_PASSWORD})
check('password change keeps this session', status == 302 and student.request('/Progress')[0] == 200)
check('password change ends other sessions', other_device.request('/Progress')[0] == 302)
check('only the new password signs in', signs_in(EMAIL, NEW_PASSWORD) and not signs_in(EMAIL, PASSWORD))
reset_path = '/Admin/UserPassword/' + qa_user_id
check('learner cannot reset a password', student.post('/Progress', reset_path, {})[0] in [302, 403])
check('reset requires CSRF', admin.request(reset_path, {})[0] >= 400)
status, _, _ = admin.post(qa_user_path, reset_path, {})
html = admin.request(qa_user_path)[1]
temporary = re.search(r'id="temporary-password">([^<]+)<', html)
check('reset shows a temporary password once', status == 302 and temporary is not None and 'id="temporary-password"' not in admin.request(qa_user_path)[1])
check('reset ends the sessions of the account', student.request('/Progress')[0] == 302)
check('temporary password follows the password rule', re.search(r'^(?=.*[A-Za-z])(?=.*\d).{12}$', temporary.group(1)) is not None)
check('only the temporary password signs in', signs_in(EMAIL, temporary.group(1)) and not signs_in(EMAIL, NEW_PASSWORD))
admin.post('/Admin/User/' + admin_id, '/Admin/UserPassword/' + admin_id, {})
status, html, _ = admin.request('/Admin/User/' + admin_id)
check('admin cannot reset their own password', status == 200 and 'id="temporary-password"' not in html and signs_in('admin@codeviet.local', 'Admin@123456'))

status, sql, _ = admin.request('/Admin/Schema')
check('admin schema export', status == 200 and 'CREATE TABLE' in sql.upper() and '[dbo].[Users]' in sql and '[dbo].[Courses]' in sql and '[CourseId]' in sql and '[Language]' in sql and '[ReferenceNote]' in sql)
database = Path(__file__).resolve().parents[1] / 'Database'
database.mkdir(exist_ok=True)
(database/'CodeViet-schema.sql').write_text(sql, encoding='utf-8')
check('guest cannot export schema', guest.request('/Admin/Schema')[0] == 302)
result = {'passed':len(checks),'checks':checks,'nonce':NONCE,'test_email':EMAIL}
(Path(__file__).parent/'last-run.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({'passed':len(checks),'cleanup_nonce':NONCE}))
