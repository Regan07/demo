
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IContactServices
    {
        Task<bool> CreateOrUpdateCustomerPortalUser(Contact contactObj);
        Task<bool> RemoveCustomerPortalAccess(Contact contactObj);
        Task<string> ExportAsXlsx(IEnumerable<ContactPaginationModel> contacts);
        Task ImportContactsFromExcel(string filePath);
        Task UpdateDefaultListItem(Contact obj);
        Task<bool> ReassignContactToNewCompany(int contactId);
        Task<List<ContactDuplicateEmail>> GetCustomerContactEmailDuplicates(int customerId);
    }
}