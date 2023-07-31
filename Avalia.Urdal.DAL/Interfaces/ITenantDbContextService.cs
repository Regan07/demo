using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface ITenantDbContextService
    {
        EFDBContext GetTenantDbContext();
    }
}
