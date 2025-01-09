using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Helpers
{
    public static class ModuleFolderNamingHelper
    {

        public static string GetOrderFolderName(Order obj)
        {
            string folderName = string.Empty;
            if (obj.Number != null)
            {
                folderName = $"{obj.Number}";
            }
            if (!string.IsNullOrEmpty(obj.Name))
            {
                folderName = $"{folderName} - {obj.Name}";
            }
            return folderName;
        }

        public static string GetOfferFolderName(Offer obj)
        {
            string offerNumber = string.Empty;
            if (obj.Number != null)
            {
                offerNumber = obj.Number.ToString();
            }
            if (!string.IsNullOrEmpty(obj.Name))
            {
                offerNumber = $"{offerNumber}-{obj.Name}";
            }
            return offerNumber;
        }
        
        public static string GetInspectionFolderName(Inspection obj)
        {
            string controlNumber = string.Empty;
            if (obj.ControlNumber != null)
            {
                controlNumber = obj.ControlNumber.ToString();
            }
            if (!string.IsNullOrEmpty(obj.Name))
            {
                controlNumber = $"{controlNumber}"; // -{obj.Name}
            }
            return controlNumber;
        }

        public static string GetCustomerFolderName(Customer obj, string type)
        {
            string name = string.Empty;
            if (type == Constants.CUSTOMER_CREATION_BY_NUMBER_NAME)
            {
                if (obj.Custom_Number != null)
                {
                    name = obj.Custom_Number.ToString();
                }
                if (!string.IsNullOrEmpty(obj.Name))
                {
                    name = $"{name}-{obj.Name}";
                }
            } 
            else if (!string.IsNullOrEmpty(obj.Name))
            {
                name = obj.Name;
            }
            return name;
        }

        public static string GetLeadFolderName(Lead obj, string type)
        {
            string name = string.Empty;
            //if (type == Constants.CUSTOMER_CREATION_BY_NUMBER_NAME)
            //{
            //    if (obj.Custom_Number != null)
            //    {
            //        name = obj.Custom_Number.ToString();
            //    }
            //    if (!string.IsNullOrEmpty(obj.Name))
            //    {
            //        name = $"{name}-{obj.Name}";
            //    }
            //}
            //else 
            if (!string.IsNullOrEmpty(obj.Name))
            {
                name = obj.Name;
            }
            return name;
        }

        public static string GetProductionFolderName(ProductionOrder obj)
        {
            string name = string.Empty;
            if (!string.IsNullOrEmpty(obj.Number))
            {
                name = obj.Number;
            }
            if (obj.Order_Date != null)
            {
                name = $"{name}_{obj.Order_Date.Value.ToString("dd.MM.yyyy")}";
            }
            return name;
        }

        public static string GetEmployeeFolderName(User obj)
        {
            string name = CommonHelper.getSafeNameForSharepoint(obj.Name).Replace(" ", "_") + "_" + obj.Id.ToString();
            return name;
        }

        public static string GetProjectFolderName(Project obj)
        {
            string name = $"{obj.Number}-{obj.Name}";
            return name;
        }

        public static string GetEventFolderName(Event obj)
        {
            string name = string.Empty;
            if (obj.Title != null)
            {
                name = obj.Title;
            }
            return name;
        }

        public static string GetExpenseFolderName(Expense obj)
        {
            string name = string.Empty;
            if (obj.Title != null)
            {
                name = obj.Title;
            }
            return name;
        }

        public static string GetChemicalListFolderName(ChemicalList obj)
        {
            string name = string.Empty;
            if (obj.Name != null)
            {
                name = obj.Name;
            }
            return name;
        }

        public static string GetProcessFolderName(HSEProcessDiagram obj)
        {
            string name = string.Empty;
            if (obj.Name != null)
            {
                name = obj.Name;
            }
            return name;
        }

        public static string GetExpertiseFolderName(Expertise obj)
        {
            string name = string.Empty;
            if (obj.Title != null)
            {
                name = obj.Title;
            }
            return name;
        }

        public static string GetTodoFolderName(ToDo obj)
        {
            string name = string.Empty;
            if (obj.Title != null)
            {
                name = $"{obj.Id}-{obj.Title}";
            }
            return name;
        }

        public static string GetProductFolderName(Product obj)
        {
            string name = string.Empty;
            if (!string.IsNullOrEmpty(obj.Number))
            {
                name = $"{obj.Number}-{obj.Name}";
            }
            else
            {
                name = obj.Name;
            }
            return name;
        }

        public static string GetEquipmentFolderName(Equipment obj, EquipmentModel modelObj)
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
            if (obj.Model_Id != null && modelObj != null)
            {
                name = name + "-" + modelObj.Name;
            }
            return name;
        }

        public static string GetInternalEquipmentFolderName(InternalEquipment obj, EquipmentModel modelObj)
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
                if (modelObj != null)
                {
                    name = name + "-" + modelObj.Name;
                }
            }
            return name;
        }

        public static string GetBuildingFolderName(Building obj)
        {
            string name = string.Empty;
            if (!string.IsNullOrEmpty(obj.Short_Name))
            {
                name = $"{obj.Short_Name}";
            }
            if (!string.IsNullOrEmpty(obj.Address))
            {
                if (!string.IsNullOrEmpty(name))
                {
                    name = $"{name}-{obj.Address}";
                }
                else
                {
                    name = obj.Address;
                }
            }
            if (!string.IsNullOrEmpty(obj.Zip))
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
            return name;
        }

        public static string GetSupplierOrderFolderName(WarehouseOrder obj)
        {
            string name = obj.Number;
            return name;
        }

        public static string GetServiceContractFolderName(ServiceContract obj)
        {
            string name = obj.Number.ToString();
            if (obj.Name != null)
            {
                name = name + "-" + obj.Name;
            }
            return name;
        }
    }
}
