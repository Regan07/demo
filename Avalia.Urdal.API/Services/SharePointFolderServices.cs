using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SharePointFolderServices : ISharePointFolderServices
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointGraphServices _sharePointServices;
        private readonly IAuthServices _authServices;
        private readonly ISharePointFolderNames _sharePointFolderNames;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<Building> _buildingsRepository;

        private int userId = 0;

        public SharePointFolderServices(ISharePointGraphServices sharePointGraphServices,
            ISharePointGraphServices sharePointServices,
            IAuthServices authServices,
            ISharePointFolderNames sharePointFolderNames,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<Building> buildingsRepository)
        {
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointServices = sharePointServices;
            _authServices = authServices;
            _sharePointFolderNames = sharePointFolderNames;
            _sharePointSettingRepository = sharePointSettingRepository;

            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _buildingsRepository = buildingsRepository;

            userId = _authServices.GetUserId();
        }

        public Order SyncOrderFolder(Order obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string orderNumber = string.Empty;
                if (obj.Number != null)
                {
                    orderNumber = obj.Number.ToString();
                }

                var customerObj = _customerRepository.GetById(obj.CustomerId);
                
                customerObj = SyncCustomerFolder(customerObj);

                var orderFolder = _sharePointGraphServices.FindOrCreateFolder(customerObj.SharePoint_Id, _sharePointFolderNames.OrderFolder);//create order folder inside of customer folder and create current order folder
                var moduleFolderId = orderFolder.Id;

                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, orderNumber);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Customer SyncCustomerFolder(Customer obj)
        {
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            var customerFolderObj = _sharePointServices.GetFolder(obj.SharePoint_Id);
            if (customerFolderObj == null)
            {
                obj.SharePoint_Id = null;
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Name != null)
                {
                    name = obj.Name;
                }
                var moduleFolderId = getCustomerBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }


        public string findHseBaseFolderId ()
        {
            var moduleFolderId = getHseBaseFolder();
            return moduleFolderId;
        }
        public Event SyncEventsFolder(Event obj)
        {
            var folderObj = _sharePointServices.GetFolder(obj.SharePoint_Id);
            if (folderObj == null)
            {
                obj.SharePoint_Id = null;
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Title != null)
                {
                    name = obj.Title;
                }
                var moduleFolderId = getEventsListFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }
        public ChemicalList SyncChemicalListFolder(ChemicalList obj)
        {
            var folderObj = _sharePointServices.GetFolder(obj.SharePoint_Id);
            if (folderObj == null)
            {
                obj.SharePoint_Id = null;
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Name != null)
                {
                    name = obj.Name;
                }
                var moduleFolderId = getChemicalListFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Expertise SyncExpertiseFolder(Expertise obj)
        {
            var folderObj = _sharePointServices.GetFolder(obj.SharePoint_Id);
            if (folderObj == null)
            {
                obj.SharePoint_Id = null;
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Title != null)
                {
                    name = obj.Title;
                }
                var moduleFolderId = getExpertiseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Equipment SyncEquipmentFolder(Equipment obj)
        {
            if(obj.Building_Id != null)
            {
                var folderObj = _sharePointServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    string name = obj.Id.ToString();
                    if (obj.Number != null)
                    {
                        name = name + "-" + obj.Number;
                    }
                    if (!string.IsNullOrEmpty(obj.Serial_Number))
                    {
                        name = name + "-" + obj.Serial_Number;
                    }
                    if (obj.Model_Id != null)
                    {
                        var modelObj = _equipmentModelRepository.GetSingle(x => x.Id == obj.Model_Id);
                        if (modelObj != null)
                        {
                            name = name + "-" + modelObj.Name;
                        }
                    }
                    var buildingObj = _buildingsRepository.GetById(obj.Building_Id ?? 0);
                    if(buildingObj != null)
                    {
                        buildingObj = SyncBuildingFolder(buildingObj);//get buildings sharepoint id and create equipment inside of it
                        string buildingFolderId = buildingObj.SharePoint_Id;
                        var sPFolder = _sharePointGraphServices.FindOrCreateFolder(buildingFolderId, name);
                        if (sPFolder != null)
                        {
                            obj.SharePoint_Link = sPFolder.WebUrl;
                            obj.SharePoint_Id = sPFolder.Id;
                        }
                    }
                }
            }
            
            return obj;
        }

        public Building SyncBuildingFolder(Building obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if(!string.IsNullOrEmpty(obj.Short_Name))
                {
                    name = $"{obj.Short_Name}";
                }
                if(!string.IsNullOrEmpty(obj.Address))
                {
                    if(!string.IsNullOrEmpty(name))
                    {
                        name = $"{name}-{obj.Address}";
                    }
                    else
                    {
                        name = obj.Address;
                    }
                }
                if(!string.IsNullOrEmpty(obj.Zip))
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        name = $"{name}-{obj.Zip}";
                    }
                    else
                    {
                        name = obj.Zip;
                    }
                }
                if (!string.IsNullOrEmpty(obj.City))
                {
                    if (!string.IsNullOrEmpty(name))
                    {
                        name = $"{name}-{obj.City}";
                    }
                    else
                    {
                        name = obj.City;
                    }
                }
                
                var moduleFolderId = getEquipmentBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                    _buildingsRepository.Update(obj);
                }
            }
            return obj;
        }

        private string getUniqueEquipmentName(string name, string moduleFolderId, int index)
        {
            var sPFolder = _sharePointGraphServices.FindFolder(moduleFolderId, name);
            if(sPFolder != null)
            {
                index++;
                name = getUniqueEquipmentName(name + "-" + index, moduleFolderId, index);
            }
            return name;
        }

        private string getCustomerBaseFolder()
        {
            var setting = _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint setting is missing!");
            }
           
            if (string.IsNullOrEmpty(setting.Customer_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.CustomerFolder);
                if (sPFolder != null)
                {
                    setting.Customer_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Customer_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getHseBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Hse_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.HseFolder);
                if (sPFolder != null)
                {
                    setting.Hse_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Hse_Base_Folder_Id;
            return moduleFolderId;
        }
        private string getEventsListFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Events_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.EventsFolder);
                if (sPFolder != null)
                {
                    setting.Events_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Events_Base_Folder_Id;
            return moduleFolderId;
        }
        private string getChemicalListFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.ChemicalList_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.ChemicalListFolder);
                if (sPFolder != null)
                {
                    setting.ChemicalList_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.ChemicalList_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getExpertiseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Expertise_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.ExpertiseFolder);
                if (sPFolder != null)
                {
                    setting.Expertise_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Expertise_Base_Folder_Id;
            return moduleFolderId;
        }


        private string getEquipmentBaseFolder()
        {
            var setting = _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint setting is missing!");
            }

            if (string.IsNullOrEmpty(setting.Equipment_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.EquipmentFolder);
                if (sPFolder != null)
                {
                    setting.Equipment_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Equipment_Base_Folder_Id;
            return moduleFolderId;
        }

        private SharePointSetting getSharepointSetting()
        {
            var setting = _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint setting is missing!");
            } else
            {
                return setting;
            }
        }
     }
}
