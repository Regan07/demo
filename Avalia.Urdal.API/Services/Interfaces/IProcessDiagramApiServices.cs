using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProcessDiagramApiServices
    {
        Task<ProcessDiagram> CreateDiagram(string xmlContent);

        Task<ProcessDiagram> GetDiagram(string id);

        Task<ProcessDiagram> UpdateDiagram(string id, string xmlData);

        Task<bool> CloneDiagram(List<int> ids);

    }
}