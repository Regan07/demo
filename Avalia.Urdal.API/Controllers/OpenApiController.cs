using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL;
using Dapper;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenApiController : ControllerBase
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        public OpenApiController(IGraphAPIConfiguration graphAPIConfiguration)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
        }

        [HttpPost]
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var result = new OpenApiEquipmentResponseModel();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            if (!string.IsNullOrEmpty(model.Barcode))
            {
                IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, tenant.DBName);
                var equipment = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower() == model.Barcode.ToLower()));
                if (equipment == null) equipment = await equipmentRepository.GetSingle(x => (x.Serial_Number != null && x.Serial_Number.ToLower() == model.Barcode.ToLower()));

                if (equipment != null)
                {
                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(configuration, tenant.DBName);
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@id", equipment.Id);
                    var record = await dBProcedureRepository.GeEquipmentDetailView(parameters);
                    var equipmentObj = record.FirstOrDefault();
                    if (equipmentObj != null)
                    {
                        result = JsonConvert.DeserializeObject<OpenApiEquipmentResponseModel>(JsonConvert.SerializeObject(equipmentObj));

                        // next visit and last visit calculation logic, later try to move in service
                        var validOrdersForLastVisit = new List<Order>();
                        var validOrdersForNextVisit = new List<Order>();
                        DateTime? Last_Visit = null;
                        DateTime? Next_Visit = null;
                        IDBRepository<OrderEquipment> orderEquipmentRepository = new DBRepository<OrderEquipment>(configuration, tenant.DBName);
                        var allOrderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipmentObj.Id);
                        if (allOrderEquipments != null && allOrderEquipments.Count() > 0)
                        {
                            var allOrderEquipmentOrderIds = allOrderEquipments.Select(x => x.Order_Id).ToList();
                            IDBRepository<OrderType> orderTypeRepository = new DBRepository<OrderType>(configuration, tenant.DBName);
                            IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, tenant.DBName);
                            var allOrderTypes = await orderTypeRepository.GetAll();
                            var allOrders = await orderRepository.GetMultiple(x => allOrderEquipmentOrderIds.Contains(x.Id) && x.StartDate != null);
                            foreach (var order in allOrders)
                            {
                                var currentOrderType = allOrderTypes.Where(x => x.Id == order.Type_Id && x.IsServiceType == true);
                                if (currentOrderType != null)
                                {
                                    if (order.Status == 3 || order.Status == 4 || order.Status == 5)
                                    {
                                        validOrdersForLastVisit.Add(order);
                                    }

                                    if (order.Status != 3 && order.Status != 4 && order.Status != 5)
                                    {
                                        validOrdersForNextVisit.Add(order);
                                    }
                                }
                            }
                        }

                        if (validOrdersForLastVisit.Count > 0)
                        {
                            validOrdersForLastVisit = validOrdersForLastVisit.OrderByDescending(x => x.StartDate).ToList();
                            Last_Visit = validOrdersForLastVisit.First().StartDate;
                        }

                        if (validOrdersForNextVisit.Count > 0)
                        {
                            validOrdersForNextVisit = validOrdersForNextVisit.OrderBy(x => x.StartDate).ToList();
                            Next_Visit = validOrdersForNextVisit.First().StartDate;
                        }

                        result.Last_Visit = Last_Visit == null ? result.LastService : Last_Visit;
                        if (Next_Visit == null)
                        {
                            result.Next_Visit = Last_Visit == null ? Next_Visit : Last_Visit.Value.AddMonths(result.ServiceInterval ?? 0);
                        }
                        else
                        {
                            result.Next_Visit = Next_Visit;
                        }

                        // checklist is approved flag logics
                        IDBRepository<EquipmentChecklist> equipmentChecklistRepository = new DBRepository<EquipmentChecklist>(configuration, tenant.DBName);
                        var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == result.Id && x.Is_Approved == true);
                        if (equipmentChecklists != null && equipmentChecklists.Count() > 0)
                        {
                            var equipmentChecklistsTemplateIds = equipmentChecklists.Select(x => x.Checklist_Template_Id ?? 0).ToList().Distinct();
                            IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(configuration, tenant.DBName);
                            var checklistObj = checklistRepository.GetSingle(x => equipmentChecklistsTemplateIds.Contains(x.Id) && x.IsMachineServiceChecklist == true);
                            if (checklistObj != null)
                            {
                                result.Is_Approved = true;
                            }
                        }

                    }
                }
            }

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, tenant.DBName);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
            if (systemConfig != null)
            {
                result.Domain_Logo = systemConfig.Logo;
                result.Equipment_As_Machine = systemConfig.Equipment_As_Machine;
            }
            result.NotUsingSharePoint = tenant.NotUsingSharePoint;
            return result;
        }

        [HttpPost]
        [Route("sharepoint_get_all_folder_items_and_fields/{id}")]
        public async Task<ActionResult<SharePointItemsAndFields>> GetAllFolderItemsAndFields(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            string id, OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, tenant.DBName);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if(string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            SharePointItemsAndFields result = new SharePointItemsAndFields();
            result.Items = await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);
            result.Fields = await secondarySharePointGraphServices.GetSelectedFields(accessToken, sharePointSetting);
            return result;
        }

        [HttpPost]
        [Route("sharepoint_get_subfolder_items/{id}")]
        public async Task<ActionResult<List<SharePointItem>>> GetSubfolderFolderItems([FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            string id, OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, tenant.DBName);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            return await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);
        }

        private async Task<string> getSharePointAccessToken(SharePointSetting sharePointSetting, IDBRepository<SharePointSetting> _sharePointSettingRepository)
        {
            if (sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, sharePointSetting.RefreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    sharePointSetting.AccessToken = authResult.AccessToken;
                    sharePointSetting.RefreshToken = authResult.RefreshToken;
                    sharePointSetting.AccessTokenExpiresAt = expiresIn;
                    await _sharePointSettingRepository.Update(sharePointSetting);

                    return sharePointSetting.AccessToken;
                }
                else
                {
                    throw new Exception("Somethign went wrong while creating authtoken for sharepoint!");
                }
            }
            else
            {
                return sharePointSetting.AccessToken;
            }
        }

        [HttpPost]
        [Route("azure_get_folder_items/{equipment_id}")]
        public async Task<ActionResult<AzureItemsAndCurrentPath>> GetFolderItems(
            int id, OpenApiEquipmentRequestModel model)
        {
            int module_id = (int)ModuleIdConstants.EQUIPMENT;
            //if (string.IsNullOrEmpty(current_folder_path))
            //{
            //    //  current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            //}

            AzureItemsAndCurrentPath result = new AzureItemsAndCurrentPath();
            // result.CurrentPath = current_folder_path;
            //result.Items = await _azureStorageServices.GetItems(current_folder_path);
            return result;
        }

        [HttpPost]
        [Route("create_orderoverview_from_rental")]
        public async Task<ActionResult<bool>> CreateOrderOverviewRecordsForRental(
            RentalEquipmentModelView model,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] IOrderOverviewServices orderOverviewServices)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenantObj = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenantObj == null) return Unauthorized();

            if (tenantObj != null)
            {
                IDBRepository<Product> _productsRepository = new DBRepository<Product>(configuration, tenantObj.DBName);
                IDBRepository<OrderProduct> _orderProductsRepository = new DBRepository<OrderProduct>(configuration, tenantObj.DBName);
                IDBRepository<Warehouse> _warehouseRepository = new DBRepository<Warehouse>(configuration, tenantObj.DBName);
                IDBRepository<WarehouseLocation> _warehouseLocationRepository = new DBRepository<WarehouseLocation>(configuration, tenantObj.DBName);

                var allProducts = await _productsRepository.GetAll();
                var allWarehouses = await _warehouseRepository.GetAll();
                var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

                List<OrderProduct> orderProducts = new List<OrderProduct>();

                foreach (var rentalObj in model.RentalAndProducts)
                {
                    var rentalEquipment = rentalObj.OrderRentalEquipment;
                    var rentalEquipmentProducts = rentalObj.OrderRentalEquipmentProducts;

                    // Loop throgh the rental products
                    foreach (var rentalProduct in rentalEquipmentProducts)
                    {
                        var productObj = allProducts.ToList().Find(x => x.Id == rentalProduct.ProductId);
                        if (productObj != null)
                        {
                            OrderProduct orderProduct = new OrderProduct();
                            orderProduct.OrderId = rentalEquipment.OrderId;
                            orderProduct.ProductId = rentalProduct.ProductId;

                            orderProduct.Cost = (float?)(rentalProduct.PriceExVat ?? 0);
                            orderProduct.Price = (float?)(rentalProduct.PriceExVat ?? 0);
                            orderProduct.ProductNumber = productObj.Number;
                            orderProduct.Product_Text = productObj.Name;
                            orderProduct.ProductGroupId = productObj.Group_Id;
                            orderProduct.EquipmentRentalId = rentalEquipment.Id;
                            orderProduct.EquipmentRentalProductId = rentalProduct.Id;

                            orderProduct.Qty = (float)rentalProduct.InvoiceQty;

                            orderProduct.DateUsed = DateTime.Now;

                            orderProduct = await orderOverviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                            orderProduct = await _orderProductsRepository.Add(orderProduct);
                            orderProducts.Add(orderProduct);
                        }
                    }
                }
                await orderOverviewServices.AddOrUpdateFromProduct(orderProducts);
                return true;
            }
            else
            {
                throw new Exception($"No such tenant ({model.Domain}) found!");
            }
        }

        [HttpPost]
        [Route("create_invoice_from_order/{order_id}")]
        public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, bool include_hours_and_products, List<int> listOfOverviewIds,
            [FromServices] IInvoiceServices _invoiceServices)
        {
            var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, include_hours_and_products, listOfOverviewIds);
            return invoice;
        }

        [HttpPost]
        [Route("bulk_update_invoice_items/{id}")]
        public async Task<ActionResult<InvoiceAndInvoiceItems>> BulkSave(
            [FromServices] IInvoiceServices invoiceServices,
            int id, InvoiceItemBulkSave items)
        {
            return await invoiceServices.AddOrUpdateInvoiceItems(id, items);
        }
    }
}