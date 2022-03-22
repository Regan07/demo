using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Customers
{
    public class CustomerService: ICustomerService
    {
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<ContactAddress> _contactAddressRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public CustomerService(IDBRepository<Customer> customerRepository, IDBRepository<ContactAddress> contactAddressRepository, ISyncForIntegrations syncForIntegrations)
        {
            _customerRepository = customerRepository;
            _contactAddressRepository=contactAddressRepository;
            _syncForIntegrations = syncForIntegrations;
        }
        public void ImportCustomers(string filePath)
        {
            var customers = ExtractDataFromXlsx(filePath);
            Task.Run(() => importCustomers(customers));
        }
        private void importCustomers(List<ImportCustomer> customers)
        {
            var existingObjs = _customerRepository.GetAll();
            foreach (var item in customers)
            {

                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Custom_Number == item.Custom_Number);
                    if (existingObj == null)
                    {
                        existingObj = new Customer();
                        existingObj.IsActive = true;
                        existingObj.Custom_Number = item.Custom_Number;
                    }
                    existingObj.Name = item.Name;
                    existingObj.Phone = item.Phone;
                //    existingObj.Email = item.Email;
                    existingObj.OrganizationNumber = item.OrganizationNumber;

                    //TODO : sync to integrations pending
                    if (existingObj.Id == 0)
                    {
                        existingObj = _customerRepository.Add(existingObj);
                    }
                    else
                    {
                        existingObj = _customerRepository.Update(existingObj);
                    }

                     var _address= _contactAddressRepository.GetMultiple(x => x.Address1 == item.Address1 && x.Post == item.PostCode && x.Contact_Id== existingObj.Id).FirstOrDefault() ;
                    if (_address.Id == 0)
                    {
                        //insert address
                        ContactAddress contactAddress = new ContactAddress();
                        contactAddress.Address1 = item.Address1;
                        contactAddress.Address2 = item.Address2;
                        contactAddress.Post = item.PostCode;
                        contactAddress.City = item.City;
                            _contactAddressRepository.Add(contactAddress);
                    }
                    else
                    {
                        _address.Address1 = item.Address1;
                        _address.Address2 = item.Address2;
                        _address.Post = item.PostCode;
                        _address.City = item.City;
                        //update address
                        _contactAddressRepository.Update(_address);
                    }
                    //sync to integrations
                     _syncForIntegrations.On_CustomerUpdate(existingObj);
                }
                catch (Exception ex)
                {
                   // _logger.LogError($"ImportProducts - P.No:{item.Number} -{ex.ToString()}");
                }
            }
        }
        private List<ImportCustomer> ExtractDataFromXlsx(string filePath)
        {
            List<ImportCustomer> models = new List<ImportCustomer>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var number = cells[$"A{row}"].Text;
                    string name = cells[$"B{row}"].Text;
                    string Address = cells[$"C{row}"].Text;
                   
                        ImportCustomer model = new ImportCustomer();
                        {
                        //number
                           var value = number;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                model.Custom_Number = parsedValue;
                            }
                        }
                        {
                            //Name
                            model.Name = name;
                        }
                        {
                            //Address1
                            model.Address1 = Address;
                        }
                        {
                            //Address2
                            model.Address2 = cells[$"D{row}"].Text; ;
                        }
                        {
                        //PostCode
                        model.PostCode = cells[$"E{row}"].Text; ;
                        }
                        {
                        //City
                           model.City = cells[$"F{row}"].Text; ;
                         }
                        {
                        //Mobile
                        model.Mobile = cells[$"G{row}"].Text; ;
                         }
                        {
                            //OrganizationNumber
                            model.OrganizationNumber = cells[$"I{row}"].Text; ;
                          }
                        {
                            //OrganizationNumber
                            model.Phone = cells[$"J{row}"].Text; ;
                         }

                        models.Add(model);
                    
                }
            }
            return models;
        }
    }
}
