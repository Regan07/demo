using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interface
{
    public interface IProjectServices
    {
        Task ImportProjectFromExcel(string filePath);
        Task<string> ExportProjectsAsXlsx(IEnumerable<Project> records);
    }
}
