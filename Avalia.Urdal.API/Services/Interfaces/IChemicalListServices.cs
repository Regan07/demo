using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChemicalListServices
    {
        Task<PaginationResponse<ChemicalListPaginationModel>> PaginateChemicalLists(ChemicalListPaginationRequest paginationRequest);
        Task<string> ConstructXlsx(IEnumerable<ChemicalListPaginationModel> chemicalLists);
        Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model);
    }
}
