using System;
using System.Linq;
using System.Web;
using System.Web.Caching;
using CodeViet.Models;

namespace CodeViet.Services
{
    // The sign-in cookie only names the account; its role and lock state come from the database, so a role
    // change or a lock applies at the account's next request. Every request passes through here, static files
    // included, so the answer is cached for 30 seconds and dropped as soon as an administrator changes it.
    public static class AccountAccess
    {
        private const string Prefix = "CodeViet.Access.";
        private static readonly Access Missing = new Access();

        public sealed class Access
        {
            public int UserId { get; set; }
            public string Role { get; set; }
            public bool IsLocked { get; set; }
        }

        // Null when the account no longer exists.
        public static Access Find(string email)
        {
            var access = HttpRuntime.Cache[Prefix + email] as Access;
            if (access == null)
            {
                using (var db = new CodeVietDb())
                {
                    access = db.Users
                        .Where(x => x.Email == email)
                        .Select(x => new Access { UserId = x.UserId, Role = x.Role, IsLocked = x.IsLocked })
                        .SingleOrDefault() ?? Missing;
                }
                HttpRuntime.Cache.Insert(Prefix + email, access, null, DateTime.UtcNow.AddSeconds(30), Cache.NoSlidingExpiration);
            }
            return access == Missing ? null : access;
        }

        public static void Forget(string email)
        {
            HttpRuntime.Cache.Remove(Prefix + email);
        }
    }
}
