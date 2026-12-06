using System;
using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.Services
{
    // يقابل قراءة app/api/branches وإنشاء الفروع (ADMIN أو MANAGER).
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branches;
        private readonly IAuditRepository _audit;

        public BranchService(IBranchRepository branches, IAuditRepository audit)
        {
            _branches = branches; _audit = audit;
        }

        public IList<BranchRow> List() { return _branches.List(); }

        public BranchRow Create(string name, string city, string phone, ActorContext actor)
        {
            if (actor == null || (actor.Role != "ADMIN" && actor.Role != "MANAGER"))
                throw new InvalidOperationException("غير مصرح");
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("الاسم مطلوب");
            var b = new BranchRow
            {
                Id = Guid.NewGuid().ToString(), Name = name, City = city ?? "", Phone = phone ?? ""
            };
            _branches.Add(b);
            try
            {
                _audit.Add(new AuditRow
                {
                    Action = "CREATE", Entity = "Branch", EntityId = b.Id, Details = "فرع جديد " + b.Name,
                    Username = actor.Name ?? "", UserId = actor.Id, Date = DateTime.Now
                });
            }
            catch { }
            return b;
        }
    }
}
