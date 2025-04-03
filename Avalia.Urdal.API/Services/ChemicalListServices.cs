using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class ChemicalListServices : IChemicalListServices
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public ChemicalListServices(IAdminDBRepository<Tenant> tenantsRepository,
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IConnectionStringProvider connectionStringProvider,
                                    IConfiguration configuration)
        {
            _tenantsRepository = tenantsRepository;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;
        }

        public async Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model)
        {
            var fromTenant = await _tenantsRepository.GetSingle(x => x.Domain == model.FromTenantDomain);
            if (fromTenant == null)
            {
                throw new Exception("FROM Tenant is not found");
            }

            var toTenant = await _tenantsRepository.GetSingle(x => x.Domain == model.ToTenantDomain);
            if (toTenant == null)
            {
                throw new Exception("TO Tenant is not found");
            }

            IDBRepository<ChemicalList> chemicalListTemplateRepo = new DBRepository<ChemicalList>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);
            IDBRepository<Customer> suppliersTemplateRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);

            IDBRepository<ChemicalList> chemicalListTargetRepo = new DBRepository<ChemicalList>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<Customer> suppliersTargetRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<AutoGenerateNumber> _autoGenerateNumberRepository = new DBRepository<AutoGenerateNumber>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);

            var allChemicalList = await chemicalListTemplateRepo.GetAll();

            if (model.SpecificIds != null && model.SpecificIds.Count > 0)
            {
                allChemicalList = allChemicalList.Where(x => model.SpecificIds.Contains(x.Id));
            }

            var allSuppliers = await suppliersTemplateRepo.GetAll();

            var allSuppliersFromTargetDBEnum = await suppliersTargetRepo.GetAll();
            var allSuppliersFromTargetDB = allSuppliersFromTargetDBEnum.ToList();
            
            var allSupplierNumbersFromTargetDB = suppliersTargetRepo.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>().Result.ToList();
            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            var _enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
            if (autoGenerateNumberObj == null) autoGenerateNumberObj = new AutoGenerateNumber() { LastUsedCustomerNumber = 0 };

            foreach (var chemical in allChemicalList)
            {
                Customer targetSupplier = null;
                var supplierObj = allSuppliers.FirstOrDefault(x => x.Id == chemical.SupplierId);
                if (supplierObj != null)
                {
                    if (!string.IsNullOrEmpty(supplierObj.Name))
                    {
                        targetSupplier = allSuppliersFromTargetDB.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == supplierObj.Name.ToLower());
                    }

                    if (targetSupplier == null)
                    {
                        var clonedSupplierObj = CommonHelper.Clone(supplierObj);
                        clonedSupplierObj.Id = 0;
                        clonedSupplierObj.SharePoint_Id = null;
                        clonedSupplierObj.SharePoint_Link = null;
                        clonedSupplierObj.AzureSharePath = null;

                        clonedSupplierObj.Custom_Number = CustomerHelper.GetNextCustomerNumber(toTenant.Domain, _enabledIntegrations, allSupplierNumbersFromTargetDB, autoGenerateNumberObj);
                        targetSupplier = await suppliersTargetRepo.Add(clonedSupplierObj);
                        
                        //
                        autoGenerateNumberObj.LastUsedCustomerNumber = targetSupplier.Custom_Number;
                        if (autoGenerateNumberObj.Id == 0) autoGenerateNumberObj = await _autoGenerateNumberRepository.Add(autoGenerateNumberObj);
                        else autoGenerateNumberObj = await _autoGenerateNumberRepository.Update(autoGenerateNumberObj);

                        allSuppliersFromTargetDB.Add(targetSupplier);

                        allSupplierNumbersFromTargetDB.Add(new DTO_CustomerSimplifiedModelWithCustomNumber() { Id = targetSupplier.Id, Custom_Number = targetSupplier.Custom_Number });
                    }
                }
                var clonedChemicalList = CommonHelper.Clone(chemical);
                clonedChemicalList.Id = 0;
                if (targetSupplier != null)
                {
                    clonedChemicalList.SupplierId = targetSupplier.Id;
                }
                else
                {
                    clonedChemicalList.SupplierId = 0;
                }
                clonedChemicalList.AzureSharePath = null;
                clonedChemicalList.SharePoint_Id = null;
                clonedChemicalList.SharePoint_Link = null;
                await chemicalListTargetRepo.Add(clonedChemicalList);
            }

            return true;
        }

    }
}
