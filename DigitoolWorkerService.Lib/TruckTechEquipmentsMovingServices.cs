using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DAL;
using DigitoolService.Lib.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.DAL.AdminModels;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class TruckTechEquipmentsMovingServices
    {
        private readonly IConfiguration _configuration;
        public TruckTechEquipmentsMovingServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void MoveEquipments()
        {
            try
            {
                string templateDBName = "digitoolstaging_avalia102_onmicrosoft_com_Trucktech_AS_New";

                string targetDBName = "digitool_ttutleie_no_Trucktech_Utleie_AS";

                AdminDBRepository<Tenant> tenantsRepository = new AdminDBRepository<Tenant>(_configuration);
                var templateTenant = tenantsRepository.GetSingle(x => x.DBName == templateDBName);
                if(templateTenant == null)
                {
                    throw new Exception("Template tenant not found!");
                }

                DBRepository<Equipment> equipmentTemplateRepo = new DBRepository<Equipment>(_configuration, templateTenant);
                DBRepository<Customer> customersTemplateRepo = new DBRepository<Customer>(_configuration, templateTenant);
                DBRepository<EquipmentType> equipmentTypeTemplateRepo = new DBRepository<EquipmentType>(_configuration, templateTenant);
                DBRepository<EquipmentFabricate> equipmentFabricateTemplateRepo = new DBRepository<EquipmentFabricate>(_configuration, templateTenant);
                DBRepository<EquipmentModel> equipmentModelTemplateRepo = new DBRepository<EquipmentModel>(_configuration, templateTenant);
                DBRepository<EquipmentCategory> equipmentCategoryTemplateRepo = new DBRepository<EquipmentCategory>(_configuration, templateTenant);

                var templateEquipments = equipmentTemplateRepo.GetMultiple(x => x.AvailableForRental);
                var templateCustomers = customersTemplateRepo.GetAll();
                var templateEquipmentTypes = equipmentTypeTemplateRepo.GetAll();
                var templateEquipmentFabricate = equipmentFabricateTemplateRepo.GetAll();
                var templateEquipmentModels = equipmentModelTemplateRepo.GetAll();
                var templateEquipmentCategories = equipmentCategoryTemplateRepo.GetAll();

                var targetTenant = tenantsRepository.GetSingle(x => x.DBName == targetDBName);
                if(targetTenant == null)
                {
                    throw new Exception("Target tenant not found!");
                }

                DBRepository<Equipment> equipmentTargetRepo = new DBRepository<Equipment>(_configuration, targetTenant);
                DBRepository<Customer> customersTargetRepo = new DBRepository<Customer>(_configuration, targetTenant);
                DBRepository<EquipmentType> equipmentTypeTargetRepo = new DBRepository<EquipmentType>(_configuration, targetTenant);
                DBRepository<EquipmentFabricate> equipmentFabricateTargetRepo = new DBRepository<EquipmentFabricate>(_configuration, targetTenant);
                DBRepository<EquipmentModel> equipmentModelTargetRepo = new DBRepository<EquipmentModel>(_configuration, targetTenant);
                DBRepository<EquipmentCategory> equipmentCategoryTargetRepo = new DBRepository<EquipmentCategory>(_configuration, targetTenant);

                var allEquipmentsFromTargetDB = equipmentTargetRepo.GetAll();

                foreach (var equipment in templateEquipments)
                {
                    if (!string.IsNullOrEmpty(equipment.Serial_Number))
                    {
                        var existingEquipment = allEquipmentsFromTargetDB.FirstOrDefault(x => !string.IsNullOrEmpty(x.Serial_Number) && x.Serial_Number == equipment.Serial_Number);
                        if (existingEquipment == null)
                        {
                            //if only the equipment does not exists in the target DB the sync it

                            var clonedEquipment = CommonHelper.Clone(equipment);
                            clonedEquipment.Id = 0;

                            clonedEquipment.Customer_Id = 0;
                            if (equipment.Customer_Id != null && equipment.Customer_Id != 0)
                            {
                                var customerInTemplateDB = templateCustomers.FirstOrDefault(x => x.Id == equipment.Customer_Id);
                                if (customerInTemplateDB != null && !string.IsNullOrEmpty(customerInTemplateDB.Name))
                                {
                                    var customerInTargetDB = customersTargetRepo.GetSingle(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim().ToLower() == customerInTemplateDB.Name.Trim().ToLower());
                                    if (customerInTargetDB != null)
                                    {
                                        clonedEquipment.Customer_Id = customerInTargetDB.Id;
                                    }
                                }
                            }

                            {
                                if (clonedEquipment.CategoryId != null)
                                {
                                    var equipmentCategory = templateEquipmentCategories.FirstOrDefault(x => x.Id == clonedEquipment.CategoryId);
                                    if (equipmentCategory != null)
                                    {
                                        var categoryInTargetDB = equipmentCategoryTargetRepo.GetSingle(x => x.Name == equipmentCategory.Name);
                                        if (categoryInTargetDB != null)
                                        {
                                            clonedEquipment.CategoryId = categoryInTargetDB.Id;
                                        }
                                        else
                                        {
                                            var clonedCategory = CommonHelper.Clone(equipmentCategory);
                                            clonedCategory.Id = 0;
                                            clonedCategory = equipmentCategoryTargetRepo.Add(clonedCategory);
                                            clonedEquipment.CategoryId = clonedCategory.Id;
                                        }
                                    }
                                }
                            }

                            {
                                if (clonedEquipment.Type_Id != null)
                                {
                                    var equipmentType = templateEquipmentTypes.FirstOrDefault(x => x.Id == clonedEquipment.Type_Id);
                                    if (equipmentType != null)
                                    {
                                        var typeInTargetDB = equipmentTypeTargetRepo.GetSingle(x => x.Name == equipmentType.Name);
                                        if (typeInTargetDB != null)
                                        {
                                            clonedEquipment.Type_Id = typeInTargetDB.Id;
                                        }
                                        else
                                        {
                                            var clonedType = CommonHelper.Clone(equipmentType);
                                            clonedType.Id = 0;
                                            clonedType.CategoryId = clonedEquipment.CategoryId;
                                            clonedType = equipmentTypeTargetRepo.Add(clonedType);
                                            clonedEquipment.Type_Id = clonedType.Id;
                                        }
                                    }
                                }
                            }

                            {
                                if (clonedEquipment.Fabricate_Id != null)
                                {
                                    var equipmentFabricate = templateEquipmentFabricate.FirstOrDefault(x => x.Id == clonedEquipment.Fabricate_Id);
                                    if (equipmentFabricate != null)
                                    {
                                        var fabricateInTargetDB = equipmentFabricateTargetRepo.GetSingle(x => x.Name == equipmentFabricate.Name);
                                        if (fabricateInTargetDB != null)
                                        {
                                            clonedEquipment.Fabricate_Id = fabricateInTargetDB.Id;
                                        }
                                        else
                                        {
                                            var clonedFabricate = CommonHelper.Clone(equipmentFabricate);
                                            clonedFabricate.Id = 0;
                                            clonedFabricate = equipmentFabricateTargetRepo.Add(clonedFabricate);
                                            clonedEquipment.Fabricate_Id = clonedFabricate.Id;
                                        }
                                    }
                                }
                            }

                            {
                                if (clonedEquipment.Model_Id != null)
                                {
                                    var equipmentModel = templateEquipmentModels.FirstOrDefault(x => x.Id == clonedEquipment.Model_Id);
                                    if (equipmentModel != null)
                                    {
                                        var modelInTargetDB = equipmentModelTargetRepo.GetSingle(x => x.Name == equipmentModel.Name);
                                        if (modelInTargetDB != null)
                                        {
                                            clonedEquipment.Model_Id = modelInTargetDB.Id;
                                        }
                                        else
                                        {
                                            var clonedModel = CommonHelper.Clone(equipmentModel);
                                            clonedModel.Id = 0;
                                            clonedModel.FabricateId = clonedEquipment.Fabricate_Id;
                                            clonedModel = equipmentModelTargetRepo.Add(clonedModel);
                                            clonedEquipment.Model_Id = clonedModel.Id;
                                        }
                                    }
                                }
                            }
                            equipmentTargetRepo.Add(clonedEquipment);
                        }

                    }

                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("MoveEquipments() - " + ex.ToString());
            }

        }
    }
}
