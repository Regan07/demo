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
        public async Task UpdateUnInvoicedRowsCountOnAllOrders()
        {
            try
            {
                IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
                var allTenants = await adminDBRepository.GetAll();

                if (allTenants.Any())
                {

                    string queryToSelectOrderMeta = @"Update [Order] Set UnInvoicedRowsCount = (SELECT COUNT(*) FROM  [OrderOverview] 
					                                    WHERE 
						                                    Order_Id = [Order].Id
						                                    AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
			                                                AND ([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0)
			                                                AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0)
			                                                AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0)
			                                                AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)
			                                                AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0)
					                                )";

                    foreach (var tenant in allTenants)
                    {
                        IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                        DynamicParameters parameters = new DynamicParameters();

                        var recordObj = await dBProcedureRepository.ExecuteCustomNonQuery(queryToSelectOrderMeta, parameters);
                    }
                }
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"BookingServices: CloseAllExpiredBookingUsingHangfire() -> Error: {ex.Message}, {ex.ToString()}");
            }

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
