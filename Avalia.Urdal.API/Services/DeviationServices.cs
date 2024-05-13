using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DeviationServices : IDeviationServices
    {
        private readonly IDBRepository<Event> _dBRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public DeviationServices(IDBRepository<Event> dBRepository, 
                                IDBBackgroundActionsManager backgroundActionsManager)
        {
            _dBRepository = dBRepository;
            _backgroundActionsManager = backgroundActionsManager;
        }

        public DeviationServices(IConfiguration configuration, 
                                IDBBackgroundActionsManager backgroundActionsManager, 
                                string dbName)
        {
            _backgroundActionsManager = backgroundActionsManager;
            _dBRepository = new DBRepository<Event>(configuration, _backgroundActionsManager, dbName);
        }

        public async Task<long> GetNextEventNumber(int type)
        {
            var allRecordsWithType = await _dBRepository.GetMultiple(x => x.Type != null && x.Type == type && x.AutoNumber != null);
            long nextNumber = 1;

            if (allRecordsWithType != null && allRecordsWithType.Count() > 0)
            {
                var lastNumber = allRecordsWithType.Max(x => x.AutoNumber ?? 0);
                nextNumber = lastNumber + 1;
            }

            return nextNumber;
        }
    }
}
