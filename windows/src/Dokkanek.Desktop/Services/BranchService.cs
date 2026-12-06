using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;
using Dokkanek.Desktop.Services.Interfaces;

namespace Dokkanek.Desktop.Services
{
    // يقابل قراءة app/api/branches.
    public class BranchService : IBranchService
    {
        private readonly IBranchRepository _branches;

        public BranchService(IBranchRepository branches) { _branches = branches; }

        public IList<BranchRow> List() { return _branches.List(); }
    }
}
