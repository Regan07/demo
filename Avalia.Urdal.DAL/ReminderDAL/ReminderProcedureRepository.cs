using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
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
        public int UpdateNotificationsStatus_InBulk(string ids)
        {
            string query = "update NotificationsQueueEmail set Notification_Status='in-queue' where id in (select * from string_split(@ids,','))";
            
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ids", ids);
            return _con.Query<int>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        public BankGuaranteeEmailData GetBank_Guarantee_EmailData(int id)
        {
            string query = @"select ord.Number,CONCAT(customer.Email ,',',ProLead.Email)as ToEmailAddress from [Order]  ord
                            inner join
                            [Customer] as customer on customer.Id=ord.CustomerId and ord.id=@id
                            inner join
                            [User] as ProLead on ProLead.Id=ord.ProjectLead_Id";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return _con.Query<BankGuaranteeEmailData>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        #endregion
        #region Get Messgae Body
        public NotificationTemplate GetMessageBody(string TypeCode)
        {
            string query = @"SELECT *  FROM [Urdal].[dbo].[NotificationTemplate] where TypeCode=@TypeCode";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TypeCode", TypeCode.ToString());
            return _con.Query<NotificationTemplate>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        #endregion

    }
}
