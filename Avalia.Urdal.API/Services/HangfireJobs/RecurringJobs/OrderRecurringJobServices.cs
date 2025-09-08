using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using NuGet.Packaging.Signing;
using System.Data.SqlClient;
using Avalia.Urdal.DAL.AdminModels;
using Dapper;
using System.Data;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class OrderRecurringJobServices : IOrderRecurringJobServices
    {
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _loggerManager;

        public OrderRecurringJobServices(IConfiguration configuration,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            IConnectionStringProvider connectionStringProvider,
                                            ISmtpConfiguration smtpConfiguration,
                                            ILoggerManager loggerManager)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;
            _loggerManager = loggerManager;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task UpdateWrepOrderTotals(int DaysBackInTime)
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {
                    foreach (var tenant in allTenants)
                    {
                        IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                        DynamicParameters parameters = new DynamicParameters();
                        parameters.Add("@DaysBackInTime", DaysBackInTime);
                        await dBProcedureRepository.ExecuteCustomNonQuery("P_CollectOrderTotals", parameters);
                        // var recordObj = await dBProcedureRepository.ExecuteCustomNonQuery("P_CollectOrderTotals", parameters);
                    }
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"OrderRecurringJobServices: UpdateWrepOrderTotals() -> Error: {ex.Message}, {ex.ToString()}");
            }
        }
    }
}
