using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.Services
{
    // يقابل قراءة app/api/users.
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;

        public UserService(IUserRepository users) { _users = users; }

        public IList<UserRow> List() { return _users.List(); }
    }
}
