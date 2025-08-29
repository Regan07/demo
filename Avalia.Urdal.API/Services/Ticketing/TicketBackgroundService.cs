using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using MailKit.Net.Imap;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Constants = Avalia.Urdal.BLL.Models.Constants;
using User = Avalia.Urdal.DAL.Models.User;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketBackgroundService : BackgroundService
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private List<TicketBackgroundTaskPerTenant> taskPerTenants;
        private List<TicketImapClients> imapClients;
        private Dictionary<string, List<MailConfiguration>> tenantsMailboxes;
        private List<MailConfiguration> _tenantsTicketMailConfiguration;
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IMicrosoftIMAPConfig _microsoftIMAPConfig;

        private System.Timers.Timer timer;
        public TicketBackgroundService(ILoggerManager logger,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IWebHostEnvironment hostingEnvironment,
            IGraphAPIConfiguration graphAPIConfiguration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IMicrosoftIMAPConfig microsoftIMAPConfig
            )
        {
            _logger = logger;
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _hostingEnvironment = hostingEnvironment;
            _graphAPIConfiguration = graphAPIConfiguration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _microsoftIMAPConfig = microsoftIMAPConfig;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            taskPerTenants = new List<TicketBackgroundTaskPerTenant>();
            tenantsMailboxes = new Dictionary<string, List<MailConfiguration>>();
            imapClients = new List<TicketImapClients>();
            _tenantsTicketMailConfiguration = new List<MailConfiguration>();
            IAdminDBRepository<Tenant> adminRepository = new AdminDBRepository<Tenant>(_configuration);
            IAdminDBRepository<SystemUser> userLicenseRepo = new AdminDBRepository<SystemUser>(_configuration);
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(3000);//3 secs

                var tenants = (await adminRepository.GetMultiple(x => x.IsActive == true)).ToList();

                // await CreateGoogleWebhookMail(tenants);

                var allTenantsUsers = await userLicenseRepo.GetAll();

                foreach (var tenant in tenants)
                {
                    var taskPerTenant = taskPerTenants.FirstOrDefault(x => x.Domain == tenant.Domain);
                    if (taskPerTenant == null)
                    {
                        taskPerTenant = new TicketBackgroundTaskPerTenant();
                        taskPerTenant.Domain = tenant.Domain;
                        taskPerTenant.TaskStarted = false;
                        taskPerTenants.Add(taskPerTenant);
                    }
                    if (!taskPerTenant.TaskStarted)
                    {
                        var configuredMailboxes = new List<MailConfiguration>();
                        var ticketConfigurations = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        if (tenantsMailboxes.ContainsKey(tenant.Domain))
                        {
                            configuredMailboxes = tenantsMailboxes[tenant.Domain];
                        }
                        else
                        {
                            IDBRepository<MailConfiguration> mailConfiguration = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var newConfig = await mailConfiguration.GetMultiple(x => x.DoSync && ((x.TypeOfAuth == Constants.NORMAL_AUTH) || (x.TypeOfAuth == Constants.MICROSOFT_AUTH)));
                            configuredMailboxes = newConfig.ToList();
                            //if(configuredMailboxes != null && configuredMailboxes.Count > 0)
                            //{

                            //}
                            tenantsMailboxes[tenant.Domain] = configuredMailboxes;
                        }

                        if (configuredMailboxes != null && configuredMailboxes.Count > 0)
                        {
                            //check for tickets status not changed for last 2 days and notify
                            await checkforStatusNotChangedAndNotify(tenant);

                            //do main syncing
                            await Task.Delay(10000);//10 secs
                        }
                    }
                }
            }
            await Task.CompletedTask;
        }


        private async Task checkforStatusNotChangedAndNotify(Tenant tenant)
        {
            Thread.Sleep(5000);

            IDBRepository<Ticket> ticketsRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Mail> mailsRepository = new DBRepository<Mail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<TicketStatus> ticketStatusRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            
            var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            var openStatusStatus = new List<int>();
            var allTicketStatus = await ticketStatusRepository.GetMultiple(x => x.CanClose == null || !(bool)x.CanClose);
            if (allTicketStatus.Count() > 0)
            {
                openStatusStatus = allTicketStatus.Select(x => x.Id).ToList();
            }
            var allTickets = await ticketsRepository.GetMultiple(x => (x.AssignedTo != null || x.AssignedTo_Group != null)
                            && x.StatusLastChangedNotifiedAt == null || x.StatusLastChangedNotifiedAt < DateTime.Now.AddDays(-1));

            IDBRepository<MailConfiguration> mailConfiguration = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);


            foreach (var status in allTicketStatus)
            {
                if (status.DaysToNotifyStatusNotChanged != 0)
                {
                    int daysToNotify = status.DaysToNotifyStatusNotChanged ?? 0;

                    allTickets = allTickets.Where(x => x.Status == status.Id && x.StatusLastChangedAt != null && x.StatusLastChangedAt < DateTime.Now.AddDays(-daysToNotify)).ToList();

                    if (allTickets != null && allTickets.Count() > 0)
                    {
                        string ticketTerm = string.Empty;
                        var systemConfigValue = await systemConfigurationRepository.GetAll();
                        var systemConfig = systemConfigValue.FirstOrDefault();
                        if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.TicketTerm))
                        {
                            ticketTerm = systemConfig.TicketTerm;
                        }

                        var allMailboxes = await mailConfiguration.GetAll();

                        var ticketsGroupByAssignedTo = allTickets.Where(x => x.AssignedTo != 0).GroupBy(x => x.AssignedTo);
                        var ticketsGroupByAssignedToGroup = allTickets.Where(x => x.AssignedTo_Group != 0).GroupBy(x => x.AssignedTo_Group);

                        var allMails = await mailsRepository.GetAll();
                        var allUsers = await usersRepository.GetAll();


                        foreach (var grouppedTickets in ticketsGroupByAssignedTo)
                        {
                            var tickets = grouppedTickets.ToList();
                            await sendEmailByGroupedPeople(allMails.ToList(), allUsers.ToList(), allTicketStatus.ToList(), tickets, grouppedTickets.Key.Value, allMailboxes.ToList(), ticketTerm, smtpConfiguration, false, ticketsRepository);
                            if (tickets.Count > 0)
                            {
                                foreach (var x in tickets)
                                {
                                    // udpate ticket with last notified time
                                    x.StatusLastChangedNotifiedAt = DateTime.Now;
                                    await ticketsRepository.Update(x);
                                }
                                ;
                            }
                        }
                        foreach (var grouppedTickets in ticketsGroupByAssignedToGroup)
                        {
                            var tickets = grouppedTickets.ToList();
                            await sendEmailByGroupedPeople(allMails.ToList(), allUsers.ToList(), allTicketStatus.ToList(), tickets, grouppedTickets.Key.Value, allMailboxes.ToList(), ticketTerm, smtpConfiguration, true, ticketsRepository);
                            foreach (var x in tickets)
                            {
                                // udpate ticket with last notified time
                                x.StatusLastChangedNotifiedAt = DateTime.Now;
                                await ticketsRepository.Update(x);
                            }
                            ;
                        }
                    }
                }
            }
        }

        private async Task sendEmailByGroupedPeople(List<Mail> allMails,
                                    List<User> allUsers,
                                    List<TicketStatus> alllTicketStatus,
                                    List<Ticket> tickets,
                                    int assignedTo,
                                    List<MailConfiguration> allMailboxes,
                                    string ticketTerm,
                                    SmtpConfiguration smtpMailBox, bool AssignedByGroup, IDBRepository<Ticket> ticketRepository)
        {
            if (tickets.Count > 0)
            {
                var mailBoxId = tickets.FirstOrDefault(x => x.MailboxId != 0)?.MailboxId;
                var mailboxObj = allMailboxes.FirstOrDefault(x => x.Id == mailBoxId);
                if (mailboxObj != null && !mailboxObj.DontSendNotification)
                {
                    List<string> toAddress = new List<string>();
                    string mailSubject = "CRM Notification";
                    //if (AssignedByGroup)
                    //{
                    //    var userObjs = allUsers.Where(x => x.Groups != null && x.Groups.Contains(assignedTo)).ToList();
                    //    foreach (var userObj in userObjs)
                    //    {
                    //        if (userObj != null && !string.IsNullOrEmpty(userObj.Email)) toAddress.Add(userObj.Email);
                    //    }
                    //}
                    //else
                    //{
                    var userObj = allUsers.FirstOrDefault(x => x.Id == assignedTo);
                    if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                    {
                        toAddress.Add(userObj.Email);
                    }
                    // }

                    if (toAddress != null && toAddress.Count > 0)
                    {
                        var body = string.Empty;
                        body = $"You Have {tickets.Count} tickets with unchanged status <br/>";
                        body = body + "<table style='width:100%; border-collapse: collapse;'>" +
                            "<tr style='border: 1px solid #dddddd; background-color: #f2f2f2;'>" +
                            "<th style='border: 1px solid #dddddd; padding: 8px;'> Number </th>" +
                            "<th style='border: 1px solid #dddddd; padding: 8px;'> Subject </th>" +
                            "<th style='border: 1px solid #dddddd; padding: 8px;'> Status </th>" +
                            "<th style='border: 1px solid #dddddd; padding: 8px;'> Last Updated on </th>" +
                            "</tr>";
                        foreach (var ticket in tickets)
                        {
                            // construct Body
                            string ticketNumber = $"{ticketTerm}#{ticket.Number}";
                            var ticketStatus = alllTicketStatus.FirstOrDefault(y => y.Id == ticket.Status)?.Name;
                            var redirectlink = await getTicketLink(ticketNumber, ticket.Id, ticketRepository);

                            body = body + $"<tr style='border: 1px solid #dddddd;'>" +
                                    $"<td style='border: 1px solid #dddddd; text-align:center; padding: 8px;'> {redirectlink} </td> " +
                                    $"<td style='border: 1px solid #dddddd; text-align:center; padding: 8px;'> {ticket.Subject} </td> " +
                                    $"<td style='border: 1px solid #dddddd; text-align:center; padding: 8px;'> {ticketStatus} </td> " +
                                    $"<td style='border: 1px solid #dddddd; text-align:center; padding: 8px;'> {ticket.StatusLastChangedAt?.ToString("f") ?? "N/A"} </td>" +
                                    $"</tr>";
                        }
                        body = body + "</table>";

                        MailSender.SendMailAsync(smtpMailBox, smtpMailBox.From, toAddress, null, null, mailSubject, body, null);
                    }
                }
            }
        }

        private async Task<string> getTicketLink(string ticketNumber, int ticketId, IDBRepository<Ticket> ticketRepo)
        {
            var ticketObject = await ticketRepo.GetSingle(x => x.Id == ticketId);
            string webUrl = $"{_configuration["WebUrl"]}tickets/actions/{ticketObject.Id}?mailboxid={ticketObject.MailboxId}&conversationid={ticketObject.OutlookConversationId}";
            string link = $"<a href='{webUrl}'>{ticketNumber}</a>";
            return link;
        }

        public Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInfo("Timed Hosted Service is stopping.");

            //_timer?.Change(Timeout.Infinite, 0);

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            //_timer?.Dispose();
        }
    }
}
