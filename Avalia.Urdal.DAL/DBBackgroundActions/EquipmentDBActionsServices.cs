using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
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
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromOrder", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        //[AutomaticRetry(Attempts = 1)]
        //public async Task UpdateEquipmentNextServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId)
        //{
        //    string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
        //    connString = string.Format(connString, dbName);

        //    using (var _con = new SqlConnection(connString))
        //    {
        //        _con.Open();
        //        DynamicParameters parameters = new DynamicParameters();
        //        parameters.Add("@EquipmentId", equipmentId);
        //        await _con.QueryAsync($"P_UpdateEquipmentNextVisit_FromOrderEquipment", parameters, commandType: CommandType.StoredProcedure);
        //    }
        //}

        //[AutomaticRetry(Attempts = 1)]
        //public async Task UpdateEquipmentLastServiceDate_OnOrderEquipmentUpdate(string dbName, string connectionStringId, int equipmentId)
        //{
        //    string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
        //    connString = string.Format(connString, dbName);

        //    using (var _con = new SqlConnection(connString))
        //    {
        //        _con.Open();
        //        DynamicParameters parameters = new DynamicParameters();
        //        parameters.Add("@EquipmentId", equipmentId);
        //        await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromOrderEquipment", parameters, commandType: CommandType.StoredProcedure);
        //    }
        //}

        [AutomaticRetry(Attempts = 1)]
        public async Task UpdateEquipmentLastVisitDate_OnInspectionUpdate(string dbName, string connectionStringId, int equipmentId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@EquipmentId", equipmentId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromInspection", parameters, commandType: CommandType.StoredProcedure);
            }
        }


        [AutomaticRetry(Attempts = 1)]
        public async Task EquipmentPaginate_InsertChangeLogAndTriggerUpdateProcedure(int recordId, string tableName, char dbOperationType, string connectionStringId, string dbName)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            if(dbOperationType == DBOperationTypeEnum.INSERT)
            {
                //if it is insert , set it to update, since that is what is handled in the procedure
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            ChangeLog changeLog = new ChangeLog();
            changeLog.PrimaryKeyValue = recordId;
            changeLog.TableName = tableName;

            //Check if dboperationtype is "I", and change it to "U"
            if(dbOperationType == DBOperationTypeEnum.INSERT)
            {
                dbOperationType = DBOperationTypeEnum.UPDATE;
            }

            changeLog.OperationType = dbOperationType;
            changeLog.ChangeTimestamp = DateTime.Now;
            changeLog.Processed = false;
            changeLog.Purpose = DBChangeLogPurpose.EQUIPMENT_PAGINATION;

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                //insert the ChangeLog
                string insertQuery = @"
                INSERT INTO ChangeLog (TableName, OperationType, PrimaryKeyValue, ChangeTimestamp, Processed, Purpose)
                VALUES (@TableName, @OperationType, @PrimaryKeyValue, @ChangeTimestamp, @Processed, @Purpose);";

                await _con.ExecuteAsync(insertQuery, changeLog);

                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateEquipmentPaginationView", commandType: CommandType.StoredProcedure);
            }
        }
    }
}
