using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;

namespace Dokkanek.Desktop.Services.Interfaces
{
    // قراءة المستخدمين وإنشاؤهم (الإدارة الحقيقية في lib/users.ts).
    public interface IUserService
    {
        IList<UserRow> List();
        UserRow Create(string name, string username, string password, string role, string branchId, ActorContext actor);
    }
}
