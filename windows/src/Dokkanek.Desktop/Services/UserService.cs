using System;
using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.Services
{
    // يقابل app/api/users: العرض والإنشاء يحتاجان users.manage.
    public class UserService : IUserService
    {
        private static readonly string[] Roles = { "ADMIN", "MANAGER", "CASHIER", "COURIER", "TECHNICIAN" };

        private readonly IUserRepository _users;
        private readonly IAuditRepository _audit;
        private readonly IPermissionService _perms;
        private readonly IAuthService _auth;

        public UserService(IUserRepository users, IAuditRepository audit,
            IPermissionService perms, IAuthService auth)
        {
            _users = users; _audit = audit; _perms = perms; _auth = auth;
        }

        public IList<UserRow> List() { return _users.List(); }

        public UserRow Create(string name, string username, string password, string role, string branchId, ActorContext actor)
        {
            if (actor == null || !_perms.HasPerm(actor.Role, "users.manage"))
                throw new InvalidOperationException("غير مصرح");
            username = (username ?? "").Trim();
            password = password ?? "";
            if (username.Length < 3 || password.Length < 4)
                throw new InvalidOperationException("اسم المستخدم 3+ وكلمة المرور 4+ أحرف");
            if (Array.IndexOf(Roles, role) < 0)
                throw new InvalidOperationException("الدور غير صالح");
            if (_users.GetByUsername(username) != null)
                throw new InvalidOperationException("اسم المستخدم موجود");

            var u = new UserRow
            {
                Id = Guid.NewGuid().ToString(),
                Name = string.IsNullOrWhiteSpace(name) ? username : name,
                Username = username,
                PasswordHash = _auth.HashNewPassword(password),
                Role = role,
                Active = true,
                BranchId = string.IsNullOrEmpty(branchId) ? null : branchId
            };
            _users.Add(u);
            try
            {
                _audit.Add(new AuditRow
                {
                    Action = "CREATE", Entity = "User", EntityId = u.Id,
                    Details = "إنشاء مستخدم " + u.Username + " بدور " + u.Role,
                    Username = actor.Name ?? "", UserId = actor.Id, Date = DateTime.Now
                });
            }
            catch { }
            return u;
        }
    }
}
