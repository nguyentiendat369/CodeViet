using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : BaseController
    {
        readonly ContentRules rules;

        public AdminController()
        {
            rules = new ContentRules(Db);
        }

        public ActionResult Schema()
        {
            var context = (
                (System.Data.Entity.Infrastructure.IObjectContextAdapter)Db
            ).ObjectContext;
            return File(
                System.Text.Encoding.UTF8.GetBytes(context.CreateDatabaseScript()),
                "application/sql",
                "CodeViet-schema.sql"
            );
        }

        public ActionResult Index()
        {
            return View(
                new AdminPage
                {
                    Courses = Db.Courses.OrderBy(x => x.SortOrder).ThenBy(x => x.CourseId).ToList(),
                    Chapters = Db
                        .Chapters.Include(x => x.Course)
                        .OrderBy(x => x.Course.SortOrder)
                        .ThenBy(x => x.SortOrder)
                        .ToList(),
                    Lessons = Db
                        .Lessons.Include(x => x.Chapter.Course)
                        .OrderBy(x => x.Chapter.Course.SortOrder)
                        .ThenBy(x => x.Chapter.SortOrder)
                        .ThenBy(x => x.SortOrder)
                        .ToList(),
                    Exercises = Db
                        .Exercises.Include(x => x.Lesson.Chapter.Course)
                        .OrderBy(x => x.ExerciseId)
                        .ToList(),
                    Users = Db.Users.Count(),
                    Submissions = Db.Submissions.Count(),
                }
            );
        }

        [HttpGet]
        public ActionResult Course(int? id)
        {
            var model = id.HasValue
                ? Db.Courses.Find(id.Value)
                : new Course
                {
                    SortOrder = Db.Courses.Any() ? Db.Courses.Max(x => x.SortOrder) + 1 : 1,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Course(
            [Bind(
                Include = "CourseId,Slug,Title,Language,Description,Level,Prerequisites,ReferenceTitle,ReferenceUrl,ReferenceNote,SortOrder,IsPublished"
            )]
                Course model
        )
        {
            var entity = model.CourseId == 0 ? new Course() : Db.Courses.Find(model.CourseId);
            if (entity == null)
                return HttpNotFound();
            AddErrors(rules.ForCourse(model, entity));
            if (!ModelState.IsValid)
                return View(model);
            entity.Slug = model.Slug;
            entity.Title = model.Title;
            entity.Language = model.Language;
            entity.Description = model.Description;
            entity.Level = model.Level;
            entity.Prerequisites = model.Prerequisites;
            entity.ReferenceTitle = model.ReferenceTitle;
            entity.ReferenceUrl = model.ReferenceUrl;
            entity.ReferenceNote = model.ReferenceNote;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.CourseId == 0)
                Db.Courses.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu học phần.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Chapter(int? id, int? course)
        {
            int courseId =
                course.HasValue && Db.Courses.Any(x => x.CourseId == course.Value)
                    ? course.Value
                    : Db.Courses.OrderBy(x => x.SortOrder).Select(x => x.CourseId).FirstOrDefault();
            var model = id.HasValue
                ? Db.Chapters.Find(id.Value)
                : new Chapter
                {
                    CourseId = courseId,
                    SortOrder =
                        Db.Chapters.Where(x => x.CourseId == courseId)
                            .Select(x => (int?)x.SortOrder)
                            .Max()
                            .GetValueOrDefault() + 1,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            ViewBag.Courses = new SelectList(
                Db.Courses.OrderBy(x => x.SortOrder).ToList(),
                "CourseId",
                "Title",
                model.CourseId
            );
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Chapter(
            [Bind(Include = "ChapterId,CourseId,Title,SortOrder,IsPublished")] Chapter model
        )
        {
            var entity = model.ChapterId == 0 ? new Chapter() : Db.Chapters.Find(model.ChapterId);
            if (entity == null)
                return HttpNotFound();
            AddErrors(rules.ForChapter(model, entity));
            if (!ModelState.IsValid)
            {
                ViewBag.Courses = new SelectList(
                    Db.Courses.OrderBy(x => x.SortOrder).ToList(),
                    "CourseId",
                    "Title",
                    model.CourseId
                );
                return View(model);
            }
            entity.Title = model.Title;
            entity.CourseId = model.CourseId;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.ChapterId == 0)
                Db.Chapters.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu chương học.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Lesson(int? id)
        {
            ViewBag.Chapters = ChapterOptions(null);
            var model = id.HasValue
                ? Db.Lessons.Find(id)
                : new Lesson { SortOrder = 1, IsPublished = false };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Lesson(
            [Bind(
                Include = "LessonId,ChapterId,Title,ContentHtml,SampleCode,SortOrder,IsPublished"
            )]
                Lesson model
        )
        {
            var entity = model.LessonId == 0 ? new Lesson() : Db.Lessons.Find(model.LessonId);
            if (entity == null)
                return HttpNotFound();
            AddErrors(rules.ForLesson(model, entity));
            if (!ModelState.IsValid)
            {
                ViewBag.Chapters = ChapterOptions(model.ChapterId);
                return View(model);
            }
            entity.Title = model.Title;
            entity.ChapterId = model.ChapterId;
            entity.ContentHtml = model.ContentHtml;
            entity.SampleCode = model.SampleCode;
            entity.SortOrder = model.SortOrder;
            entity.IsPublished = model.IsPublished;
            if (entity.LessonId == 0)
                Db.Lessons.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bài học.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Exercise(int? id)
        {
            ViewBag.Lessons = LessonOptions(null);
            var model = id.HasValue
                ? Db.Exercises.Find(id)
                : new Exercise
                {
                    TimeLimitMs = 2000,
                    MemoryLimitMb = 128,
                    IsPublished = false,
                };
            if (model == null)
                return HttpNotFound();
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Exercise(
            [Bind(
                Include = "ExerciseId,LessonId,Title,Statement,StarterCode,TimeLimitMs,MemoryLimitMb,IsPublished"
            )]
                Exercise model
        )
        {
            var entity =
                model.ExerciseId == 0 ? new Exercise() : Db.Exercises.Find(model.ExerciseId);
            if (entity == null)
                return HttpNotFound();
            AddErrors(rules.ForExercise(model, entity));
            if (!ModelState.IsValid)
            {
                ViewBag.Lessons = LessonOptions(model.LessonId);
                return View(model);
            }
            entity.LessonId = model.LessonId;
            entity.Title = model.Title;
            entity.Statement = model.Statement;
            entity.StarterCode = model.StarterCode;
            entity.TimeLimitMs = model.TimeLimitMs;
            entity.MemoryLimitMb = model.MemoryLimitMb;
            entity.IsPublished = model.IsPublished;
            if (entity.ExerciseId == 0)
                Db.Exercises.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bài tập.";
            return RedirectToAction("Index");
        }

        public ActionResult Tests(int id)
        {
            var exercise = Db.Exercises.Find(id);
            if (exercise == null)
                return HttpNotFound();
            ViewBag.Exercise = exercise;
            ViewBag.HasSubmissions = rules.TestsLocked(id);
            return View(
                Db.TestCases.Where(x => x.ExerciseId == id).OrderBy(x => x.SortOrder).ToList()
            );
        }

        [HttpGet]
        public ActionResult Test(int exerciseId, int? id)
        {
            if (!Db.Exercises.Any(x => x.ExerciseId == exerciseId))
                return HttpNotFound();
            if (!id.HasValue)
                return View(
                    new TestEditModel
                    {
                        ExerciseId = exerciseId,
                        SortOrder = Db.TestCases.Count(x => x.ExerciseId == exerciseId) + 1,
                    }
                );
            var test = Db.TestCases.SingleOrDefault(x =>
                x.TestCaseId == id && x.ExerciseId == exerciseId
            );
            if (test == null)
                return HttpNotFound();
            return View(
                new TestEditModel
                {
                    TestCaseId = test.TestCaseId,
                    ExerciseId = test.ExerciseId,
                    InputData = test.InputData,
                    ExpectedOutput = test.ExpectedOutput,
                    IsSample = test.IsSample,
                    SortOrder = test.SortOrder,
                }
            );
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Test(TestEditModel model)
        {
            if (!Db.Exercises.Any(x => x.ExerciseId == model.ExerciseId))
                return HttpNotFound();
            if (rules.TestsLocked(model.ExerciseId))
            {
                TempData["Error"] =
                    "Bộ kiểm thử đã có bài nộp được giữ ổn định. Tạo bài tập mới để thay đổi bộ test.";
                return RedirectToAction("Tests", new { id = model.ExerciseId });
            }
            AddErrors(rules.ForTest(model));
            if (!ModelState.IsValid)
                return View(model);
            var entity =
                model.TestCaseId == 0
                    ? new TestCase()
                    : Db.TestCases.SingleOrDefault(x =>
                        x.TestCaseId == model.TestCaseId && x.ExerciseId == model.ExerciseId
                    );
            if (entity == null)
                return HttpNotFound();
            entity.ExerciseId = model.ExerciseId;
            entity.InputData = model.InputData ?? "";
            entity.ExpectedOutput = model.ExpectedOutput ?? "";
            entity.IsSample = model.IsSample;
            entity.SortOrder = model.SortOrder;
            if (entity.TestCaseId == 0)
                Db.TestCases.Add(entity);
            Db.SaveChanges();
            TempData["Success"] = "Đã lưu bộ kiểm thử.";
            return RedirectToAction("Tests", new { id = model.ExerciseId });
        }

        // User management. Accounts are locked rather than deleted, so their history stays. An administrator
        // cannot lock or demote their own account; whoever acts is an active administrator, so the site always
        // keeps at least one.
        [ValidateInput(false)]
        public ActionResult Users(string q, string role, string status, int page = 1)
        {
            const int pageSize = 20;
            var text = (q ?? "").Trim();
            var query = Db.Users.AsQueryable();
            if (text.Length > 0)
                query = query.Where(x => x.FullName.Contains(text) || x.Email.Contains(text));
            if (role == "Admin" || role == "Student")
                query = query.Where(x => x.Role == role);
            if (status == "locked")
                query = query.Where(x => x.IsLocked);
            else if (status == "active")
                query = query.Where(x => !x.IsLocked);
            int total = query.Count();
            int pages = Math.Max(1, (total + pageSize - 1) / pageSize);
            page = Math.Min(Math.Max(page, 1), pages);
            var weekAgo = DateTime.UtcNow.AddDays(-7);
            return View(
                new UserListPage
                {
                    Query = text,
                    Role = role,
                    Status = status,
                    Page = page,
                    Pages = pages,
                    PageSize = pageSize,
                    Total = total,
                    AllUsers = Db.Users.Count(),
                    Admins = Db.Users.Count(x => x.Role == "Admin"),
                    Locked = Db.Users.Count(x => x.IsLocked),
                    ActiveThisWeek = Db.Users.Count(x => x.LastLoginAt >= weekAgo),
                    Rows = query
                        .OrderByDescending(x => x.CreatedAt)
                        .ThenByDescending(x => x.UserId)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .Select(x => new UserRow
                        {
                            UserId = x.UserId,
                            FullName = x.FullName,
                            Email = x.Email,
                            Role = x.Role,
                            IsLocked = x.IsLocked,
                            CreatedAt = x.CreatedAt,
                            LastLoginAt = x.LastLoginAt,
                            CompletedLessons = Db.LessonProgress.Count(p => p.UserId == x.UserId && p.IsCompleted),
                            Submissions = Db.Submissions.Count(s => s.UserId == x.UserId),
                        })
                        .ToList(),
                }
            );
        }

        // Named UserDetails because a method called User would hide Controller.User.
        [ActionName("User")]
        public ActionResult UserDetails(int id)
        {
            var account = Db.Users.Find(id);
            if (account == null)
                return HttpNotFound();
            // A temporary password appears on this page once; the browser must not keep a copy.
            if (TempData.ContainsKey("TemporaryPassword"))
                Response.Cache.SetNoStore();
            return View(
                "User",
                new UserDetailsPage
                {
                    Account = account,
                    Courses = CourseCatalog.Summaries(Db, id),
                    AcceptedExercises = Db
                        .Submissions.Where(x =>
                            x.UserId == id
                            && x.Status == JudgeStatus.Accepted
                            && x.Exercise.IsPublished
                            && x.Exercise.Lesson.IsPublished
                            && x.Exercise.Lesson.Chapter.IsPublished
                            && x.Exercise.Lesson.Chapter.Course.IsPublished
                        )
                        .Select(x => x.ExerciseId)
                        .Distinct()
                        .Count(),
                    SubmissionCount = Db.Submissions.Count(x => x.UserId == id),
                    Recent = SubmissionHistory.Recent(Db, id, 15),
                    IsSelf = account.Email == User.Identity.Name,
                }
            );
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult UserRole(int id, string role)
        {
            var account = Db.Users.Find(id);
            if (account == null)
                return HttpNotFound();
            if (role != "Admin" && role != "Student")
                TempData["Error"] = "Chọn vai trò quản trị viên hoặc học viên.";
            else if (account.Email == User.Identity.Name)
                TempData["Error"] = "Bạn không thể tự đổi vai trò của chính mình.";
            else if (account.Role != role)
            {
                account.Role = role;
                Db.SaveChanges();
                AccountAccess.Forget(account.Email);
                TempData["Success"] = account.FullName + (role == "Admin" ? " đã có quyền quản trị." : " đã chuyển thành học viên.");
            }
            return RedirectToAction("User", new { id });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult UserLock(int id, bool locked)
        {
            var account = Db.Users.Find(id);
            if (account == null)
                return HttpNotFound();
            if (locked && account.Email == User.Identity.Name)
                TempData["Error"] = "Bạn không thể tự khóa tài khoản của chính mình.";
            else if (account.IsLocked != locked)
            {
                account.IsLocked = locked;
                Db.SaveChanges();
                AccountAccess.Forget(account.Email);
                TempData["Success"] = locked
                    ? "Đã khóa tài khoản " + account.Email + ". Nếu đang đăng nhập, người này bị đăng xuất ở lần tải trang tiếp theo."
                    : "Đã mở khóa tài khoản " + account.Email + ".";
            }
            return RedirectToAction("User", new { id });
        }

        // For someone who forgot their password. The old one stops working, every session of the account ends,
        // and the temporary password is shown once, on the page this redirects to.
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult UserPassword(int id)
        {
            var account = Db.Users.Find(id);
            if (account == null)
                return HttpNotFound();
            if (account.Email == User.Identity.Name)
                TempData["Error"] = "Hãy đổi mật khẩu của chính bạn ở trang Đổi mật khẩu.";
            else
            {
                string password = PasswordService.GenerateTemporary();
                account.PasswordHash = PasswordService.Hash(password);
                Db.SaveChanges();
                AccountAccess.Forget(account.Email);
                TempData["TemporaryPassword"] = password;
            }
            return RedirectToAction("User", new { id });
        }

        private void AddErrors(IEnumerable<RuleError> errors)
        {
            foreach (var error in errors)
                ModelState.AddModelError(error.Field, error.Message);
        }

        private SelectList ChapterOptions(int? selected)
        {
            var options = Db
                .Chapters.Include(x => x.Course)
                .OrderBy(x => x.Course.SortOrder)
                .ThenBy(x => x.SortOrder)
                .ToList()
                .Select(x => new
                {
                    x.ChapterId,
                    Title = x.Course.Language + " / " + x.Course.Title + " / " + x.Title,
                });
            return new SelectList(options, "ChapterId", "Title", selected);
        }

        private SelectList LessonOptions(int? selected)
        {
            var options = Db
                .Lessons.Include(x => x.Chapter.Course)
                .OrderBy(x => x.Chapter.Course.SortOrder)
                .ThenBy(x => x.Chapter.SortOrder)
                .ThenBy(x => x.SortOrder)
                .ToList()
                .Select(x => new
                {
                    x.LessonId,
                    Title = x.Chapter.Course.Language
                        + " / "
                        + x.Chapter.Course.Title
                        + " / "
                        + x.Title,
                });
            return new SelectList(options, "LessonId", "Title", selected);
        }
    }
}
