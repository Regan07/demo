using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Avalia.Urdal.DAL.ReminderDAL
{
    public class ReminderProcedureRepository: IReminderProcedureRepository
    {
        private IDbConnection _con;
        private readonly IConfiguration _configuration;
        public ReminderProcedureRepository(IConfiguration configuration)
        {
            _configuration = configuration;
            _con = new SqlConnection(_configuration.GetConnectionString("DatabaseConnString"));
        }
        #region Notifications
        public int SetNotificationsInQueue()
        {

            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<int>("P_SetNotificationsInQueueEmail", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }
        public List<NotificationsQueueEmailModel> GetNotificationsFromQueue()
        {
            string query = "select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='pending'";
            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<NotificationsQueueEmailModel>(query, parameters, commandType: CommandType.Text).ToList();
        }
        #endregion

    }
}
