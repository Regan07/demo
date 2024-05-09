using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IDigicareServices
    {
        Task<DigicareAuthResponse> GetAccessToken(DigiCareApiConfiguration digiCareApiConfiguration);
        Task<List<DigicareReceiptWithTenantInfo>> ReadAllReceipts(DigiCareApiConfiguration digiCareApiConfiguration, string accessToken);
    }
}
