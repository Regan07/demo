using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IBuildingServices
    {
        Task ImportBuildingFromExcel(string filePath);
        string GenerateBuildingsAsXlsx(IEnumerable<Building> records);
    }
}
