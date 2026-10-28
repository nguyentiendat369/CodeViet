using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CodeViet.Models;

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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Db.Dispose();
            base.Dispose(disposing);
        }
    }
}
