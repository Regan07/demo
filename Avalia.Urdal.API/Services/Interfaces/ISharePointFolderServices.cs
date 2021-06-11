using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ISharePointFolderServices
    {
        Order SyncOrderFolder(Order obj);
        Customer SyncCustomerFolder(Customer obj);
        Equipment SyncEquipmentFolder(Equipment obj);
        Building SyncBuildingFolder(Building obj);
    }
}
