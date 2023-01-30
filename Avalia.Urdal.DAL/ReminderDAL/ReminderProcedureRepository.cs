using Avalia.Urdal.DAL.Interfaces;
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
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
       // private readonly ITenantProvider _tenantProvider;
        public ReminderProcedureRepository(IConfiguration configuration, string dbName)
        {
            _configuration = configuration;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        #region Notifications
        public int SetNotificationsInQueue()
        {

            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<int>("P_SetNotificationsInQueueEmail", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }
        public List<NotificationsQueueEmailModel> GetNotificationsFromQueue()
        {
            string query = @"select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='pending'
                            union all
                            select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='failed' and Number_Of_try!>3  and Notification_Type='" + Enum_NotificationCode .Due_Task_Reminder.ToString()+ "'";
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
            string query = @"select ord.Number,ProLead.Email as ToEmailAddress from [Order]  ord
                            inner join
                            [User] as ProLead on ProLead.Id=ord.ProjectLead_Id and ord.id=@id";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return _con.Query<BankGuaranteeEmailData>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        public List<BankGuaranteeEmailData> GetOrderParticipantEmails_ByOrderId(int id)
        {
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
            return _con.Query<BankGuaranteeEmailData>(query, parameters, commandType: CommandType.Text).ToList();
        }
        #endregion
           public Expertise_EmailDataBase GetExpertiseEmails_ById(int id)
        {
            string query = @"select Exper.*,usr.Email  as ToEmailAddress,usr.Name as FullName  from Expertise as  Exper
                    inner join
                    [User] as usr on usr.Id= Exper.UserId and Exper.Id=@id";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            return _con.Query<Expertise_EmailDataBase>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        #region ToDo Email data
        public ToDoEmailData GetToDoEmails_ById(int id)
        {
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
            return _con.Query<ToDoEmailData>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        #endregion
        #region Get Messgae Body
        public NotificationTemplate GetMessageBody(string TypeCode)
        {
            string query = @"SELECT *  FROM [NotificationTemplate] where TypeCode=@TypeCode";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@TypeCode", TypeCode.ToString());
            return _con.Query<NotificationTemplate>(query, parameters, commandType: CommandType.Text).FirstOrDefault();
        }
        #endregion
        public List<EmailDataBase> GetEmail_Address_By_Role_Id(int Role_Id)
        {
            string query = @"select  usr.Email  as ToEmailAddress,usr.Name as FullName  from  
                    [User] as usr where usr.Role_Id=@Role_Id and Is_Active=1";
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Role_Id", Role_Id);
            return _con.Query<EmailDataBase>(query, parameters, commandType: CommandType.Text).ToList();
        }

    }
}
