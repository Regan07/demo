using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{
    public class MailServices : IMailServices
    {
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IMailGraphServices _mailGraphServices;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<DAL.Models.Contact> _contactRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ToDo> _taskRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;

        public MailServices(IAdminDBRepository<SystemUser> systemUsersRepository,
            IMailGraphServices mailGraphServices,
            IDBRepository<MailSentHistory> mailSentHistoryRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<DAL.Models.Contact> contactRepository,
            IDBRepository<Offer> offerRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ToDo> taskRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository)
        {
            _systemUsersRepository = systemUsersRepository;
            _mailGraphServices = mailGraphServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;
            _orderRepository = orderRepository;
            _invoiceRepository = invoiceRepository;
            _equipmentRepository = equipmentRepository;
            _projectRepository = projectRepository;
            _contactRepository = contactRepository;
            _offerRepository = offerRepository;
            _serviceContractRepository = serviceContractRepository;
            _taskRepository = taskRepository;
            _customerBookingRepository = customerBookingRepository;
            _appointmentRepository = appointmentRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
        }

        public MailServices(Tenant tenantObj, IConfiguration configuration, ILoggerManager loggerManager,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository)
        {
            _systemUsersRepository = systemUsersRepository;
            _mailGraphServices = new MailGraphServices(tenantObj, configuration, loggerManager, connectionStringProvider, backgroundActionsManager, graphAPIConfiguration, sharePointCredentialsRepository);
            _mailSentHistoryRepository = new DBRepository<MailSentHistory>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _orderRepository = new DBRepository<Order>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _invoiceRepository = new DBRepository<Invoice>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _equipmentRepository = new DBRepository<Equipment>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _projectRepository = new DBRepository<Project>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _contactRepository = new DBRepository<DAL.Models.Contact>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _offerRepository = new DBRepository<Offer>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
            _serviceContractRepository = new DBRepository<ServiceContract>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
        }

        public async Task<string> SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body,
                List<AttachmentModel> attachments, bool sendWithSmtpApi = false, int moduleId = 0, int recordId = 0, bool sendWithSmtp = false, int sentBy = 0)
        {
            if (string.IsNullOrEmpty(From))
            {
                throw new System.Exception("From address is empty");
            }

            // Convert images to email-safe HTML
            body = EmailHtmlImageConverter.ConvertImagesToEmailSafeHtml(body);

            string userName = From.Trim();

            // Regex for name and email format: "Name <email@example.com>"
            string nameAndEmailPattern = @"^(?<Name>.+?)\s*<(?<Email>.+?)>$";

            // Check if input matches "Name <email@example.com>" format
            var nameAndEmailMatch = Regex.Match(From, nameAndEmailPattern);
            if (nameAndEmailMatch.Success)
            {
                userName = nameAndEmailMatch.Groups["Email"].Value.Trim();
            }

            if (sendWithSmtp)
            {
                //If this flag was exclusively passed, then just do normal mail sending with smtp
                if (sendWithSmtpApi)
                {
                    return await MailSender.SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                }
                MailSender.SendMailAsync(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                return null;
            }

            bool sendMailWitho365 = false;
            var systemUserObj = await _systemUsersRepository.GetSingle(x => x.UserName == userName);
            if (systemUserObj != null && systemUserObj.SendMailWithO365 != null && (bool)systemUserObj.SendMailWithO365)
            {
                sendMailWitho365 = true;
            }

            if (sendMailWitho365)
            {
                //SEND mail with O365
                var sentMessage = await _mailGraphServices.SendOutlookMail(systemUserObj.UserName, From, systemUserObj.Name, To, Cc, Bcc, subject, body, attachments);

                // Store mail history record for Graph API sent emails (without body as requested)
                var mailHistoryRecord = new MailSentHistory
                {
                    ModuleId = moduleId,
                    RecordId = recordId,
                    FromAddress = From,
                    To = string.Join(";", To),
                    Cc = Cc != null && Cc.Any() ? string.Join(";", Cc) : null,
                    Bcc = Bcc != null && Bcc.Any() ? string.Join(";", Bcc) : null,
                    Subject = subject,
                    Body = null, // Not storing body as requested - will be read from Graph API later
                    SentOn = sentMessage.SentDateTime?.DateTime.ToLocalTime() ?? DateTime.Now,
                    SentBy = sentBy,
                    TemplateId = null,
                    MailId = sentMessage.Id, // Graph API message ID for future reference
                    MailStatus = "sent",
                    ScheduledAt = null,
                    MailSent = true,
                    Smtp2GoMessage = null,
                    MailStatusUpdatedAt = DateTime.Now,
                    IsSentWith365 = true, // Mark as sent via Office 365
                    OutlookConversationId = sentMessage.ConversationId, // Store Outlook conversation ID for tracking
                    CustomerId = await GetCustomerIdFromModuleRecord(moduleId, recordId) // Store Customer ID for tracking
                };

                await _mailSentHistoryRepository.Add(mailHistoryRecord);

                return null;
            }
            else
            {
                //SEND mail with SMTP provider
                //If this flag was exclusively passed, then just do normal mail sending with smtp
                if (sendWithSmtpApi)
                {
                    return await MailSender.SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                }
                MailSender.SendMailAsync(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                return null;
            }
        }
        
        private async Task<int?> GetCustomerIdFromModuleRecord(int moduleId, int recordId)
        {
            try
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        return recordId; // Record ID is the customer ID
                        
                    case (int)ModuleIdConstants.CONTACT:
                        var contact = await _contactRepository.GetById(recordId);
                        return contact?.Customer_Id;
                        
                    case (int)ModuleIdConstants.ORDER:
                        var order = await _orderRepository.GetById(recordId);
                        return order?.CustomerId;
                        
                    case (int)ModuleIdConstants.OFFER:
                        var offer = await _offerRepository.GetById(recordId);
                        return offer?.Customer_Id;
                        
                    case (int)ModuleIdConstants.INVOICE:
                        var invoice = await _invoiceRepository.GetById(recordId);
                        return invoice?.Customer_Id;
                        
                    case (int)ModuleIdConstants.EQUIPMENT:
                        var equipment = await _equipmentRepository.GetById(recordId);
                        return equipment?.Customer_Id;
                        
                    case (int)ModuleIdConstants.PROJECT:
                        var project = await _projectRepository.GetById(recordId);
                        return project?.Customer_Id;
                        
                    case (int)ModuleIdConstants.SERVICECONTRACT:
                        var serviceContract = await _serviceContractRepository.GetById(recordId);
                        return serviceContract?.CustomerId;

                    case (int)ModuleIdConstants.TASK:
                       var task = await _taskRepository.GetById(recordId);
                        return task?.CustomerId;

                    case (int)ModuleIdConstants.BOOKING:
                        var customerBooking = await _customerBookingRepository.GetById(recordId);
                        return customerBooking?.CustomerId;

                    case (int)ModuleIdConstants.APPOINTMENT:
                        var appointment = await _appointmentRepository.GetById(recordId);
                        return appointment?.CustomerId;

                    case (int)ModuleIdConstants.WAREHOUSE_ORDER:
                        var warehouseOrder = await _warehouseOrderRepository.GetById(recordId);
                        return warehouseOrder?.SupplierId;

                    default:
                        return null; // No customer association for this module type
                }
            }
            catch (Exception)
            {
                // Log the exception if needed, but don't fail the mail sending process
                return null;
            }
        }

    }
}
