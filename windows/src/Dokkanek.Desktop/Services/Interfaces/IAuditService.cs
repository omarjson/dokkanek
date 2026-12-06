using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;

namespace Dokkanek.Desktop.Services.Interfaces
{
    public interface IAuditService
    {
        // لا يكسر العملية الأساسية لو فشل — يقابل lib/audit.ts.
        void Log(string action, string entity, string entityId, string details, string username, string userId);
        // قراءة آخر السجلات لشاشة السجل الأمني.
        IList<AuditRow> Recent(int take);
    }
}
