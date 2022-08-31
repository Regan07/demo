using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IBuildingServices
    {
        void ImportBuildingFromExcel(string filePath);
        string GenerateBuildingsAsXlsx(IEnumerable<Building> records);
    }
}
