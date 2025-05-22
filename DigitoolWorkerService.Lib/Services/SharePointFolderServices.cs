using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DTO;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Services
{
    public class SharePointFolderServices
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Equipment> _equipmentRepo;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<ChemicalList> _chemicalListRepo;
        private readonly IDBRepository<Expertise> _expertiseRepo;
        private readonly IDBRepository<ToDo> _todoRepo;
        private readonly IDBRepository<User> _usersRepo;
        private readonly IDBRepository<Offer> _offersRepo;
        private readonly IDBRepository<Project> _projectsRepo;
        private readonly IDBRepository<Event> _eventsRepo;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepo;

        private readonly IConfiguration _configuration;

        public SharePointFolderServices(
            IConfiguration configuration,
            Tenant tenant)
        {
            _configuration = configuration;

            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, tenant);
            _equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, tenant);
            _orderEquipmentRepository = new DBRepository<OrderEquipment>(_configuration, tenant);
            _contactRepository = new DBRepository<Contact>(_configuration, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, tenant);
            _orderStatusListRepository = new DBRepository<OrderStatusList>(_configuration, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, tenant);
            _buildingsRepository = new DBRepository<Building>(_configuration, tenant);
            _ordersRepository = new DBRepository<Order>(_configuration, tenant);
            _equipmentRepo = new DBRepository<Equipment>(_configuration, tenant);
            _chemicalListRepo = new DBRepository<ChemicalList>(_configuration, tenant);
            _expertiseRepo = new DBRepository<Expertise>(_configuration, tenant);
            _usersRepo = new DBRepository<User>(_configuration, tenant);
            _offersRepo = new DBRepository<Offer>(_configuration, tenant);
            _projectsRepo = new DBRepository<Project>(_configuration, tenant);
            _eventsRepo = new DBRepository<Event>(_configuration, tenant);
            _todoRepo = new DBRepository<ToDo>(_configuration, tenant);
            _translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, tenant);
        }
        public Dictionary<string, object> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties)
        {
            var moduleFieldValues = new Dictionary<string, object>();
            var allUsers = _usersRepo.GetAllWithProjection<DTO_UserSimplifiedModel>();
            switch (module)
            {
                case (int)ModuleIdConstants.ORDER: //Order
                    {
                        var obj = _ordersRepository.GetById(recordId);

                        if (obj != null)
                        {

                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // status
                            moduleFieldValues["status"] = getOrderStatusTextById(obj.Status ?? 0);

                            // cusotmer
                            string customerName = string.Empty;
                            if (obj.CustomerId > 0)
                            {
                                var customerObj = _customerRepository.GetById(obj.CustomerId);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
                                    if (string.IsNullOrEmpty(customerObj.City))
                                    {
                                        var customerAddresses = _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                        if (customerAddresses != null && customerAddresses.Count() > 0)
                                        {
                                            var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                            if (defaultAddress == null)
                                            {
                                                defaultAddress = customerAddresses.FirstOrDefault();
                                            }
                                            if (defaultAddress != null)
                                            {
                                                moduleFieldValues["customerzipcode"] = defaultAddress.PostCode;
                                                moduleFieldValues["customerpostalplace"] = defaultAddress.City;
                                                moduleFieldValues["customerzipandpostal"] = $"{defaultAddress.PostCode}, {defaultAddress.City}";
                                            }
                                        }
                                    }
                                    else
                                    {
                                        moduleFieldValues["customerzipcode"] = customerObj.PostCode;
                                        moduleFieldValues["customerpostalplace"] = customerObj.City;
                                        moduleFieldValues["customerzipandpostal"] = $"{customerObj.PostCode}, {customerObj.City}";
                                    }
                                    moduleFieldValues["customerphone"] = $"{customerObj.Phone_Dialcode} {customerObj.Phone}";
                                    moduleFieldValues["customeremail"] = customerObj.Email;
                                }
                            }
                            moduleFieldValues["customer"] = customerName;
                            moduleFieldValues["CustomerName"] = customerName;

                            // contact
                            string contactName = string.Empty;
                            if (obj.Contact_Id != null && obj.Contact_Id > 0)
                            {
                                var contactObj = _contactRepository.GetById(obj.Contact_Id ?? 0);
                                if (contactObj != null)
                                {
                                    contactName = $"{contactObj.FirstName} {contactObj.LastName}";
                                }
                            }
                            moduleFieldValues["contact"] = contactName;
                            moduleFieldValues["contactname"] = contactName;

                            // responsible
                            string responsibleName = string.Empty;
                            if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
                            {
                                var responsibleObj = allUsers.FirstOrDefault(x => x.Id == obj.Responsible_Id);
                                if (responsibleObj != null)
                                {
                                    responsibleName = responsibleObj.Name;
                                }
                            }
                            moduleFieldValues["responsible"] = responsibleName;

                            // participants
                            var orderParticipants = new List<int>();
                            string participantNamesString = string.Empty;
                            if (!string.IsNullOrEmpty(obj.Participant))
                            {
                                try
                                {
                                    orderParticipants = JsonConvert.DeserializeObject<List<int>>(obj.Participant);
                                }
                                catch
                                {
                                    orderParticipants = new List<int>();
                                }
                                if (orderParticipants != null && orderParticipants.Count > 0)
                                {
                                    var participantList = allUsers.Where(x => orderParticipants.Contains(x.Id));
                                    if (participantList.Count() > 0)
                                    {
                                        var participantNamesList = new List<string>();
                                        foreach (var participant in participantList)
                                        {
                                            participantNamesList.Add(participant.Name);
                                        }
                                        participantNamesString = String.Join(", ", participantNamesList.ToArray());
                                    }
                                }
                            }
                            moduleFieldValues["participants"] = participantNamesString;

                            if (obj.Project_Id != null && obj.Project_Id > 0)
                            {
                                var projectObj = _projectsRepo.GetById(obj.Project_Id ?? 0);
                                if (projectObj != null)
                                {
                                    // Project Number 
                                    moduleFieldValues["projectnumber"] = projectObj.Number;

                                    // Project Responsible
                                    string projectResponsibleName = string.Empty;
                                    if (projectObj.Responsible_Id != null && projectObj.Responsible_Id > 0)
                                    {
                                        var responsibleObj = allUsers.FirstOrDefault(x => x.Id == projectObj.Responsible_Id);
                                        if (responsibleObj != null)
                                        {
                                            projectResponsibleName = responsibleObj.Name;
                                        }
                                    }
                                    moduleFieldValues["projectresponsible"] = projectResponsibleName;

                                    // Project Leader
                                    string projectLeaderName = string.Empty;
                                    if (projectObj.ProjectLead_Id != null && projectObj.ProjectLead_Id > 0)
                                    {
                                        var leadObj = allUsers.FirstOrDefault(x => x.Id == projectObj.ProjectLead_Id);
                                        if (leadObj != null)
                                        {
                                            projectLeaderName = leadObj.Name;
                                        }
                                    }
                                    moduleFieldValues["projectleader"] = projectLeaderName;
                                }
                            }
                            // equipment
                            var orderEquipmentObj = _orderEquipmentRepository.GetSingle(x => x.Order_Id == obj.Id);
                            if (orderEquipmentObj != null)
                            {
                                var equipmentObj = _equipmentRepo.GetById(orderEquipmentObj.Equipment_Id);
                                if (equipmentObj != null)
                                {
                                    // Equipment Number 
                                    moduleFieldValues["equipmentnumber"] = equipmentObj.Number;

                                    // Equipment Name 
                                    moduleFieldValues["equipmentname"] = equipmentObj.Machine;

                                    // Equipment Model
                                    string fabricateName = string.Empty;
                                    if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                                    {
                                        var fabriicateObj = _equipmentFabricateRepository.GetById(equipmentObj.Fabricate_Id ?? 0);
                                        if (fabriicateObj != null)
                                        {
                                            fabricateName = fabriicateObj.Name;
                                        }
                                    }
                                    moduleFieldValues["equipmentfabricate"] = fabricateName;

                                    // Equipment Model
                                    string modelName = string.Empty;
                                    if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                                    {
                                        var modelObj = _equipmentModelRepository.GetById(equipmentObj.Model_Id ?? 0);
                                        if (modelObj != null)
                                        {
                                            modelName = modelObj.Name;
                                        }
                                    }
                                    moduleFieldValues["equipmentmodel"] = modelName;

                                    // Equipment Serial Number 
                                    moduleFieldValues["equipmentserialnumber"] = equipmentObj.Serial_Number;

                                    // Equipment Year 
                                    moduleFieldValues["equipmentyear"] = equipmentObj.Year;
                                }
                            }
                            // status
                            moduleFieldValues["Status"] = getOrderStatusTextById(obj.Status ?? 0);
                        }
                    }
                    break;
                case (int)ModuleIdConstants.CUSTOMER: //Customer
                    {
                        var obj = _customerRepository.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.EQUIPMENT: //Equipment
                    {
                        var obj = _equipmentRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.OFFER://Offer
                    {
                        var obj = _offersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // customer
                            string customerName = string.Empty;
                            if (obj.Customer_Id > 0)
                            {
                                var customerObj = _customerRepository.GetById(obj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
                                }
                            }
                            moduleFieldValues["customer"] = customerName;
                            moduleFieldValues["CustomerName"] = customerName;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PROJECT://Project
                    {
                        var obj = _projectsRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.EMPLOYEE: //Employee
                    {
                        var obj = _usersRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.BUILDING: //Building
                    {
                        var obj = _buildingsRepository.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.EVENT: //Event
                    {
                        var obj = _eventsRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.CHEMICALLIST: //ChemicalList
                    {
                        var obj = _chemicalListRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.EXPERTISE: //Expertise
                    {
                        var obj = _expertiseRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case (int)ModuleIdConstants.HSE: // HSE
                    {
                    }
                    break;
                case (int)ModuleIdConstants.TASK: //Task
                    {
                        var obj = _todoRepo.GetSingle(x => x.Id == recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
            }

            // do the template filling action here
            foreach (var item in properties)
            {
                if (!moduleFieldValues.ContainsKey(item.Key))
                {
                    moduleFieldValues[item.Key] = item.Value;
                }
            }

            var clonedModuleFieldValues = CommonHelper.Clone<Dictionary<string, object>>(moduleFieldValues);

            try
            {
                foreach (var item in clonedModuleFieldValues)
                {
                    if (item.Value != null && item.Value.GetType() == typeof(DateTime))
                    {
                        moduleFieldValues[item.Key] = ((DateTime)item.Value).ToString("dd.MM.yyyy");
                    }
                }
            } catch
            {

            }

            return moduleFieldValues;
        }

        private string getOrderStatusTextById(int status)
        {
            var statusText = "";
            if (status > 0)
            {
                var statusObj = _orderStatusListRepository.GetSingle(x => x.Status == status);
                if (statusObj != null)
                {
                    statusText = statusObj.Name;
                    if (statusObj.Status < 8)
                    {
                        var translationObj = _translationRepo.GetSingle(x => x.SectionKey == "orderStatus" && x.Key == statusObj.Name);
                        if (translationObj != null)
                        {
                            statusText = translationObj.No_Value;
                        }
                    }
                }
            }
            return statusText;
        }
    }
}
