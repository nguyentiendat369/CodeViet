using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    public class AccountController : BaseController
    {
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            return View(new LoginModel { ReturnUrl = returnUrl });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            string email = model.Email.Trim().ToLowerInvariant();
            string key = AttemptsKey(email);
            if (Attempts(key) >= 10)
            {
                ModelState.AddModelError("", "Bạn đã thử nhiều lần. Vui lòng thử lại sau 10 phút.");
                return View(model);
            }
            var user = Db.Users.SingleOrDefault(x => x.Email == email);
            if (user == null || !PasswordService.Verify(model.Password, user.PasswordHash))
            {
                CountWrongPassword(key);
                ModelState.AddModelError("", "Email hoặc mật khẩu chưa đúng.");
                return View(model);
            }
            HttpRuntime.Cache.Remove(key);
            // Checked after the password, so only the account's owner learns that it is locked.
            if (user.IsLocked)
            {
                ModelState.AddModelError("", "Tài khoản này đã bị khóa. Hãy liên hệ quản trị viên.");
                return View(model);
            }
            user.LastLoginAt = DateTime.UtcNow;
            Db.SaveChanges();
            AccountAccess.Forget(email);
            SignIn(user);
            if (Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);
            return RedirectToAction("Index", "Progress");
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegisterModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            string email = model.Email.Trim().ToLowerInvariant();
            if (Db.Users.Any(x => x.Email == email))
            {
                ModelState.AddModelError("Email", "Email này đã có tài khoản.");
                return View(model);
            }
            var user = new Models.User
            {
                FullName = model.FullName.Trim(),
                Email = email,
                PasswordHash = PasswordService.Hash(model.Password),
                Role = "Student",
                CreatedAt = DateTime.UtcNow,
                LastLoginAt = DateTime.UtcNow,
            };
            Db.Users.Add(user);
            try
            {
                Db.SaveChanges();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể tạo tài khoản. Vui lòng thử lại hoặc đăng nhập."
                );
                return View(model);
            }
            AccountAccess.Forget(email);
            SignIn(user);
            TempData["Success"] = "Tài khoản đã sẵn sàng. Bắt đầu bài học đầu tiên nhé!";
            // No id: LearnController opens the first published lesson.
            return RedirectToAction("Lesson", "Learn");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        [Authorize, HttpGet]
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordModel());
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var user = CurrentUser;
            string key = AttemptsKey(user.Email);
            if (Attempts(key) >= 10)
            {
                ModelState.AddModelError("", "Bạn đã thử nhiều lần. Vui lòng thử lại sau 10 phút.");
                return View(model);
            }
            if (!PasswordService.Verify(model.CurrentPassword, user.PasswordHash))
            {
                CountWrongPassword(key);
                ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại chưa đúng.");
                return View(model);
            }
            HttpRuntime.Cache.Remove(key);
            if (model.NewPassword == model.CurrentPassword)
            {
                ModelState.AddModelError("NewPassword", "Mật khẩu mới cần khác mật khẩu hiện tại.");
                return View(model);
            }
            user.PasswordHash = PasswordService.Hash(model.NewPassword);
            Db.SaveChanges();
            AccountAccess.Forget(user.Email);
            // A new cookie keeps this session; sessions on other devices end at their next request.
            SignIn(user);
            TempData["Success"] = "Đã đổi mật khẩu. Các thiết bị khác đang đăng nhập sẽ tự đăng xuất.";
            return RedirectToAction("Index", "Progress");
        }

        // Sign-in and password change share one count, so a stolen session cannot guess the password either.
        private string AttemptsKey(string email)
        {
            return "CodeViet.Login." + Request.UserHostAddress + "." + email;
        }

        private static int Attempts(string key)
        {
            return (HttpRuntime.Cache[key] as int?) ?? 0;
        }

        private static void CountWrongPassword(string key)
        {
            HttpRuntime.Cache.Insert(
                key,
                Attempts(key) + 1,
                null,
                DateTime.UtcNow.AddMinutes(10),
                System.Web.Caching.Cache.NoSlidingExpiration
            );
        }

        private void SignIn(Models.User user)
        {
            var ticket = new FormsAuthenticationTicket(
                1,
                user.Email,
                DateTime.Now,
                DateTime.Now.AddMinutes(30),
                false,
                AccountAccess.Stamp(user.PasswordHash)
            );
            Response.Cookies.Add(
                new HttpCookie(
                    FormsAuthentication.FormsCookieName,
                    FormsAuthentication.Encrypt(ticket)
                )
                {
                    HttpOnly = true,
                    Secure = Request.IsSecureConnection,
                    SameSite = SameSiteMode.Lax,
                }
            );
        }
    }
}
