using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    /*public class DuettServices : IDuettServices
    {
       *//* public async Task<DuettCustomerModel> SyncCustomer(Customer customer)
        {
            string url = "/customer";
            string response = string.Empty;
            var postModel = new DuettCustomerModel();
            if (customer.Duett_Id == 0)
            {
                var customerObj = new DuettCustomerModel();
                postModel = await mapDuettCustomer(new DuettCustomerModel(), customer);

            }
            return;
        }

        public Task<DuettCustomerModel> mapDuettCustomer(DuettCustomerModel duettCustomerModel, Customer customer)
        {
            duettCustomerModel.VatNumber = customer.Vat;
            duettCustomerModel.CustomerNumber = customer.Custom_Number;
            duettCustomerModel.Address = new DuettAddressModel();

            duettCustomerModel.Address.Address1 = customer.Address;
            duettCustomerModel.Address.Address2 = customer.Address;
            duettCustomerModel.Address.Address3 = customer.Address;
            duettCustomerModel.Address.ZipCodeKey = customer.PostCode;

        }*//*
    }*/
}
