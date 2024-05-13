using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ReminderDAL
{
    public class ReminderProcedureRepository : IReminderProcedureRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly string _connString;

        public ReminderProcedureRepository(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, Tenant tenant)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;

            string dbName = tenant.DBName;

            string connString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);
            _connString = string.Format(connString, dbName);
        }

        #region Notifications
        public async Task<int> SetNotificationsInQueue()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<int>("P_SetNotificationsInQueueEmail", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }
        public async Task<List<NotificationsQueueEmailModel>> GetNotificationsFromQueue()
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='pending'
                            union all
                            select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='failed' and Number_Of_try!>3  and Notification_Type='" + Enum_NotificationCode.Due_Task_Reminder.ToString() + "'";
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<NotificationsQueueEmailModel>(query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }
        public async Task<int> UpdateNotificationsStatus_InBulk(string ids)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = "update NotificationsQueueEmail set Notification_Status='in-queue' where id in (select * from string_split(@ids,','))";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@ids", ids);
                var result = await _con.QueryAsync<int>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        public async Task<BankGuaranteeEmailData> GetBank_Guarantee_EmailData(int id)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"select ord.Number,ProLead.Email as ToEmailAddress from [Order]  ord
                            inner join
                            [User] as ProLead on ProLead.Id=ord.ProjectLead_Id and ord.id=@id";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@id", id);
                var result = await _con.QueryAsync<BankGuaranteeEmailData>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        public async Task<List<BankGuaranteeEmailData>> GetOrderParticipantEmails_ByOrderId(int id)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"select ord.Number,ProLead.Email as ToEmailAddress from [Order]  ord
                            inner join
                            [User] as ProLead on ProLead.Id=ord.ProjectLead_Id and ord.id=@id
                            union all
                            select ord.Number,ProLead.Email as ToEmailAddress from [Order]  ord
                                                        inner join
                                                        [User] as ProLead on ProLead.Id=ord.Responsible_Id and ProLead.BankGuaranteeNotify=1 and ord.id=@id
                             union all
                            select ord.Number , ProLead.Email as ToEmailAddress from OrderParticipantStatus as ordStatus
                                        inner join
                                         [User] as ProLead on ProLead.Id=ordStatus.UserId and ordStatus.OrderId=@id
			                             inner join 
			                             [Order]  ord on ord.id=ordStatus.OrderId and ProLead.BankGuaranteeNotify=1";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@id", id);
                var result = await _con.QueryAsync<BankGuaranteeEmailData>(query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }
        #endregion
        public async Task<Expertise_EmailDataBase> GetExpertiseEmails_ById(int id)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"select Exper.*,usr.Email  as ToEmailAddress,usr.Name as FullName  from Expertise as  Exper
                    inner join
                    [User] as usr on usr.Id= Exper.UserId and Exper.Id=@id";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@id", id);
                var result = await _con.QueryAsync<Expertise_EmailDataBase>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        #region ToDo Email data
        public async Task<ToDoEmailData> GetToDoEmails_ById(int id)
        {

            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"SELECT ToStatusType.Name as TaskStatus,toDo.Title,toDo.DueDate,usr.Email as ToEmailAddress,usr.Name as FullName
                              FROM [ToDo] as toDo
                                inner join
							    ToDoStatusType as ToStatusType on ToStatusType.Id=toDo.TaskStatusId
                               inner join
                               [User] as usr on usr.Id= toDo.AssignedTo and toDo.Id=@id
                               and  toDo.DueDate is not null 
                              and toDo.DueDate <= CAST ((getdate()) AS DATE)";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@id", id);
                var result = await _con.QueryAsync<ToDoEmailData>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        #endregion
        #region Get Messgae Body
        public async Task<NotificationTemplate> GetMessageBody(string TypeCode)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"SELECT *  FROM [NotificationTemplate] where TypeCode=@TypeCode";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@TypeCode", TypeCode.ToString());
                var result = await _con.QueryAsync<NotificationTemplate>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        #endregion
        public async Task<List<EmailDataBase>> GetEmail_Address_By_Role_Id(int Role_Id)
        {
            using (var _con = new SqlConnection(_connString))
            {
                _con.Open();
                string query = @"select  usr.Email  as ToEmailAddress,usr.Name as FullName  from  
                    [User] as usr where usr.Role_Id=@Role_Id and Is_Active=1";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Role_Id", Role_Id);
                var result = await _con.QueryAsync<EmailDataBase>(query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }

    }
}
