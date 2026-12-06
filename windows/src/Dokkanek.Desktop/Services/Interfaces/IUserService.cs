using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;

namespace Dokkanek.Desktop.Services.Interfaces
{
    // قراءة المستخدمين لعرضهم في شاشة المستخدمين (الإدارة الحقيقية في lib/users.ts).
    public interface IUserService
    {
        IList<UserRow> List();
    }
}
