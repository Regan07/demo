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
        private readonly IModuleServices _moduleServices;
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<CustomerBooking> _customerBookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<MailTemplate> _mailTemplateRepository;
        private readonly IDBRepository<SmsTemplate> _smsTemplateRepository;
        private readonly IConfiguration _configuration;
        public BookingMailContentServices(
            IConfiguration configuration,
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
            IModuleFolderServices moduleFolderServices,
            IModuleServices moduleServices,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<CustomerBooking> customerBookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModel,
            IDBRepository<EquipmentType> equipmentType,
            IDBRepository<EquipmentFabricate> equipmentFabricate,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderType> orderTypeRepository,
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
            _orderRepository = orderRepository;
            _orderTypeRepository = orderTypeRepository;
            _smsContentManipulations = defaultSmsContentManipulations;
            _mailContentManipulations = defaultMailContentManipulations;
            _moduleFolderServices = moduleFolderServices;
            _moduleServices = moduleServices;
            _mailTemplateRepository = mailTemplateRepository;
            _smsTemplateRepository = smsTemplateRepository;
        }
        public async Task<string> GetBodyContent(BookingMailContentViewModel obj, int templateId)
        {
            var body = string.Empty;
            var booking = await _bookingRepository.GetById(obj.RecordId);

            if (booking != null && templateId > 0)
            {
                var mailTemplateObj = await _mailTemplateRepository.GetById((int)templateId);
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
        public async Task<string> GetMailSubjectContent(BookingMailContentViewModel obj, int templateId)
        {
            var booking = await _bookingRepository.GetById(obj.RecordId);
            var subject = string.Empty;

            if (booking != null && templateId > 0)
            {
                var mailTemplateObj = await _mailTemplateRepository.GetById((int)templateId);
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

        public async Task<string> GetSmsBodyContent(BookingMailContentViewModel obj, int templateId)
        {
            var booking = await _bookingRepository.GetById(obj.RecordId);
            var body = string.Empty;

            if (booking != null && templateId > 0)
            {
                var smsTemplateObj = await _smsTemplateRepository.GetById(templateId);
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
            int moduleId = viewModel.ModuleId;
            int recordModuleId = viewModel.RecordModuleId;

            if (string.IsNullOrEmpty(body)) body = " ";
            var moduleFields = _moduleServices.GetModulePlaceholders(module);
            if (moduleFields != null && moduleFields.Any())
            {
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                Dictionary<string, string> additionalValues = await GetAdditionalCustomerFields(recordId, customerBookingId, customerId, recordModuleId);
                moduleFieldValues = await _moduleServices.GetModuleRecordPlaceholderValues(module, recordId, 0, additionalValues);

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

        public async Task<Dictionary<string, string>> GetAdditionalCustomerFields (int bookingId, int customerBookingId, int customerId, int recordId)
        {
            Dictionary<string, string> additionalValues = new Dictionary<string, string>();

            Booking booking = await _bookingRepository.GetById(bookingId);
            CustomerBooking customerBooking = await _customerBookingRepository.GetById(customerBookingId);

            if (booking != null && customerBooking != null)
            {
                Customer customerObj = await _customerRepository.GetById(customerId);

                string customerAddress = string.Empty;
                string customerName = string.Empty;
                string eqSerialNumber = string.Empty;
                string eqFabricateName = string.Empty;
                string eqModelName = string.Empty;
                string eqTypeName = string.Empty;
                string orderName = string.Empty;
                string orderNumber = string.Empty;
                string orderType = string.Empty;

                if (booking.ModuleId == (int) ModuleIdConstants.EQUIPMENT)
                {
                    Equipment equipmentObj = await _equipmentRepository.GetById(recordId);
                    if (equipmentObj != null)
                    {
                        eqSerialNumber = equipmentObj.Serial_Number;

                        EquipmentFabricate eqFabricateObj = equipmentObj.Fabricate_Id != null ? await _equipmentFabricateRepository.GetById((int)equipmentObj.Fabricate_Id) : null;
                        eqFabricateName = eqFabricateObj != null ? eqFabricateObj.Name : string.Empty;

                        EquipmentModel eqModelObj = equipmentObj.Model_Id != null ? await _equipmentModelRepository.GetById((int)equipmentObj.Model_Id) : null;
                        eqModelName = eqModelObj != null ? eqModelObj.Name : string.Empty;

                        EquipmentType eqTypeObj = equipmentObj.Type_Id != null ? await _equipmentTypeRepository.GetById((int)equipmentObj.Type_Id) : null;
                        eqTypeName = eqTypeObj != null ? eqTypeObj.Name : string.Empty;
                    }
                }

                if (booking.ModuleId == (int) ModuleIdConstants.ORDER)
                {
                    Order orderObj = await _orderRepository.GetById(recordId);
                    if (orderObj != null)
                    {
                        orderName = orderObj.Name;
                        orderNumber = orderObj.Number.ToString();

                        OrderType orderTypeObj = orderObj.Type_Id != null ? await _orderTypeRepository.GetById((int)orderObj.Type_Id) : null;
                        orderType = orderTypeObj != null ? orderTypeObj.Name : string.Empty;
                    }
                }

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
                additionalValues["EquipmentModel"] = eqModelName;
                additionalValues["EquipmentFabricate"] = eqFabricateName;
                additionalValues["EquipmentSerialNumber"] = eqSerialNumber;
                additionalValues["OrderName"] = orderName;
                additionalValues["OrderNumber"] = orderNumber;
                additionalValues["OrderType"] = orderType;
                additionalValues["CustomerAddress"] = customerAddress;
            }

            return additionalValues;
        }
    }
}
