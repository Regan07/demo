using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using RtfPipe.Tokens;
using Spire.Doc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class BookingMailContentServices : IBookingMailContentServices
    {
        private readonly IDBRepository<DefaultMailContent> _mailContentManipulations;
        private readonly IDBRepository<DefaultSmsContent> _smsContentManipulations;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<MailTemplate> _mailTemplateRepository;
        private readonly IDBRepository<SmsTemplate> _smsTemplateRepository;
        private readonly IConfiguration _configuration;
        public BookingMailContentServices(
            IConfiguration configuration,
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
            IModuleFolderServices moduleFolderServices,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModel,
            IDBRepository<EquipmentType> equipmentType,
            IDBRepository<EquipmentFabricate> equipmentFabricate,
            IDBRepository<MailTemplate> mailTemplateRepository,
            IDBRepository<SmsTemplate> smsTemplateRepository
            )
        {
            _configuration = configuration;
            _bookingRepository = bookingRepository;
            _customerBookingRepository = customerBookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModel;
            _equipmentTypeRepository = equipmentType;
            _equipmentFabricateRepository = equipmentFabricate;
            _smsContentManipulations = defaultSmsContentManipulations;
            _mailContentManipulations = defaultMailContentManipulations;
            _moduleFolderServices = moduleFolderServices;
            _mailTemplateRepository = mailTemplateRepository;
            _smsTemplateRepository = smsTemplateRepository;
        }
        public async Task<string> GetBodyContent(BookingMailContentViewModel obj)
        {
            var body = string.Empty;
            var booking = await _bookingRepository.GetById(obj.RecordId);

            if (booking != null && booking.NotificationTemplateEmailId > 0)
            {
                var mailTemplateObj = await _mailTemplateRepository.GetById((int)booking.NotificationTemplateEmailId);
                if (mailTemplateObj != null)
                {
                    body = await ReplacePlaceHoldersValues(mailTemplateObj.Body, obj);
                }
            } 
            else
            {
                var defaultMailContent = await _mailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                var standardFooter = await _mailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
                var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;

                if (defaultMailContent != null)
                {
                    body = await ReplacePlaceHoldersValues(defaultMailContent.Content, obj);
                    string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                    if (body.Contains(footerPlaceholder))
                    {
                        body = body.Replace(footerPlaceholder, standardFooterContent);
                    }

                }
            }

            return body;
        }
        public async Task<string> GetMailSubjectContent(BookingMailContentViewModel obj)
        {
            var booking = await _bookingRepository.GetById(obj.RecordId);
            var subject = string.Empty;

            if (booking != null && booking.NotificationTemplateEmailId > 0)
            {
                var mailTemplateObj = await _mailTemplateRepository.GetById((int)booking.NotificationTemplateEmailId);
                if (mailTemplateObj != null)
                {
                    subject = await ReplacePlaceHoldersValues(mailTemplateObj.Subject, obj);
                }
            }
            else
            {
                var defaultMailContent = await _mailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
                {
                    subject = await ReplacePlaceHoldersValues(defaultMailContent.Subject, obj);
                }
            }
            
            return subject;
        }

        public async Task<string> GetSmsBodyContent(BookingMailContentViewModel obj)
        {
            var booking = await _bookingRepository.GetById(obj.RecordId);
            var body = string.Empty;

            if (booking != null && booking.NotificationTemplateEmailId > 0)
            {
                var smsTemplateObj = await _smsTemplateRepository.GetById((int)booking.NotificationTemplateSMSId);
                if (smsTemplateObj != null)
                {
                    body = await ReplacePlaceHoldersValues(smsTemplateObj.Body, obj);
                }
            } else
            {
                var defaultMailContent = await _smsContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                if (defaultMailContent != null)
                {
                    body = await ReplacePlaceHoldersValues(defaultMailContent.Content, obj);
                }
            }

            return body;
        }

        public async Task<string> ReplacePlaceHoldersValues (string body, BookingMailContentViewModel viewModel)
        {
            int module = viewModel.Module;
            int recordId = viewModel.RecordId;
            int customerBookingId = viewModel.CustomerBookingId;
            int customerId = viewModel.CustomerId;
            int equipmentId = viewModel.EquipmentId;

            if (string.IsNullOrEmpty(body)) body = " ";
            var moduleFields = _moduleFolderServices.GetModuleFieldsByModule(module);
            if (moduleFields != null && moduleFields.Any())
            {
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                Dictionary<string, string> additionalValues = await GetAdditionalCustomerFields(recordId, customerBookingId, customerId, equipmentId);
                moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(module, recordId, additionalValues);

                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (body.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        body = body.Replace(placeholder, valueToSet);
                    }
                }
            }

            return body;
        }

        public async Task<Dictionary<string, string>> GetAdditionalCustomerFields (int bookingId, int customerBookingId, int customerId, int equipmentId)
        {
            Dictionary<string, string> additionalValues = new Dictionary<string, string>();

            Booking booking = await _bookingRepository.GetById(bookingId);
            CustomerBooking customerBooking = await _customerBookingRepository.GetById(customerBookingId);

            if (booking != null && customerBooking != null)
            {
                Equipment equipmentObj = await _equipmentRepository.GetById(equipmentId);
                Customer customerObj = await _customerRepository.GetById(customerId);

                string customerAddress = string.Empty;
                string customerName = string.Empty;

                EquipmentFabricate eqFabricateObj = equipmentObj.Fabricate_Id != null ? await _equipmentFabricateRepository.GetById((int)equipmentObj.Fabricate_Id) : null;
                EquipmentModel eqModelObj = equipmentObj.Model_Id != null ? await _equipmentModelRepository.GetById((int)equipmentObj.Model_Id) : null;
                EquipmentType eqTypeObj = equipmentObj.Type_Id != null ? await _equipmentTypeRepository.GetById((int)equipmentObj.Type_Id) : null;

                if (customerObj != null)
                {
                    if (!string.IsNullOrEmpty(customerObj.Address))
                    {
                        var address = new List<string>() { customerObj.Address, customerObj.PostCode, customerObj.City }.Where(x => !string.IsNullOrEmpty(x));
                        customerAddress = string.Join(", ", address);
                    }
                    customerName = customerObj.Name;
                }

                string webUrl = _configuration["WebUrl"];
                additionalValues["Link"] = !string.IsNullOrEmpty(customerBooking.BookingLink) ? $"{webUrl}{customerBooking.BookingLink}" : string.Empty;
                additionalValues["CustomerName"] = customerName;
                additionalValues["CustomerAddress"] = customerAddress;
                additionalValues["EquipmentModel"] = eqModelObj != null ? eqModelObj.Name : string.Empty;
                additionalValues["EquipmentFabricate"] = eqFabricateObj != null ? eqFabricateObj.Name : string.Empty;
                additionalValues["EquipmentSerialNumber"] = equipmentObj != null ? equipmentObj.Serial_Number : string.Empty;
                additionalValues["CustomerAddress"] = customerAddress;
            }

            return additionalValues;
        }
    }
}
