using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BinServices : IBinServices
    {
        private readonly IDBRepository<Bin> _dBRepository;
        private readonly IAuthServices _authServices;
        public BinServices(IDBRepository<Bin> dBRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
        }

        public async Task<bool> AddToBin(int moduleId, object data)
        {
            Bin bin = new Bin();
            bin.ModuleId = moduleId;
            bin.Data = JsonConvert.SerializeObject(data);
            bin.DeletedOn = System.DateTime.Now;
            bin.DeletedBy = _authServices.GetUserId();

            await _dBRepository.Add(bin);
            return true;
        }

    }
}
