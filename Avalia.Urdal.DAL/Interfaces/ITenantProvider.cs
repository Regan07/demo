using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DAL.Interfaces
{
    public interface ITenantProvider
    {
        string GetDBName();
    }
}
