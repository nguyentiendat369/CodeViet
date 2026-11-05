using System;
using System.Data.Entity;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using CodeViet.Models;
using CodeViet.Services;

namespace CodeViet
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            Database.SetInitializer(new CodeVietInitializer());
            using (var db = new CodeVietDb())
            {
                db.Database.Initialize(false);
            }
            AreaRegistration.RegisterAllAreas();
            GlobalFilters.Filters.Add(new HandleErrorAttribute());
            RouteTable.Routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            RouteTable.Routes.MapRoute(
                "CourseCatalog",
                "hoc-phan",
                new { controller = "Courses", action = "Index" }
            );
            RouteTable.Routes.MapRoute(
                "CourseDetails",
                "hoc-phan/{id}",
                new { controller = "Courses", action = "Details" },
                new { id = @"\d+" }
            );
            RouteTable.Routes.MapRoute(
                "Lesson",
                "hoc/{id}",
                new
                {
                    controller = "Learn",
                    action = "Lesson",
                    id = UrlParameter.Optional,
                }
            );
            RouteTable.Routes.MapRoute(
                "Exercise",
                "bai-tap/{id}",
                new
                {
                    controller = "Exercises",
                    action = "Details",
                    id = UrlParameter.Optional,
                }
            );
            RouteTable.Routes.MapRoute(
                "Search",
                "tim-kiem",
                new { controller = "Search", action = "Index" }
            );
            RouteTable.Routes.MapRoute(
                "Default",
                "{controller}/{action}/{id}",
                new
                {
                    controller = "Home",
                    action = "Index",
                    id = UrlParameter.Optional,
                }
            );
        }

        protected void Application_AuthenticateRequest()
        {
            var identity = Context.User == null ? null : Context.User.Identity as FormsIdentity;
            if (identity == null || !identity.IsAuthenticated)
                return;
            var access = AccountAccess.Find(identity.Name);
            if (access == null || access.IsLocked || identity.Ticket.UserData != access.PasswordStamp)
            {
                // A deleted or locked account, or a session from before a password change, is signed out,
                // and this request continues as a guest.
                FormsAuthentication.SignOut();
                Context.User = new GenericPrincipal(new GenericIdentity(""), new string[0]);
                return;
            }
            Context.User = new GenericPrincipal(identity, new[] { access.Role });
        }
    }
}
