using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly CodeVietDb Db = new CodeVietDb();
        protected Models.User CurrentUser
        {
            get
            {
                if (!Request.IsAuthenticated)
                    return null;
                var user = Db.Users.SingleOrDefault(x => x.Email == User.Identity.Name);
                if (user == null)
                    throw new HttpException(401, "Tài khoản không còn khả dụng.");
                return user;
            }
        }

        // For actions that only need the id, such as the status pages the browser polls: every request has
        // already been through AccountAccess, so this adds no query.
        protected int CurrentUserId
        {
            get
            {
                var access = AccountAccess.Find(User.Identity.Name);
                if (access == null)
                    throw new HttpException(401, "Tài khoản không còn khả dụng.");
                return access.UserId;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Db.Dispose();
            base.Dispose(disposing);
        }
    }
}
