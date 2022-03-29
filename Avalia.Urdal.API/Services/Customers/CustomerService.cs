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
        private readonly IDBRepository<CustomerAddress> _contactAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly ISyncForIntegrations _syncForIntegrations;
        public CustomerService(IDBRepository<Customer> customerRepository, IDBRepository<CustomerAddress> contactAddressRepository
            , ISyncForIntegrations syncForIntegrations, IDBRepository<Contact> contactRepository)
        {
            _customerRepository = customerRepository;
            _contactAddressRepository=contactAddressRepository;
            _syncForIntegrations = syncForIntegrations;
            _contactRepository = contactRepository;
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
                    if (existingObj.Custom_Number == null || existingObj.Custom_Number == 0)
                    {
                        existingObj.Custom_Number = getNumber();
                    }
                    existingObj.Name = item.Name;
                    existingObj.Phone = item.Mobile;
                    existingObj.Email = item.Email;
                    existingObj.Invoice_Email = item.InvoiceEmail;
                    existingObj.OrganizationNumber = item.OrganizationNumber;
                    existingObj.IsCustomer = item.IsCustomer;
                    existingObj.IsSupplier = item.IsSupplier;
                    if (existingObj.Id == 0)
                    {
                        existingObj = _customerRepository.Add(existingObj);
                        
                        try
                        {//sync to integrations
                            _syncForIntegrations.On_CustomerCreate(existingObj);
                        }
                        catch 
                        {

                        }
                    }
                    else
                    {
                        existingObj = _customerRepository.Update(existingObj);
                        try
                        {
                            //sync to integrations
                            _syncForIntegrations.On_CustomerUpdate(existingObj);
                        }
                        catch 
                        {
                        }
                    }

                     var _address= _contactAddressRepository.GetMultiple(x => x.Address1 == item.Address1 && x.PostCode == item.PostCode && x.Customer_Id == existingObj.Id).FirstOrDefault() ;
                    bool _hasRecord = true;
                    if (_address == null)
                    {
                        _hasRecord = false;
                    }
                    else
                    {
                        if (_address.Id == 0)
                        {
                            _hasRecord = false;
                        }
                    }
                    if (!_hasRecord)
                    {
                        //insert address
                        CustomerAddress contactAddress = new CustomerAddress();
                        contactAddress.Address1 = item.Address1;
                        contactAddress.Address2 = item.Address2;
                        contactAddress.PostCode = item.PostCode;
                        contactAddress.City = item.City;
                        contactAddress.Country = item.Country;
                        contactAddress.Customer_Id = existingObj.Id;
                        contactAddress.Type = 1;
                        _address = _contactAddressRepository.Add(contactAddress);
                        //sync to integrations
                        try
                        {
                            _syncForIntegrations.On_CustomerAddressUpdate(existingObj, _address);


                        }
                        catch 
                        {
                        }
                    }
                    else
                    {
                        _address.Address1 = item.Address1;
                        _address.Address2 = item.Address2;
                        _address.PostCode = item.PostCode;
                        _address.City = item.City;
                        _address.Country = item.Country;
                        _address.Customer_Id = existingObj.Id;
                        //update address
                        _contactAddressRepository.Update(_address);
                        try
                        {
                            //sync to integrations
                            _syncForIntegrations.On_CustomerAddressUpdate(existingObj, _address);
                        }
                        catch 
                        {
                        }
                    }
                   

                    var _contact= _contactRepository.GetMultiple(x => x.FirstName == item.ContactFirstName && x.LastName == item.ContactLastName && x.Email == item.Email && x.Customer_Id == existingObj.Id).FirstOrDefault();
                    _hasRecord = true;
                    if (_contact == null)
                    {
                        _hasRecord = false;
                    }
                    else
                    {
                        if (_contact.Id == 0)
                        {
                            _hasRecord = false;
                        }
                    }
                    if (_contact ==null)
                    {
                        //insert address
                        Contact contactObj = new Contact();
                        contactObj.FirstName = item.ContactFirstName;
                        contactObj.LastName = item.ContactLastName;
                        contactObj.Email = item.Email;
                        contactObj.MobilePhone = item.ContactMobile;
                        contactObj.Telephone = item.ContactPhone;
                        contactObj.Customer_Id = existingObj.Id;
                        contactObj= _contactRepository.Add(contactObj);
                        try
                        {
                            //sync to integrations
                            _syncForIntegrations.On_ContactCreate(contactObj);
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        _contact.FirstName = item.ContactFirstName;
                        _contact.LastName = item.ContactLastName;
                        _contact.Email = item.Email;
                        _contact.MobilePhone = item.ContactMobile;
                        _contact.Telephone = item.ContactPhone;
                        _contact.Customer_Id = existingObj.Id;
                        //update address
                        _contactRepository.Update(_contact);
                        try
                        {
                            //sync to integrations
                            _syncForIntegrations.On_ContactUpdate(_contact);
                        }
                        catch 
                        {

                        }
                    }

                    
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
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
                    // string name = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(number))
                    {
                        ImportCustomer model = new ImportCustomer();
                        {
                            //number
                            var value = number;
                            int customerNumber = 0;
                            if (int.TryParse(value, out customerNumber))
                            {
                                model.Custom_Number = customerNumber;
                            }
                        }
                        {
                            //Name
                            model.Name = cells[$"B{row}"].Text;
                        }
                        {
                            //OrganizationNumber
                            model.OrganizationNumber = cells[$"C{row}"].Text; ;
                        }
                        {
                            //Mobile
                            model.Mobile = cells[$"E{row}"].Text; ;
                        }
                        {
                            //Email
                            model.Email = cells[$"F{row}"].Text;
                        }
                        {
                            //Address2
                            model.Address1 = cells[$"G{row}"].Text; ;
                        }
                        {
                            //PostCode
                            model.PostCode = cells[$"H{row}"].Text; ;
                        }
                        {
                            //City
                            model.City = cells[$"I{row}"].Text; ;
                        }
                        {
                            //Country
                            model.Country = cells[$"J{row}"].Text; ;
                        }
                        {
                            //InvoiceEmail
                            model.InvoiceEmail = cells[$"T{row}"].Text;
                        }
                        {
                            //ContactFirstName
                            model.ContactFirstName = cells[$"K{row}"].Text;
                        }
                        {
                            //ContactLastName
                            model.ContactLastName = cells[$"L{row}"].Text;
                        }
                        {
                            //ContactEmail
                            model.ContactPhone = cells[$"Q{row}"].Text;
                        }
                        {
                            //ContactMobile
                            model.ContactMobile = cells[$"R{row}"].Text;
                        }
                        {
                            //ContactEmail
                            model.ContactEmail = cells[$"S{row}"].Text;
                        }
                      
                        model.IsCustomer = true;//TODO It should come from excel sheet
                        models.Add(model);
                    }
                    else { 
                        read = false; 
                    }
                }
            }
            return models;
        }
        private int getNumber()
        {
            int numStarts = 200000;
            int maxNumber = 0;
            var allRecords = _customerRepository.GetAll();
            if (allRecords != null && allRecords.Count > 0)
            {
                var lastRecord = allRecords.OrderByDescending(x => x.Custom_Number).FirstOrDefault();
                maxNumber = lastRecord.Custom_Number ?? 0;
            }
            if (maxNumber < numStarts)
            {
                maxNumber = numStarts;
            }
            if (maxNumber >= numStarts)
            {
                maxNumber = maxNumber + 1;
            }

            return maxNumber;
        }
    }
}
