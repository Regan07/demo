using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface INorgesBankCurrencyServices
    {
       Task<List<NorgesBankResponseModel>> ReadCurrencyRates();
    }
}
