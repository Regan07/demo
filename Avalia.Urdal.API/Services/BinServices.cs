//using Avalia.Urdal.API.Services.Interfaces;
//using Avalia.Urdal.DAL;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Microsoft.Extensions.Configuration;
//using Newtonsoft.Json;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.API.Services
//{
//    public class BinServices : IBinServices
//    {
//        private readonly IDBRepository<Bin> _dBRepository;
//        private readonly IAuthServices _authServices;
//        private readonly int _userId = 0;
//        public BinServices(IDBRepository<Bin> dBRepository,
//            IAuthServices authServices)
//        {
//            _dBRepository = dBRepository;
//            _authServices = authServices;
//            _userId = _authServices.GetUserId();
//        }

//        public BinServices(IConfiguration configuration, string dbName)
//        {
//            _dBRepository = new DBRepository<Bin>(configuration, dbName);
//            _userId = -1;
//        }

//        public async Task<bool> AddToBin(int moduleId, object data)
//        {
//            //Bin bin = new Bin();
//            //bin.ModuleId = moduleId;
//            //bin.Data = JsonConvert.SerializeObject(data);
//            //bin.DeletedOn = System.DateTime.Now;
//            //bin.DeletedBy = _userId;

//            //await _dBRepository.Add(bin);

//            // Recycle bin add logic done in DBRepository
//            return true;
//        }

//    }
//}
