using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class EquipmentDBActionsServices : IEquipmentDBActionsServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        public EquipmentDBActionsServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentNextServiceDate_OnOrderUpdate(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                await _con.QueryAsync($"P_UpdateEquipmentNextVisit_FromOrder", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentLastVisitDate_OnOrderUpdate(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromOrder", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@EquipmentId", equipmentId);
                await _con.QueryAsync($"P_UpdateEquipmentNextVisit_FromOrderEquipment", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@EquipmentId", equipmentId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromOrderEquipment", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentLastVisitDate_OnInspectionUpdate(string dbName, string connectionStringId, int equipmentId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);// _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@EquipmentId", equipmentId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromInspection", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
