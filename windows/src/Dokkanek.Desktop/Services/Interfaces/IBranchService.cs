using System.Collections.Generic;
using Dokkanek.Desktop.Data.Repositories;

namespace Dokkanek.Desktop.Services.Interfaces
{
    // قراءة الفروع لشاشة الفروع والمخازن.
    public interface IBranchService
    {
        IList<BranchRow> List();
        BranchRow Create(string name, string city, string phone, ActorContext actor);
    }
}
