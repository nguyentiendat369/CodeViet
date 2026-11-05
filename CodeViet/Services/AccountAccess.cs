using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Caching;
using CodeViet.Models;

namespace CodeViet.Services
{
    // The sign-in cookie names the account and carries a stamp of its password. The role, lock state and current
    // stamp come from the database, so a role change, a lock or a new password applies at the account's next
    // request. Every request passes through here, static files included, so the answer is cached for 30 seconds
    // and dropped as soon as it changes.
    public static class AccountAccess
    {
        private const string Prefix = "CodeViet.Access.";
        private static readonly Access Missing = new Access();

        public sealed class Access
        {
            public int UserId { get; set; }
            public string Role { get; set; }
            public bool IsLocked { get; set; }
            public string PasswordStamp { get; set; }
        }

        // Null when the account no longer exists.
        public static Access Find(string email)
        {
            var access = HttpRuntime.Cache[Prefix + email] as Access;
            if (access == null)
            {
                using (var db = new CodeVietDb())
                {
                    var user = db.Users
                        .Where(x => x.Email == email)
                        .Select(x => new { x.UserId, x.Role, x.IsLocked, x.PasswordHash })
                        .SingleOrDefault();
                    access = user == null
                        ? Missing
                        : new Access
                        {
                            UserId = user.UserId,
                            Role = user.Role,
                            IsLocked = user.IsLocked,
                            PasswordStamp = Stamp(user.PasswordHash),
                        };
                }
                HttpRuntime.Cache.Insert(Prefix + email, access, null, DateTime.UtcNow.AddSeconds(30), Cache.NoSlidingExpiration);
            }
            return access == Missing ? null : access;
        }

        // Goes into the sign-in cookie instead of the hash itself. A new password gives a new stamp, which ends
        // every session opened with the old one.
        public static string Stamp(string passwordHash)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(passwordHash))).Substring(0, 16);
        }

        public static void Forget(string email)
        {
            HttpRuntime.Cache.Remove(Prefix + email);
        }
    }
}
