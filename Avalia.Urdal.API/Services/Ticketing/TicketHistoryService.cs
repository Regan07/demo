using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketHistoryService : ITicketHistoryService
    {
        private readonly IDBRepository<TicketHistory> _dBRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBRepository<User> _userRepository;

        public TicketHistoryService(
            IDBRepository<TicketHistory> dBRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IDBRepository<User> userRepository)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            _configuration = configuration;
            _userRepository = userRepository;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
        }

        public TicketHistoryService(IConfiguration _configuration, IDBBackgroundActionsManager _backgroundActionsManager, IConnectionStringProvider _connectionStringProvider, Tenant tenant)
        {
            _dBRepository = new DBRepository<TicketHistory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        // Track all the ticket related informations if any changes in the ticket object. 
        public async Task<TicketHistory> SaveTimelinesForTickets(Ticket oldTicket, Ticket newTicket)
        {
            bool isNotify = false;
            string notifyContext = string.Empty;
            int _userId = 0;
            string _userName = string.Empty;
            if (_authServices != null)
            {
                _userId = _authServices.GetUserId();
                var userObj = await _userRepository.GetSingle(x => x.Id ==  _userId);
                if (userObj != null)
                {
                    _userName = userObj.Name;
                }
            }
            TicketHistory ticketHistory = await _dBRepository.GetSingle(x => x.TicketId == newTicket.Id);
            List<string> ids = new List<string>();
            if (ticketHistory == null)
            {
                ticketHistory = new TicketHistory();
                ticketHistory.TicketId = newTicket?.Id ?? 0;
            }

            List<TicketHistoryInfo> histories = null;
            if (ticketHistory.Histories != null)
            {
                histories = JsonConvert.DeserializeObject<List<TicketHistoryInfo>>(ticketHistory.Histories);
            }

            if (histories == null)
            {
                histories = new List<TicketHistoryInfo>();
            }
            var ticketHistoryInfo1 = new TicketHistoryInfo();

            if (oldTicket == null)
            {
                ticketHistoryInfo1.Content = "Ticket Created";
                if (newTicket != null && newTicket.Is_Task == true)
                {
                    ticketHistoryInfo1.Content = "Task Created";
                }
                //if old ticket object is null, then it must be a new ticket
                ticketHistoryInfo1.Date = DateTime.Now;
                ticketHistoryInfo1.UserId = _userId;
                ticketHistoryInfo1.UserName = _userName;
                histories.Add(ticketHistoryInfo1);
                ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                if (ticketHistory.Id == 0)
                {
                    ticketHistory = await _dBRepository.Add(ticketHistory);
                }
                else
                {
                    ticketHistory = await _dBRepository.Update(ticketHistory);
                }
            }

            if (oldTicket != null)
            {
                if (oldTicket.Customer_Id != newTicket.Customer_Id)
                {
                    var ticketHistoryInfo = new TicketHistoryInfo();
                    ticketHistoryInfo.UserId = _userId;
                    ticketHistoryInfo.UserName = _userName;
                    ticketHistoryInfo.Date = DateTime.Now;
                    ticketHistoryInfo.OldCustomerId = oldTicket.Customer_Id;
                    ticketHistoryInfo.CustomerId = newTicket?.Customer_Id ?? 0;
                    histories.Add(ticketHistoryInfo);
                    ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                    if (ticketHistory.Id == 0)
                    {
                        ticketHistory = await _dBRepository.Add(ticketHistory);
                    }
                    else
                    {
                        ticketHistory = await _dBRepository.Update(ticketHistory);
                    }
                    isNotify = true;
                    notifyContext = $"The Customer of your ticket has changed by ";
                }
                if (oldTicket.Priority != newTicket.Priority)
                {
                    var ticketHistoryInfo = new TicketHistoryInfo();
                    ticketHistoryInfo.UserId = _userId;
                    ticketHistoryInfo.UserName = _userName;
                    ticketHistoryInfo.Date = DateTime.Now;
                    ticketHistoryInfo.OldPriorityId = oldTicket.Priority ?? 0;
                    ticketHistoryInfo.PriorityId = newTicket?.Priority ?? 0;
                    histories.Add(ticketHistoryInfo);
                    ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                    if (ticketHistory.Id == 0)
                    {
                        ticketHistory = await _dBRepository.Add(ticketHistory);
                    }
                    else
                    {
                        ticketHistory = await _dBRepository.Update(ticketHistory);
                    }
                    isNotify = true;
                    notifyContext = $"The Priority of your ticket has changed by ";
                }
                if (oldTicket.Status != newTicket?.Status)
                {
                    var ticketHistoryInfo = new TicketHistoryInfo();
                    ticketHistoryInfo.Date = DateTime.Now;
                    ticketHistoryInfo.UserId = _userId;
                    ticketHistoryInfo.UserName = _userName;
                    ticketHistoryInfo.OldStatusId = oldTicket?.Status;
                    ticketHistoryInfo.StatusId = newTicket?.Status;
                    histories.Add(ticketHistoryInfo);
                    ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                    if (ticketHistory.Id == 0)
                    {
                        ticketHistory = await _dBRepository.Add(ticketHistory);

                    }
                    else ticketHistory = await _dBRepository.Update(ticketHistory);
                    isNotify = true;
                    notifyContext = $"The Status of your ticket has changed by ";
                }
                if (oldTicket.AssignedTo != newTicket?.AssignedTo || oldTicket.AssignedTo_Group != newTicket?.AssignedTo_Group)
                {
                    var ticketHistoryInfo = new TicketHistoryInfo();
                    ticketHistoryInfo.Date = DateTime.Now;
                    ticketHistoryInfo.UserId = _userId;
                    ticketHistoryInfo.UserName = _userName;
                    ticketHistoryInfo.OldAssignedTo = oldTicket.AssignedTo ?? 0;
                    ticketHistoryInfo.AssignedTo = newTicket?.AssignedTo ?? 0;
                    ticketHistoryInfo.OldAssignedToGroup = oldTicket.AssignedTo_Group ?? 0;
                    ticketHistoryInfo.AssignedToGroup = newTicket?.AssignedTo_Group ?? 0;
                    histories.Add(ticketHistoryInfo);
                    ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                    if (ticketHistory.Id == 0)
                    {
                        ticketHistory = await _dBRepository.Add(ticketHistory);
                    }
                    else
                    {
                        ticketHistory = await _dBRepository.Update(ticketHistory);
                    }
                    isNotify = true;
                    notifyContext = $"The Assinged-To of your ticket has changed by ";
                }

                if (oldTicket.Category_Id != newTicket?.Category_Id)
                {
                    var ticketHistoryInfo = new TicketHistoryInfo();
                    ticketHistoryInfo.Date = DateTime.Now;
                    ticketHistoryInfo.UserId = _userId;
                    ticketHistoryInfo.UserName = _userName;
                    ticketHistoryInfo.OldCategory = oldTicket.Category_Id ?? 0;
                    ticketHistoryInfo.Category = newTicket?.Category_Id ?? 0;
                    histories.Add(ticketHistoryInfo);
                    ticketHistory.Histories = JsonConvert.SerializeObject(histories);
                    if (ticketHistory.Id == 0)
                    {
                        ticketHistory = await _dBRepository.Add(ticketHistory);
                    }
                    else
                    {

                        ticketHistory = await _dBRepository.Update(ticketHistory);
                    }
                    isNotify = true;
                    notifyContext = $"The Category of your ticket has changed by ";
                }
            }


            //if (isNotify)
            //{
            //    var signalRObj = new List<SignalRModel>();
            //    var URL = string.Empty;
            //    if (_authServices != null)
            //    {

            //        var domain = _authServices.GetDomain();
            //        var userId = _authServices.GetUserId();
            //        var userNewObject = await _userRepository.GetSingle(x => x._id == newTicket.AssignedTo);
            //        var userOldObject = await _userRepository.GetSingle(x => x._id == oldTicket.AssignedTo);
            //        var userObject = await _userRepository.GetSingle(x => x._id == userId);
            //        if (newTicket != null && !string.IsNullOrEmpty(newTicket._id) && !string.IsNullOrEmpty(newTicket.MailboxId) && !string.IsNullOrEmpty(newTicket.OutlookConversationId))
            //        {
            //            URL = $"{_configuration["WebUrl"]}tickets/actions/{newTicket._id}?mailboxid={newTicket.MailboxId}&conversationid={newTicket.OutlookConversationId}";
            //        }
            //        // Retrieve SignalR objects where the Domain collection contains the specified domain
            //        var signalRList = _signalrRepository.GetMultiple(x => x.Domain.Contains(domain)).Result;

            //        if (newTicket.AssignedTo != null && oldTicket.AssignedTo == null)
            //        {

            //            signalRList = signalRList.Where(item => item.UserId == newTicket.AssignedTo).ToList();
            //        }
            //        if (oldTicket.AssignedTo != null && newTicket.AssignedTo != null)
            //        {

            //            signalRList = signalRList.Where(item => item.UserId == newTicket.AssignedTo).ToList();
            //        }

            //        // Extract userIds from the retrieved SignalR objects
            //        List<string> userIdList = signalRList.Select(signalR => signalR.ConnectionId).ToList();
            //        notifyContext = notifyContext + $"{userObject.FirstName} {userObject.LastName}";
            //        // await _crmHub.Clients.Clients(userIdList).SendMailNotification(notifyContext, URL); //Group(tenantObj.Domain)
            //    }

            //}
            return ticketHistory;
        }

        public async Task<bool> DeleteAllTicketHistories(int ticketId)
        {
            var ticketObj = await _dBRepository.GetSingle(x => x.TicketId == ticketId);
            if (ticketObj != null)
            {
                return await _dBRepository.Delete(ticketObj);
            }
            return false;
        }
    }
}
