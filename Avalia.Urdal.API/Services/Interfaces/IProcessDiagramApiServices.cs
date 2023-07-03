using Avalia.Urdal.API.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IProcessDiagramApiServices
    {
        Task<ProcessDiagram> CreateDiagram(string xmlContent);

        Task<ProcessDiagram> GetDiagram(string id);

        Task<ProcessDiagram> UpdateDiagram(string id, string xmlData);

    }
}