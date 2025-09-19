using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IBoligmappaServices
    {
        Task<BoligmappaConfiguration> SaveTokensUsingCredentials(BoligmappaConfiguration model);
        // Task<BoligmappaConfiguration> GetAccessTokenFromCode(BoligmappaConfiguration model, string code);
        //Task<BoligmappaConfiguration> GetAccessTokenFromRefreshToken(BoligmappaConfiguration model);
        Task<List<BoligmappaPlant>> GetPlants();
        Task<List<BoligmappaChapterTag>> GetChapterTags();
        Task<List<BoligmappaRecordBasicInfo>> GetDocumentTypes();
        Task<List<BoligmappaRoom>> GetRooms(string boligmappaNumber);
        Task<int> UploadFile(BoligmappaFile model, string boligmappa_number, string filePath);
        Task<List<BoligmappaFile>> GetFiles(string boligmappaNumber);
        Task<bool> DeleteFile(string boligmappaNumber, int fileId);
        Task<string> DownloadFile(int fileId, string fileName);

        Task<List<BoligmappaStreet>> SearchStreetsByName(string streetName);
        Task<List<BoligmappaAddress>> GetAddressesByStreetId(string streetId);
        Task<List<BoligmappaProperty>> GetPropertiesByAddressId(string addressId);
        Task<BoligmappaProperty> CreatePlant(string boligmappaNumber);
    }
}
