using DigitoolService.Lib.DAL.AdminModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.DAL.Interfaces
{
    public interface ITenantDBRepository<T>
    {
        IEnumerable<Tenant> GetAllTenants();
    }
}
