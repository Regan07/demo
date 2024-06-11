using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Services
{
    public class BookingMailContentServices : IBookingMailContentServices
    {
        private readonly IDBRepository<DefaultMailContent> _mailContentManipulations;
        private readonly IDBRepository<DefaultSmsContent> _smsContentManipulations;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IDBRepository<Booking> _bookingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IConfiguration _configuration;
        public BookingMailContentServices(
            IConfiguration configuration,
            IDBRepository<DefaultMailContent> defaultMailContentManipulations,
            IDBRepository<DefaultSmsContent> defaultSmsContentManipulations,
            IModuleFolderServices moduleFolderServices,
            IDBRepository<Booking> bookingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModel,
            IDBRepository<EquipmentType> equipmentType,
            IDBRepository<EquipmentFabricate> equipmentFabricate
            )
        {
            _configuration = configuration;
            _bookingRepository = bookingRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModel;
            _equipmentTypeRepository = equipmentType;
            _equipmentFabricateRepository = equipmentFabricate;
            _smsContentManipulations = defaultSmsContentManipulations;
            _mailContentManipulations = defaultMailContentManipulations;
            _moduleFolderServices = moduleFolderServices;
        }
        public async Task<string> GetBodyContent(BookingMailContentViewModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = await _mailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            var standardFooter = await _mailContentManipulations.GetSingle(x => x.Action.Equals(Constants.STANDARD_FOOTER));
            var standardFooterContent = standardFooter != null ? standardFooter.Content : string.Empty;
            if (defaultMailContent != null)
            {
                body = await ReplacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId, obj.CustomerId);
                string footerPlaceholder = "{" + Constants.STANDARD_FOOTER + "}";
                if (body.Contains(footerPlaceholder))
                {
                    body = body.Replace(footerPlaceholder, standardFooterContent);
                }

            }
            return body;
        }
        public async Task<string> GetMailSubjectContent(BookingMailContentViewModel obj)
        {
            var subject = string.Empty;
            var defaultMailContent = await _mailContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null && !string.IsNullOrEmpty(defaultMailContent.Subject))
            {
                subject = await ReplacePlaceHoldersValues(defaultMailContent.Subject, obj.Module, obj.RecordId, obj.CustomerId);
            }
            return subject;
        }

        public async Task<string> GetSmsBodyContent(BookingMailContentViewModel obj)
        {
            var body = string.Empty;
            var defaultMailContent = await _smsContentManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (defaultMailContent != null)
            {
                body = await ReplacePlaceHoldersValues(defaultMailContent.Content, obj.Module, obj.RecordId, obj.CustomerId);
            }
            return body;
        }

        public async Task<string> ReplacePlaceHoldersValues (string body, int module, int recordId, int customerId)
        {
            if (string.IsNullOrEmpty(body)) body = " ";
            var moduleFields = _moduleFolderServices.GetModuleFieldsByModule(module);
            if (moduleFields != null && moduleFields.Any())
            {
                Dictionary<string, object> moduleFieldValues = new Dictionary<string, object>();
                Dictionary<string, string> additionalValues = await GetAdditionalCustomerFields(recordId, customerId);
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

        public async Task<Dictionary<string, string>> GetAdditionalCustomerFields (int bookingId, int customerId)
        {
            Dictionary<string, string> additionalValues = new Dictionary<string, string>();

            Booking booking = await _bookingRepository.GetById(bookingId);

            if (booking != null)
            {
                List<Equipment> equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Customer_Id == customerId);
                Customer customerObj = await _customerRepository.GetById(customerId);

                string customerAddress = string.Empty;
                string customerName = string.Empty;
                List<string> equipmentModels = new List<string>();
                List<string> equipmentFabricates = new List<string>();
                List<string> equipmentSerialNumbers = new List<string>();

                var allFabricates = await _equipmentFabricateRepository.GetAll();
                var allModels = await _equipmentModelRepository.GetAll();
                var allTypes = await _equipmentTypeRepository.GetAll();

                if (customerObj != null)
                {
                    if (!string.IsNullOrEmpty(customerObj.Address))
                    {
                        var address = new List<string>() { customerObj.Address, customerObj.PostCode, customerObj.City }.Where(x => !string.IsNullOrEmpty(x));
                        customerAddress = string.Join(", ", address);
                    }
                    customerName = customerObj.Name;
                }

                if (equipments.Any())
                {
                    var models = string.Empty;
                    var fabricates = string.Empty;
                    foreach (var equipment in equipments)
                    {
                        if (!string.IsNullOrEmpty(equipment.Serial_Number))
                        {
                            equipmentSerialNumbers.Add(equipment.Serial_Number);
                        }

                        if (equipment.Model_Id != null)
                        {
                            string model = allModels.FirstOrDefault(x => x.Id == equipment.Model_Id)?.Name;
                            equipmentModels.Add(model);
                        }

                        if (equipment.Fabricate_Id != null)
                        {
                            string fabricate = allFabricates.FirstOrDefault(x => x.Id == equipment.Fabricate_Id)?.Name;
                            equipmentFabricates.Add(fabricate);
                        }
                    }
                }

                string webUrl = _configuration["WebUrl"];
                additionalValues["Link"] = $"{webUrl}booking/uuid/${booking.UniqueId}";
                additionalValues["CustomerName"] = customerName;
                additionalValues["CustomerAddress"] = customerAddress;
                additionalValues["EquipmentModel"] = string.Join(", ", equipmentModels.Where(x => !string.IsNullOrEmpty(x)));
                additionalValues["EquipmentFabricate"] = string.Join(", ", equipmentFabricates.Where(x => !string.IsNullOrEmpty(x)));
                additionalValues["EquipmentSerialNumber"] = string.Join(", ", equipmentSerialNumbers.Where(x => !string.IsNullOrEmpty(x)));
                additionalValues["CustomerAddress"] = customerAddress;
            }

            return additionalValues;
        }
    }
}
