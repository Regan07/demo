using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.API.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferController : Controller
    {
        private readonly IOfferServices _offerServices;
        private readonly ICurrencyServices _currencyServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IOfferOrderOverviewService _offerOrderOverviewService;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderServices _orderServices;

        private readonly IAuthServices _authServices;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConfiguration _configuration;

        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOverviewRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<OfferHistory> _offerHistoriesRepository;
        private readonly IDBRepository<OfferEquipment> _offerEquipmentsRepository;
        private readonly IDBRepository<OfferBuilding> _offerBuildingRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly IDBRepository<OfferEarningAndDiscount> _offerEarningAndDiscountRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<OfferAttachmentFile> _offerAttachmentFileRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CommonSetting> _settingsRepository;
        private readonly IDBRepository<CustomerFixedPricing> _customerFixedPricingRepository;
        private readonly IDBRepository<OfferHourPricing> _offerHoursPricingRepository;
        private readonly IMailServices _mailServices;

        private readonly IMapper _mapper;
        private int userId = 0;
        public OfferController(
            IModuleFolderServices sharePointFolderServices,
            IOfferServices offerServices,
            IOfferOrderOverviewService offerOrderOverviewService,
            IDBProcedureRepository dBProcedureRepository,
            IDocumentManagementServices documentManagementServices,
            ICurrencyServices currencyServices,
            IOrderServices orderServices,

            IAuthServices authServices,
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration,

            IDBRepository<Offer> offerRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<OfferHistory> offerHistoriesRepository,
            IDBRepository<OfferBuilding> offerBuildingRepository,
            IDBRepository<OfferEquipment> offerEquipmentsRepository,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository,
            IDBRepository<OfferEarningAndDiscount> offerEarningAndDiscountRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Lead> leadRepository,
            IDBRepository<DAL.Models.Translation> translationRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<OfferAttachmentFile> offerAttachmentFileRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<CommonSetting> settingsRepository,
            IDBRepository<CustomerFixedPricing> customerFixedPricingRepository,
            IDBRepository<OfferHourPricing> offerHoursPricingRepository,
            IDBRepository<OfferOrderOverview> offerOverviewRepository,
            IMailServices mailServices,
            IMapper mapper
            )
        {
            _currencyServices = currencyServices;
            _offerServices = offerServices;
            _dBProcedureRepository = dBProcedureRepository;
            _offerOrderOverviewService = offerOrderOverviewService;
            _sharePointFolderServices = sharePointFolderServices;
            _documentManagementServices = documentManagementServices;
            _orderServices = orderServices;

            _configuration = configuration;
            _authServices = authServices;
            _hostingEnvironment = hostingEnvironment;

            _offerRepository = offerRepository;
            _usersRepository = usersRepository;
            _offerBuildingRepository = offerBuildingRepository;
            _offerEquipmentsRepository = offerEquipmentsRepository;
            _offerHistoriesRepository = offerHistoriesRepository;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _offerEarningAndDiscountRepository = offerEarningAndDiscountRepository;
            _customerRepository = customerRepository;
            _leadRepository = leadRepository;
            _translationRepository = translationRepository;
            _offerAttachmentFileRepository = offerAttachmentFileRepository;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
            _commonSettingRepository = commonSettingRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _settingsRepository = settingsRepository;

            _customerFixedPricingRepository = customerFixedPricingRepository;
            _offerHoursPricingRepository = offerHoursPricingRepository;
            _offerOverviewRepository = offerOverviewRepository;

            _mailServices = mailServices;

            userId = _authServices.GetUserId();
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IEnumerable<Offer>> Get()
        {
            var result = await _offerRepository.GetAll();
            return result.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Offer>> Get(
            int id)
        {
            var obj = await _offerRepository.GetById(id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    obj = await _sharePointFolderServices.SyncOfferFolder(obj);
                    obj = await _offerRepository.Update(obj);
                }
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpGet("get_view/{id}")]
        public async Task<ActionResult<OfferPaginationModel>> GetDetailView(
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<Event> eventsRepository,
            [FromServices] IDBRepository<Contact> contactsRepository,
            [FromServices] IDBRepository<CustomerAddress> customerAddressRepository,
            int id)
        {
            var obj = await _offerRepository.GetById(id);
            if (obj != null)
            {
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    obj = await _sharePointFolderServices.SyncOfferFolder(obj);
                    obj = await _offerRepository.Update(obj);
                }
                var result = JsonConvert.DeserializeObject<OfferPaginationModel>(JsonConvert.SerializeObject(obj));

                if (result.Customer_Id != null && result.Customer_Id > 0)
                {
                    var customerObj = await _customerRepository.GetById(result.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        result.CustomerName = customerObj.Name;
                        result.CustomerEmail = customerObj.Email;
                        result.Customer_Custom_number = customerObj.Custom_Number ?? 0;
                    }
                }

                if (result.Contact_Id != null && result.Contact_Id > 0)
                {
                    var contactObj = await contactsRepository.GetById(result.Contact_Id ?? 0);
                    if (contactObj != null)
                    {
                        result.ContactName = contactObj.FirstName;
                        result.ContactEmail = contactObj.Email;
                    }
                }

                if (result.Created_By != null && result.Created_By > 0)
                {
                    var createdByUser = await _usersRepository.GetById(result.Created_By ?? 0);
                    if (createdByUser != null)
                    {
                        result.CreatedBy_Initial = createdByUser.Initial;
                        result.CreatedBy_Name = createdByUser.Name;
                    }
                }

                if (result.ParentOrderId != null && result.ParentOrderId > 0)
                {
                    var parentOrderObj = await orderRepository.GetById(result.ParentOrderId ?? 0);
                    if (parentOrderObj != null)
                    {
                        result.Parent_OrderName = parentOrderObj.Name;
                        result.Parent_OrderNumber = parentOrderObj.Number ?? 0;
                    }
                }

                if (result.ChildOrderId != null && result.ChildOrderId > 0)
                {
                    var childOrderObj = await orderRepository.GetById(result.ChildOrderId ?? 0);
                    if (childOrderObj != null)
                    {
                        result.Child_OrderName = childOrderObj.Name;
                        result.Child_OrderNumber = childOrderObj.Number ?? 0;
                    }
                }

                if (result.DeviationId != null && result.DeviationId != 0)
                {
                    var deviationObj = await eventsRepository.GetById((int)result.DeviationId);
                    if (deviationObj != null)
                    {
                        result.DeviationNumber = deviationObj.AutoNumber;
                        result.DeviationTitle = deviationObj.Title;
                    }
                }

                if (result.DeliveryAddress != null && result.DeliveryAddress != 0)
                {
                    var addressObj = await customerAddressRepository.GetById((int)result.DeliveryAddress);
                    if (addressObj != null)
                    {
                        result.DeliveryAddress_Address1 = addressObj.Address1;
                        result.DeliveryAddress_Address2 = addressObj.Address2;
                        result.DeliveryAddress_City = addressObj.City;
                        result.DeliveryAddress_Country = addressObj.Country;
                        result.DeliveryAddress_PostCode = addressObj.PostCode;
                    }
                }

                if (result.ProjectAddressId != null && result.ProjectAddressId != 0)
                {
                    var addressObj = await customerAddressRepository.GetById((int)result.ProjectAddressId);
                    if (addressObj != null)
                    {
                        result.ProjectAddress_Address1 = addressObj.Address1;
                        result.ProjectAddress_Address2 = addressObj.Address2;
                        result.ProjectAddress_City = addressObj.City;
                        result.ProjectAddress_Country = addressObj.Country;
                        result.ProjectAddress_PostCode = addressObj.PostCode;
                    }
                }

                if (result.InvoiceTo != null && result.InvoiceTo != 0)
                {
                    var invoiceToObj = await _customerRepository.GetById((int)result.InvoiceTo);
                    if (invoiceToObj != null)
                    {
                        result.InvoiceToName = invoiceToObj.Name;
                        result.InvoiceTo_Custom_Number = invoiceToObj.Custom_Number;
                    }
                }

                result.AttachmentsCount = await _offerAttachmentFileRepository.GetTotalCount(x => x.Offer_Id == id);

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Offer> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OfferPaginationModel>>> PaginateAndFilter(
         [FromServices] IDBProcedureRepository dBProcedureRepository,
         OfferPaginationRequest paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1; // for safety

            PaginationResponse<OfferPaginationModel> orderPaginationResult = new PaginationResponse<OfferPaginationModel>();

            var parameters = await constructOrderPaginationParams(paginationRequest);

            orderPaginationResult.items = await dBProcedureRepository.PaginateOffers(parameters);
            orderPaginationResult.total = orderPaginationResult.items != null && orderPaginationResult.items.Count() > 0 ? (int)orderPaginationResult.items.FirstOrDefault().Total : 0;

            var orderList = orderPaginationResult.items.ToList();
            var currencies = await _currencyRepository.GetAll();
            foreach (var item in orderList)
            {
                var currency = await _currencyListRepository.GetSingle(x => x.Id == item.InvoiceCurrencyId);
                item.Currency = currency != null ? currency.Name : "";

                var exchangeRate = item.InvoiceCurrencyId != null ? _orderServices.GetExchangeRate((int)item.InvoiceCurrencyId, currencies) : 1;
                item.Total_ExVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, (decimal)item.Total_Ex_Vat);
                item.Total_InclVAT_NOK = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, (decimal)item.Total_Incl_Vat);
            }

            var paginateItemsCount = orderPaginationResult.items != null && orderPaginationResult.items.Any() ? orderPaginationResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                orderPaginationResult.HasNextPage = true;

                // to remove the last item from list
                var list = orderPaginationResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                orderPaginationResult.items = list.AsEnumerable();
            }

            return orderPaginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OfferPaginationRequest paginationRequest, bool fromPwa)
        {
            var parameters = await constructOrderPaginationParams(paginationRequest);

            return await dBProcedureRepository.GetPaginateOffersCount(parameters);
        }

        [HttpPost]
        [Route("set_order_as_fixed_price/{id}")]
        public async Task<ActionResult<bool>> SetOrderAsFixedPrice(int id, bool is_fixed_price)
        {
            var orderObj = await _offerRepository.GetById(id);
            if (orderObj != null)
            {
                orderObj.IsFixedPriceOffer = is_fixed_price;
                await _offerRepository.Update(orderObj);

                if (is_fixed_price == true)
                {
                    // mark all the products to be included in the package!
                    var allOrderOverview = await _offerOverviewRepository.GetMultiple(x => x.Offer_Id == id && !(x.IsFixedPriceRow == true) && (x.Invoice_Id == null || x.Invoice_Id == 0));
                    allOrderOverview = allOrderOverview.Where(x => (x.PackageId == null || x.PackageId == 0) && (x.MainPackageId == null || x.MainPackageId == 0));
                    if (allOrderOverview.Any())
                    {
                        foreach (var item in allOrderOverview)
                        {
                            item.AddToFixedPriceRow = true;
                            await _offerOverviewRepository.Update(item);
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("is_fixedprice_order/{id}")]
        public async Task<ActionResult<bool>> IsFixedPriceOrder(int id)
        {
            var orderObj = await _offerRepository.GetById(id);
            if (orderObj != null)
            {
                return orderObj.IsFixedPriceOffer == true;
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("modify_overview_from_checklist/{offerchecklist_id}/{offerId}")]
        public async Task ModifyOrderOverviewFromChecklist([FromServices] IOfferOrderOverviewService orderOverviewServices,
           int offerId,
           int offerchecklist_id,
           List<ChecklistOrderOverviewModel> models)
        {
            await orderOverviewServices.ModifyOrderOverviewRowsFromChecklist(offerId, offerchecklist_id, models);
        }

        [HttpGet]
        [Route("get_offer_equipment_description")]
        public async Task<string> GetOfferEquipmentDescriptionContent(int offer_id, int equipmentId)
        {
            var description = await _offerServices.GetOfferEquipmentDescriptionContent(offer_id, equipmentId);

            return description;
        }

        private async Task<DynamicParameters> constructOrderPaginationParams(OfferPaginationRequest paginationRequest)
        {

            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@customerid", paginationRequest.CustomerId);
            parameters.Add("@leadId", paginationRequest.LeadId ?? 0);
            parameters.Add("@typeId", paginationRequest.TypeId);
            parameters.Add("@servicecontractid", paginationRequest.ServiceContractId ?? 0);
            parameters.Add("@search", searchTerm);
            parameters.Add("@createdOnFrom", paginationRequest.CreatedOnFrom);
            parameters.Add("@createdOnTill", paginationRequest.CreatedOnTill);

            //restrict controlled & invoiced status orders to technician
            var userObj = await _usersRepository.GetById(userId);
            if (paginationRequest.CustomerId == 0 &&
                (paginationRequest.Status == null || paginationRequest.Status.Count == 0)
                && userObj != null && userObj.Role_Id == Constants.USER_ROLE_TECHNICIAN)
            {
                if (paginationRequest.Status == null)
                {
                    paginationRequest.Status = new List<int>();
                }
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_ON_GOING);
                paginationRequest.Status.Add(Constants.CUSTOMER_ORDER_STATUS_COMPLETED);
            }

            string status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);

            string projectLeadIds = string.Empty;
            if (paginationRequest.ProjectLeadIds != null && paginationRequest.ProjectLeadIds.Any())
            {
                projectLeadIds = JsonConvert.SerializeObject(paginationRequest.ProjectLeadIds);
            }
            parameters.Add("@projectLeadIds", projectLeadIds);

            string ourReferenceIds = string.Empty;
            if (paginationRequest.OurReferenceIds != null && paginationRequest.OurReferenceIds.Any())
            {
                ourReferenceIds = JsonConvert.SerializeObject(paginationRequest.OurReferenceIds);
            }
            parameters.Add("@ourreferenceids", ourReferenceIds);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "OfferNameNumber";

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            return parameters;
        }

        [HttpPost]
        public async Task<ActionResult<Offer>> Post(
            [FromServices] IDBRepository<BuildingHourPricing> buildingHourPricingRepo,
            [FromServices] IDBRepository<ServiceContractHourPricing> serviceContractHourPricingRepo,
            [FromServices] IDBRepository<OfferHourPricing> offerHourPricingRepo,
            [FromServices] IDBRepository<Building> buildingRepo,
            [FromServices] IDBRepository<ServiceContract> serviceContractRepo,
            [FromServices] IDBRepository<Event> eventsRepository,
            Offer obj, int equipment_id, int building_id, string from_module)
        {
            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
            if (nokCurrency == null) nokCurrency = new CurrencyList();

            
            var userId = _authServices.GetUserId();
            obj.Updated_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;

            if (obj.Number == null || obj.Number == 0)
            {
                obj.Number = await getNumber();
            }

            var sameNumberedOffer = await _offerRepository.GetSingle(x => x.Number == obj.Number);
            if (sameNumberedOffer != null)
            {
                throw new Exception("Offer med samme nummer eksisterer allerede!");
            }

            if (obj.Customer_Id != null && obj.Customer_Id > 0)
            {
                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                if (customerObj != null)
                {
                    obj.HasFixedPrice = customerObj.HasFixedPrice;
                    obj.IsHourlyBased = customerObj.IsHourlyBased;
                    if (customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                    {
                        obj.InvoiceCurrencyId = customerObj.CurrencyId;
                    }
                    else
                    {
                        obj.InvoiceCurrencyId = nokCurrency.Id;
                    }
                }
            }
            else
            {
                obj.InvoiceCurrencyId = nokCurrency.Id;
            }

            obj = await _sharePointFolderServices.SyncOfferFolder(obj);

            if (obj.Status != null)
            {
                obj.StatusUpdatedOn = DateTime.Now;
            }

            var newObj = await _offerRepository.Add(obj);

            // clone the earnings and discounts from customer
            cloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.Customer_Id);

            //clonse the fixed pricing from customer
            cloneFixedPricingFromCustomerIntoOffer(newObj.Id, newObj.Customer_Id);

            //add history
            await _offerServices.addHistory(newObj, "Created");

            if (equipment_id > 0)
            {
                //add orderequipment relation
                OfferEquipment offerEquipment = new OfferEquipment();
                offerEquipment.Offer_Id = newObj.Id;
                offerEquipment.Equipment_Id = equipment_id;
                await _offerEquipmentsRepository.Add(offerEquipment);

                //include the equipment products to orderoverview
                await _offerOrderOverviewService.AddProductsToOfferFromEquipment(equipment_id, newObj.Id, userId);
            }

            if (from_module == "buildings" && building_id > 0)
            {

                var buildingObj = await buildingRepo.GetById(building_id);
                if (buildingObj != null)
                {
                    //add orderequipment relation
                    OfferBuilding offerBuilding = new OfferBuilding();
                    offerBuilding.Offer_Id = newObj.Id;
                    offerBuilding.Building_Id = building_id;
                    await _offerBuildingRepository.Add(offerBuilding);


                    newObj.HasFixedPrice = buildingObj.HasFixedPrice;
                    newObj.IsHourlyBased = buildingObj.IsHourlyBased;
                    newObj = await _offerRepository.Update(obj);

                    // clone pricing options
                    var buildingHourPricings = await buildingHourPricingRepo.GetMultiple(x => x.BuildingId == building_id);
                    if (buildingHourPricings != null && buildingHourPricings.Any())
                    {
                        var offerHourPricings = new List<OfferHourPricing>();
                        foreach (var buildingHourPricing in buildingHourPricings)
                        {
                            var offerHourPricing = new OfferHourPricing()
                            {
                                OfferId = newObj.Id,
                                Type = buildingHourPricing.Type,
                                ProductId = buildingHourPricing.ProductId,
                                WorkTypeId = buildingHourPricing.WorkTypeId,
                                SalePrice = buildingHourPricing.SalePrice
                            };
                            offerHourPricings.Add(offerHourPricing);
                        }

                        await offerHourPricingRepo.AddMultiple(offerHourPricings);
                    }
                }
            }

            if (from_module == "servicecontracts" || newObj.ServiceContractId > 0)
            {
                var serviceContractObj = await serviceContractRepo.GetById((int)newObj.ServiceContractId);
                if (serviceContractObj != null)
                {
                    newObj.HasFixedPrice = serviceContractObj.HasFixedPrice;
                    newObj.IsHourlyBased = serviceContractObj.IsHourlyBased;
                    newObj.IsFixedPriceOffer = serviceContractObj.FixedPriceAgreement;
                    newObj = await _offerRepository.Update(obj);

                    // clone pricing options
                    var serviceContractHourPricings = await serviceContractHourPricingRepo.GetMultiple(x => x.ServiceContractId == (int)newObj.ServiceContractId);
                    if (serviceContractHourPricings != null && serviceContractHourPricings.Any())
                    {
                        var offerHourPricings = new List<OfferHourPricing>();
                        foreach (var serviceContractHourPricing in serviceContractHourPricings)
                        {
                            var offerHourPricing = new OfferHourPricing()
                            {
                                OfferId = newObj.Id,
                                Type = serviceContractHourPricing.Type,
                                ProductId = serviceContractHourPricing.ProductId,
                                WorkTypeId = serviceContractHourPricing.WorkTypeId,
                                SalePrice = serviceContractHourPricing.SalePrice
                            };
                            offerHourPricings.Add(offerHourPricing);
                        }

                        await offerHourPricingRepo.AddMultiple(offerHourPricings);
                    }
                }
            }

            //set offer reference to deviation
            if (newObj.DeviationId != null && newObj.DeviationId != 0)
            {
                var deviationObj = await eventsRepository.GetById((int)newObj.DeviationId);
                if (deviationObj != null)
                {
                    deviationObj.OfferId = newObj.Id;
                    await eventsRepository.Update(deviationObj);
                }
            }

            return newObj;
        }

        private async Task<int> getNumber()
        {
            int numStarts = 0;

            var allRecords = await _offerRepository.GetAllWithProjection<DTO_OfferSimplifiedModel>();
            if (allRecords != null && allRecords.Any())
            {
                numStarts = (int)allRecords.Max(x => x.Number);
            }

            numStarts += 1;

            return numStarts;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Offer>> Put(int id, Offer obj)
        {
            var allExistingObjs = await _offerRepository.GetAllWithProjection<DTO_OfferSimplifiedModel>();
            if (allExistingObjs.Any(x => x.Id != id && x.Number == obj.Number))
            {
                throw new Exception("Offer med samme nummer eksisterer allerede!");
            }
            var existingObj = await _offerRepository.GetById(id);
            if (obj != null)
            {
                
                int oldCustomerId = existingObj.Customer_Id ?? 0;

                obj.Updated_By = _authServices.GetUserId();
                obj.Updated_On = DateTime.Now;

                var newObj = await _sharePointFolderServices.SyncOfferFolder(obj);

                int oldOfferStatus = existingObj.Status ?? 0;
                int newOfferStatus = newObj.Status ?? 0;
                if (oldOfferStatus != newOfferStatus)
                {
                    newObj.StatusUpdatedOn = DateTime.Now;
                }

                newObj = await _offerRepository.Update(newObj);

                //add history
                await _offerServices.addHistory(newObj);

                if (newObj.Customer_Id != null && newObj.Customer_Id > 0 && oldCustomerId != newObj.Customer_Id)
                {
                    // move the order folder to new customer
                    await _sharePointFolderServices.MoveFolderToCustomerFolder(newObj.Customer_Id ?? 0, newObj.SharePoint_Id, (int)ModuleIdConstants.OFFER);
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_offer_from_order/{order_id}")]
        public async Task<ActionResult<Offer>> CreateFromOrder(
           [FromServices] IOfferServices offerServices,
           [FromBody] CopySubModuleRecordsSelect copySubModuleRecordsSelect,
           int order_id)
        {
            var nextOfferNumber = await getNumber();
            var newObj = await offerServices.CreateOfferFromOrder(order_id, nextOfferNumber, copySubModuleRecordsSelect);

            //add history
            await _offerServices.addHistory(newObj, "Created from order");

            return newObj;
        }

        [HttpGet]
        [Route("get_equipment_related/{equipment_id}")]
        public async Task<IEnumerable<OfferPaginationModel>> GetEquipmentRelated(
            [FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
            [FromServices] IDBRepository<OfferType> offerTypeRepository,
            [FromServices] IDBRepository<OfferStatusList> offerStatusListRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            int equipment_id)
        {
            List<OfferPaginationModel> result = new List<OfferPaginationModel>();
            var offerEquipments = await offerEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var offerIds = offerEquipments.Select(x => x.Offer_Id);
            var offers = await _offerRepository.GetMultiple(x => offerIds.Contains(x.Id));

            if (offers != null && offers.Any())
            {
                var offerTypes = await offerTypeRepository.GetAll();
                var offerStatusList = await offerStatusListRepository.GetAll();
                var offerCustomerIds = offers.Select(x => x.Customer_Id ?? 0).ToList();
                var customers = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => offerCustomerIds.Contains(x.Id));

                foreach (var item in offers)
                {
                    OfferPaginationModel model = new OfferPaginationModel();
                    model.Id = item.Id;
                    model.Name = item.Name;
                    model.Number = item.Number;
                    model.Status = item.Status;
                    model.Description = item.Description;
                    model.StartDate = item.StartDate;
                    model.SharePoint_Id = item.SharePoint_Id;
                    model.Customer_Id = item.Customer_Id;
                    model.Type = item.Type;

                    var typeObj = offerTypes.FirstOrDefault(x => x.Id == item.Type);
                    model.Type_Name = typeObj != null ? typeObj.Name : string.Empty;

                    var statusObj = offerStatusList.FirstOrDefault(x => x.Status == item.Status);
                    model.Status_Name = statusObj != null ? statusObj.Name : string.Empty;

                    var customerObj = customers.FirstOrDefault(x => x.Id == item.Customer_Id);
                    if (customerObj != null)
                    {
                        model.CustomerName = customerObj.Name;
                    }
                    result.Add(model);
                }
            }
            return result;
        }

        [HttpPost]
        [Route("copy_offers")]
        public async Task<ActionResult<bool>> CopyOffers(
            [FromServices] IOfferServices offerServices,
            [FromBody] CopyOfferModel model)
        {
            if (model.Ids != null && model.Ids.Any())
            {
                await offerServices.CopyOffers(model);
            }
            return true;
        }

        [HttpGet]
        [Route("get_offer_in_detail/{id}")]
        public async Task<ActionResult<OfferDetailViewModel>> GetOfferDetail(
            [FromServices] IDBRepository<Customer> customersRepository,
            [FromServices] IDBRepository<Lead> leadsRepository,
            [FromServices] IDBRepository<Contact> contactsRepository,
            [FromServices] IDBRepository<LeadContact> leadContactsRepository,
            [FromServices] IDBRepository<CustomerAddress> customersAddressRepository,
            [FromServices] IDBRepository<LeadAddress> leadsAddressRepository,
            [FromServices] IDBRepository<CommonSetting> commonSettingRepository,
            [FromServices] IDBRepository<Project> projectRepository,
            [FromServices] IDBRepository<Shipment> shipmentRepository,
            [FromServices] IDBRepository<DeliveryTerm> deliveryTermRepository,
            int id
            )
        {
            OfferDetailViewModel viewModel = new OfferDetailViewModel();

            var offer = await _offerRepository.GetById(id);
            if (offer == null)
            {
                return NotFound();
            }

            viewModel.Offer = offer;

            //get the orderoverview from proc
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@Offer_Id", id);
            viewModel.OfferOverviews = await _dBProcedureRepository.GetOfferOverviewView(dynamicParameters);

            viewModel.CurrencyName = viewModel.OfferOverviews != null && viewModel.OfferOverviews.Any() ? viewModel.OfferOverviews.FirstOrDefault().CurrencyName : " ";
            if (string.IsNullOrEmpty(viewModel.CurrencyName)) viewModel.CurrencyName = " ";

            viewModel.ProjectLeadName = viewModel.OfferOverviews != null && viewModel.OfferOverviews.Any() ? viewModel.OfferOverviews.FirstOrDefault().ProjectLeadName : " ";
            if (string.IsNullOrEmpty(viewModel.ProjectLeadName)) viewModel.ProjectLeadName = " ";

            if (offer.Customer_Id != null)
            {
                viewModel.Customer = await customersRepository.GetById(offer.Customer_Id ?? 0);
                if (viewModel.Customer != null)
                {
                    viewModel.CustomerAddress = await customersAddressRepository.GetSingle(x => x.Id == offer.DeliveryAddress);
                    if (viewModel.CustomerAddress == null)
                    {
                        viewModel.CustomerAddress = await customersAddressRepository.GetSingle(x => x.Customer_Id == viewModel.Customer.Id && x.IsDefault != null && (bool)x.IsDefault);
                        if (viewModel.CustomerAddress == null)
                        {
                            viewModel.CustomerAddress = await customersAddressRepository.GetSingle(x => x.Customer_Id == viewModel.Customer.Id);
                        }
                    }
                }
            }

            if (offer.InvoiceTo != null)
            {
                viewModel.InvoiceToCustomer = await customersRepository.GetById(offer.InvoiceTo ?? 0);
                if (viewModel.InvoiceToCustomer != null)
                {
                    viewModel.InvoiceToAddress = await customersAddressRepository.GetSingle(x => x.Customer_Id == viewModel.Customer.Id && x.Type == Constants.CUSTOMER_INVOICE_ADDRESS);
                    if (viewModel.InvoiceToAddress == null)
                    {
                        viewModel.InvoiceToAddress = await customersAddressRepository.GetSingle(x => x.Customer_Id == viewModel.Customer.Id && x.IsDefault != null && (bool)x.IsDefault);
                        if (viewModel.InvoiceToAddress == null)
                        {
                            viewModel.InvoiceToAddress = await customersAddressRepository.GetSingle(x => x.Customer_Id == viewModel.Customer.Id);
                        }
                    }
                }
            }

            if (offer.ShipmentId != null)
            {
                var shipmentObj = await shipmentRepository.GetById(offer.ShipmentId ?? 0);
                if (shipmentObj != null)
                {
                    viewModel.ShipmentMethodName = shipmentObj.Name ?? string.Empty;
                }
            }
            if (string.IsNullOrEmpty(viewModel.ShipmentMethodName))
            {
                viewModel.ShipmentMethodName = " ";
            }

            if (offer.DeliveryTerms_Id != null)
            {
                var deliveryTermObj = await deliveryTermRepository.GetById(offer.DeliveryTerms_Id ?? 0);
                if (deliveryTermObj != null)
                {
                    viewModel.DeliveryTermName = deliveryTermObj.Name ?? string.Empty;
                }
            }
            if (string.IsNullOrEmpty(viewModel.DeliveryTermName))
            {
                viewModel.DeliveryTermName = " ";
            }

            if (offer.LeadId != null)
            {
                viewModel.Lead = await leadsRepository.GetById(offer.LeadId ?? 0);
                if (viewModel.Lead != null)
                {
                    viewModel.LeadAddress = await leadsAddressRepository.GetSingle(x => x.Id == offer.DeliveryAddress);
                    if (viewModel.LeadAddress == null)
                    {
                        viewModel.LeadAddress = await leadsAddressRepository.GetSingle(x => x.Lead_Id == viewModel.Lead.Id && x.IsDefault != null && (bool)x.IsDefault);
                        if (viewModel.LeadAddress == null)
                        {
                            viewModel.LeadAddress = await leadsAddressRepository.GetSingle(x => x.Lead_Id == viewModel.Lead.Id);
                        }
                    }
                }
            }

            if (offer.ProjectAddressId != null && offer.ProjectAddressId != 0)
            {
                viewModel.ProjectAddress = await customersAddressRepository.GetById((int)offer.ProjectAddressId);
            }

            if (offer.Contact_Id != null)
            {
                if (offer.LeadId != null && offer.LeadId > 0)
                {
                    viewModel.LeadContact = await leadContactsRepository.GetById(offer.Contact_Id ?? 0);
                }
                else
                {
                    viewModel.Contact = await contactsRepository.GetById(offer.Contact_Id ?? 0);
                }
            }
            if (offer.Our_Reference != null)
            {
                viewModel.Our_Reference_User = await _usersRepository.GetById(offer.Our_Reference ?? 0);
            }
            if (offer.Project_Id != null)
            {
                viewModel.Project = await projectRepository.GetById(offer.Project_Id ?? 0);
            }

            if (offer.ProjectLead_Id != null)
            {
                viewModel.ProjectLeader = await _usersRepository.GetById(offer.ProjectLead_Id ?? 0);
            }
            viewModel.CommonSetting = await commonSettingRepository.GetSingle(x => x.Id != 0);
            return viewModel;
        }
        [HttpGet]
        [Route("get_related_equipment_description/{id}")]
        public async Task<ActionResult<string>> EquipmentDescription([FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
             [FromServices] IDBRepository<Equipment> equipmentRepository,
            int id)
        {
            var offerEquipmentObj = await offerEquipmentRepository.GetSingle(x => x.Offer_Id == id);
            var equipmentDescription = string.Empty;
            if (offerEquipmentObj != null)
            {
                var equipmentObj = await equipmentRepository.GetSingle(x => x.Id == offerEquipmentObj.Equipment_Id);
                if (equipmentObj != null)
                {
                    equipmentDescription = equipmentObj.Description;
                }
            }
            return equipmentDescription;
        }
        [HttpGet]
        [Route("get_overview_products_description/{id}")]
        public async Task<ActionResult<string>> OverviewProductsDescription([FromServices] IDBRepository<OfferOrderOverview> offerOrderOverviewRepository,
            [FromServices] IDBRepository<Product> productRepository,
           int id)
        {
            var offerProducts = await offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == id);
            var description = String.Empty;
            if (offerProducts.Any())
            {
                offerProducts = offerProducts.OrderBy(x => x.Order_Index).ToList();

                var productIds = offerProducts.Select(x => x.Product_Id).ToArray();
                var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products.Any())
                {
                    foreach (var offerProduct in offerProducts)
                    {
                        var productObj = products.FirstOrDefault(x => x.Id == offerProduct.Product_Id);
                        if (productObj != null && !string.IsNullOrEmpty(productObj.StandardOfferText))
                        {
                            description += productObj.StandardOfferText;
                        }
                    }
                }
            }
            return description;
        }

        [HttpGet]
        [Route("get_overview_products_description_with_page_break/{id}")]
        public async Task<ActionResult<string>> OverviewProductsDescriptionWithPageBreak([FromServices] IDBRepository<OfferOrderOverview> offerOrderOverviewRepository,
            [FromServices] IDBRepository<Product> productRepository,
           int id)
        {
            var offerProducts = await offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == id);
            var description = String.Empty;
            if (offerProducts.Any())
            {
                offerProducts = offerProducts.OrderBy(x => x.Order_Index).ToList();

                var productIds = offerProducts.Select(x => x.Product_Id).ToArray();
                var products = await productRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products.Any())
                {
                    foreach (var offerProduct in offerProducts)
                    {
                        var productObj = products.FirstOrDefault(x => x.Id == offerProduct.Product_Id);
                        if (productObj != null && !string.IsNullOrEmpty(productObj.StandardOfferText))
                        {
                            description += productObj.StandardOfferText + "<div class=\"page-break\" style=\"page-break-after:always;\"><span style=\"display:none;\">&nbsp;</span></div>";
                        }
                    }
                }
            }
            return description;
        }

        [HttpPost]
        [Route("send_the_offer")]
        public async Task<ActionResult<bool>> SendTheOffer(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,//need to change this
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository,
            [FromServices] IDBRepository<SystemConfiguration> systemConfigurationRepository,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IMailHistoryTrackingServices mailHistoryTrackingServices,
            OfferSendModel model)
        {
            var obj = await _offerRepository.GetById(model.OfferId);
            if (obj != null)
            {
                //implement the logic to send the offer pdf mail
                OfferOpenApiLink offerOpenApiLink = new OfferOpenApiLink();
                var tenantObj = await tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
                if (tenantObj == null)
                {
                    throw new Exception("Critital: No tenant is found! Please contact support.");
                }
                offerOpenApiLink.TenantId = tenantObj.Id;
                offerOpenApiLink.OfferId = obj.Id;
                offerOpenApiLink.SentAt = DateTime.Now;

                string linkAsStr = JsonConvert.SerializeObject(offerOpenApiLink);
                string linkAsBase64Str = CommonHelper.Base64Encode(linkAsStr);

                //generate the pdf
                string offerNumber = string.Empty;
                if (obj.Number != null)
                {
                    offerNumber = obj.Number.ToString();
                }

                var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
                if (commonSetting == null)
                {
                    commonSetting = new CommonSetting();
                }

                string pdfPath = await GeneratePdfWithContent(obj, model.HtmlContent);

                string customerName = string.Empty;
                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                if (customerObj != null)
                {
                    customerName = customerObj.Name;
                }

                string webUrl = _configuration["WebUrl"];

                var mailBodyFilePath = Path.Combine(_hostingEnvironment.WebRootPath, "MailTemplates", "OfferMailBody.txt");
                var bodyContent = System.IO.File.ReadAllText(mailBodyFilePath);
                bodyContent = bodyContent.Replace("{{customer_name}}", customerName);
                var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig == null)
                {
                    systemConfig = new SystemConfiguration();
                }
                string systemLogo = _configuration["WebAPIUrl"] + systemConfig.Logo;
                bodyContent = bodyContent.Replace("{{system_logo}}", systemLogo);
                bodyContent = bodyContent.Replace("{{system_name}}", commonSetting.PartyName);

                var statusActionLink = webUrl + "offermail_status?state={0}&" + $"token={linkAsBase64Str}";


                bodyContent = bodyContent.Replace("{accept_link}", String.Format(statusActionLink, "accepted"));
                bodyContent = bodyContent.Replace("{decline_link}", String.Format(statusActionLink, "declined"));
                bodyContent = bodyContent.Replace("{contact_me_link}", String.Format(statusActionLink, "contact_me"));

                if (model.ForApproval)
                {
                    bodyContent = bodyContent.Replace("{approval_btn_visibility}", "block");
                }
                else
                {
                    bodyContent = bodyContent.Replace("{approval_btn_visibility}", "none");
                }

                string subject = $"Vedlagt tilbud fra  {commonSetting.PartyName}";
                if (!string.IsNullOrEmpty(model.Subject))
                {
                    subject = model.Subject;
                }

                bodyContent = bodyContent.Replace("{body_content}", model.Body);

                var attachments = new List<AttachmentModel>();
                AttachmentModel attachmentModel = new AttachmentModel() { OriginalFileName = Path.GetFileName(pdfPath), PhysicalPath = pdfPath };
                attachments.Add(attachmentModel);

                var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                attachments.AddRange(await _documentManagementServices.GetModuleAttachmentFiles((int)ModuleIdConstants.OFFER, model.OfferId));

                var fromUser = model.FromMailAddress;
                if (string.IsNullOrEmpty(fromUser))
                {
                    fromUser = smtpConfiguration.From;
                }

                string mailId = await _mailServices.SendMail(smtpConfiguration, fromUser, model.To, null, null, subject, bodyContent, attachments, true);

                obj.Status = Constants.OFFER_STATE_SENT;

                if (model.ForApproval)
                {
                    obj.IsUserActionSubmitted = null;
                }

                // upload to dms
                await uploadOfferConfirmationOnDMS(obj, pdfPath);

                await _offerRepository.Update(obj);
                //add history
                string receipents = model.To != null ? JsonConvert.SerializeObject(model.To) : null;
                await _offerServices.addHistory(obj, "Sent", receipents, mailId);

                //add mail history tracking
                await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.OFFER, obj.Id, fromUser, model.To, null, null, subject, bodyContent, mailId, 0);

                return true;
            }
            else
            {
                return NotFound();
            }
        }
        
        [HttpPost]
        [Route("get_offer_preview/{id}")]
        public async Task<ActionResult<InvoicePreviewModal>> GetInvoicePreview([FromServices] IAuthServices authServices,
                                                                               [FromBody] HtmlContentModel htmlContent, int id)
        {
            var offerObj = await _offerRepository.GetById(id);
            if (offerObj == null)
            {
                return NotFound();
            }
            string fileName = $"Tilbud{(offerObj.Number != null ? ("_" + offerObj.Number) : string.Empty)}_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";

            string pdfPath = await GeneratePdfWithContent(offerObj, htmlContent.Content);

            var domain = authServices.GetDomain();
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}OfferPreview/{authServices.GetDomain()}/";

            // Delete 2 days before created files
            CommonHelper.DeleteTempFiles(invoidePdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

            if (!Directory.Exists(invoidePdfpreviewFilePath))
            {
                Directory.CreateDirectory(invoidePdfpreviewFilePath);
            }
            invoidePdfpreviewFilePath = invoidePdfpreviewFilePath + fileName;

            if (System.IO.File.Exists(invoidePdfpreviewFilePath))
            {
                System.IO.File.Delete(invoidePdfpreviewFilePath);
            }

            System.IO.File.Copy(pdfPath, invoidePdfpreviewFilePath, true);
            InvoicePreviewModal invoicePreviewModal = new InvoicePreviewModal();
            invoicePreviewModal.Domain = domain;
            invoicePreviewModal.FileName = Path.GetFileName(invoidePdfpreviewFilePath);
            return invoicePreviewModal;
        }

        [HttpDelete]
        [Route("delete_offer_preview/{filename}")]
        public ActionResult<bool> DeleteInvoicePreview(string filename,
            [FromServices] IAuthServices authServices)
        {
            var invoidePdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}OfferPreview/{authServices.GetDomain()}/";
            if (!Directory.Exists(invoidePdfpreviewFilePath)) return true;
            invoidePdfpreviewFilePath = invoidePdfpreviewFilePath + filename;
            if (System.IO.File.Exists(invoidePdfpreviewFilePath))
            {
                System.IO.File.Delete(invoidePdfpreviewFilePath);
            }
            return true;
        }

        [HttpPost]
        [Route("generate_pdf/{id}")]
        public async Task<ActionResult<string>> GeneratePdf([FromBody] HtmlContentModel htmlContent, int id)
        {
            var offerObj = await _offerRepository.GetById(id);

            if (offerObj == null)
            {
                return NotFound();
            }
            else
            {
                //need to upload the file to sharepoint/azure
                var filePath = await GeneratePdfWithContent(offerObj, htmlContent.Content);

                await uploadOfferConfirmationOnDMS(offerObj, filePath);

                return Path.GetFileName(filePath);
            }
        }

        private async Task uploadOfferConfirmationOnDMS(Offer offer, string pdfPath)
        {
            string sharePointOrAzurePath = offer.SharePoint_Id;
            if (string.IsNullOrEmpty(sharePointOrAzurePath) && !string.IsNullOrEmpty(offer.AzureSharePath))
            {
                sharePointOrAzurePath = offer.AzureSharePath;
            }
            if (!string.IsNullOrEmpty(sharePointOrAzurePath))
            {
                await _documentManagementServices.UploadFile(sharePointOrAzurePath, pdfPath, new Dictionary<string, object>());
            }
        }

        [HttpPost]
        [Route("generate_report")]
        public async Task<IEnumerable<ReportResultOffer>> GetReports(
            ReportsOfferRequestModel request)
        {
            return await FilterOffersForReport(request);
        }

        private async Task<IEnumerable<ReportResultOffer>> FilterOffersForReport(ReportsOfferRequestModel request)
        {
            var parameters = ConstructReportParameter(request);

            IEnumerable<ReportResultOffer> resultOffers = await _dBProcedureRepository.GetOffersWithFilters(parameters);
            return resultOffers;
        }

        [HttpPost]
        [Route("generate_xlsx")]
        public async Task<ActionResult<string>> GenerateXlsxReport(
            [FromServices] IDBRepository<OfferStatusList> offerStatusListRepository,
            ReportsOfferRequestModel filter)
        {
            if (filter.ReportType == 2)
            {
                var offerStatuses = await offerStatusListRepository.GetAll();
                var offerPerProdctReportViewModels = await GetProductListOfferReportPerProduct(filter, offerStatuses);
                return Path.GetFileName(await _offerServices.GenerateExcelReportPerProduct("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", offerPerProdctReportViewModels, filter));
            }
            else
            {
                var results = await FilterOffersForReport(filter);
                return Path.GetFileName(await _offerServices.GenerateReportExcel("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, filter.Columns));
            }
        }

        [HttpPost]
        [Route("generate_report_per_product")]
        public async Task<List<OfferPerProdctReportViewModel>> GetOfferReportPerProduct(
            [FromServices] IDBRepository<OfferStatusList> offerStatusListRepository,
            ReportsOfferRequestModel request)
        {
            var offerStatuses = await offerStatusListRepository.GetAll();
            var offerPerProdctReportViewModels = await GetProductListOfferReportPerProduct(request, offerStatuses);
            return offerPerProdctReportViewModels;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IDBRepository<OfferStatusList> offerStatusListRepository,
            [FromServices] IMailHistoryTrackingServices mailHistoryTrackingServices,
            ShareOfferReportModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            var fileName = "Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            var fileTitle = $"{_configuration["SystemName"]} Rapport";

            var pdfPath = string.Empty;

            if (shareReportModel.FileSendType == 1)//pdf only
            {
                pdfPath = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, false, fileName, fileTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfPath);
                attachment.PhysicalPath = pdfPath;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                string xlsxFile = string.Empty;
                if (shareReportModel.ReportType == 2)
                {
                    var offerStatuses = await offerStatusListRepository.GetAll();
                    var results = await GetProductListOfferReportPerProduct(shareReportModel, offerStatuses);
                    await _offerServices.GenerateExcelReportPerProduct("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel);
                }
                else
                {
                    var results = await FilterOffersForReport(shareReportModel);
                    await _offerServices.GenerateReportExcel("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel.Columns);
                }
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                pdfPath = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, false, fileName, fileTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfPath);
                attachment.PhysicalPath = pdfPath;
                attachments.Add(attachment);

                string xlsxFile = string.Empty;
                if (shareReportModel.ReportType == 2)
                {
                    var offerStatuses = await offerStatusListRepository.GetAll();
                    var results = await GetProductListOfferReportPerProduct(shareReportModel, offerStatuses);
                    xlsxFile = await _offerServices.GenerateExcelReportPerProduct("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel);
                }
                else
                {
                    var results = await FilterOffersForReport(shareReportModel);
                    xlsxFile = await _offerServices.GenerateReportExcel("Rapport_Tilbud_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx", results, shareReportModel.Columns);
                }
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            Offer offerObj = null;
            if (System.IO.File.Exists(pdfPath) && (shareReportModel.OfferId != null && shareReportModel.OfferId > 0))
            {
                offerObj = await _offerRepository.GetById(shareReportModel.OfferId ?? 0);

                await uploadOfferConfirmationOnDMS(offerObj, pdfPath);
            }

            if(offerObj == null)
            {
                offerObj = new Offer();
            }

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Tilbud rapport";
            var mailId = await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments, true);


            //add history
            string receipents = shareReportModel.To != null ? JsonConvert.SerializeObject(shareReportModel.To) : null;
            await _offerServices.addHistory(offerObj, "SentConfirmation", receipents, mailId);

            //add mail history tracking
            await mailHistoryTrackingServices.LogTracking((int)ModuleIdConstants.OFFER, offerObj.Id, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, mailId, 0);


            return true;
        }

        [HttpGet]
        [Route("get_attachments")]
        public async Task<List<ModuleAttachments>> GetOfferAttachments(int offerId)
        {
            List<ModuleAttachments> offerAttachments = new List<ModuleAttachments>();
            var _datas = await _offerAttachmentFileRepository.GetMultiple(x => x.Offer_Id == offerId);
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                offerAttachments.Add(new ModuleAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = item.Position ?? 0
                });
            }
            return offerAttachments;
        }

        [HttpPost]
        [Route("save_attachments")]
        public async Task<ActionResult<bool>> InvoiceAttachmentsFiles(ModuleAttachmentsRequest request)
        {
            try
            {
                if (request.Attachments != null)
                {
                    await SaveInvoiceAttachments(request.Attachments, request.RecordId);
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        [HttpGet]
        [Route("get_building_related/{building_id}")]
        public async Task<IEnumerable<OfferPaginationModel>> GetBuildingRelated(
           [FromServices] IDBRepository<OfferBuilding> offerBuildingRepository,
           [FromServices] IDBRepository<OfferType> offerTypeRepository,
           [FromServices] IDBRepository<OfferStatusList> offerStatusListRepository,
           [FromServices] IDBRepository<Customer> customerRepository,
           int building_id)
        {
            List<OfferPaginationModel> result = new List<OfferPaginationModel>();
            var offerBuildings = await offerBuildingRepository.GetMultiple(x => x.Building_Id == building_id);
            var offerIds = offerBuildings.Select(x => x.Offer_Id);
            var offers = await _offerRepository.GetMultiple(x => offerIds.Contains(x.Id));

            if (offers != null && offers.Any())
            {
                var offerTypes = await offerTypeRepository.GetAll();
                var offerStatusList = await offerStatusListRepository.GetAll();
                var offerCustomerIds = offers.Select(x => x.Customer_Id ?? 0).ToList();
                var customers = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => offerCustomerIds.Contains(x.Id));

                foreach (var item in offers)
                {
                    OfferPaginationModel model = new OfferPaginationModel();
                    model.Id = item.Id;
                    model.Name = item.Name;
                    model.Number = item.Number;
                    model.Status = item.Status;
                    model.Description = item.Description;
                    model.StartDate = item.StartDate;
                    model.SharePoint_Id = item.SharePoint_Id;
                    model.Customer_Id = item.Customer_Id;
                    model.Type = item.Type;

                    var typeObj = offerTypes.FirstOrDefault(x => x.Id == item.Type);
                    model.Type_Name = typeObj != null ? typeObj.Name : string.Empty;

                    var statusObj = offerStatusList.FirstOrDefault(x => x.Status == item.Status);
                    model.Status_Name = statusObj != null ? statusObj.Name : string.Empty;

                    var customerObj = customers.FirstOrDefault(x => x.Id == item.Customer_Id);
                    if (customerObj != null)
                    {
                        model.CustomerName = customerObj.Name;
                    }
                    result.Add(model);
                }
            }
            return result;
        }

        private async Task SaveInvoiceAttachments(List<ModuleAttachments> invoiceAttachments, int offerId)
        {
            await _offerAttachmentFileRepository.DeleteMultiple(x => x.Offer_Id == offerId);
            int _position = 0;
            foreach (var item in invoiceAttachments)
            {
                await _offerAttachmentFileRepository.Add(new OfferAttachmentFile
                {
                    FileName = item.FileName,
                    FilePath = item.FileId, // sharepoint - sharepoit id, azure - file path
                    Offer_Id = offerId,
                    Position = _position,
                    Storage_Types = 0,//share point ,1 local,2 aws or etc
                });
                _position = _position + 1;
            }
        }

        private string GeneratePdfReport(string content, string fileName, string headerString = "", string footerHtml = "")//, CommonSetting commonSetting
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = headerString,
                PageFooterHtml = footerHtml
            });

            return filePath;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _offerRepository.GetById(id);
            if (obj != null)
            {
                return await _offerRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _offerRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet]
        [Route("get_view/{order_id}/{invoicedFilter}")]
        public async Task<IEnumerable<OfferOrderOverviewViewModel>> GetView(
         int offer_Id, int invoicedFilter)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Offer_Id", offer_Id);
            var _list = await _dBProcedureRepository.GetOfferOverviewView(parameters, true);
            if (_list != null)
            {
                if (invoicedFilter == 1)//Invoiced
                {
                    return _list.Where(x => x.Invoiced != null);
                }
                else if (invoicedFilter == 2)//Not Invoiced
                {
                    return _list.Where(x => x.Invoiced == null);
                }
            }
            return _list;
        }

        [HttpPost]
        [Route("send_sms_to_customers")]
        public async Task<ActionResult<bool>> SendSmsToEquipmentCustomers(
            [FromServices] IDBRepository<Customer> customerRepo,
            [FromServices] ISmsServices smsServices,
            [FromServices] IDefaultMailContentServices defaultMailContentServices,
            EquipmentCustomerSendSmsModel model)
        {
            if (model.ids != null && model.ids.Any())
            {
                var objs = await _offerRepository.GetMultiple(x => model.ids.Contains(x.Id));
                if (objs != null && objs.Any())
                {
                    var customerIds = objs.Select(x => x.Customer_Id);
                    var allCustomers = await customerRepo.GetMultiple(x => customerIds.Contains(x.Id));
                    var smsList = new List<SmsSendModel>();
                    foreach (var obj in objs)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Phone))
                        {
                            var dialCode = string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode;
                            var smsModel = new SmsSendModel();
                            smsModel.PhoneNumbers = new List<string>() { $"{dialCode}{customerObj.Phone}" };
                            smsModel.ModuleId = (int)ModuleIdConstants.CUSTOMER;
                            smsModel.RecordId = customerObj.Id;
                            smsModel.ScheduleType = model.ScheduleType;
                            smsModel.SendAfterHours = model.SendAfterHours;
                            smsModel.SendAtSpecificTime = model.SendAtSpecificTime;
                            smsModel.SmsContent = await defaultMailContentServices.ReplacePlaceHoldersValues(model.Body, (int)ModuleIdConstants.ORDER, obj.Id);
                            smsModel.ModuleRecordId = obj.Id;
                            smsList.Add(smsModel);
                        }
                    }

                    if (smsList.Any())
                    {
                        await smsServices.SendMessage(smsList);
                        foreach (var sms in smsList)
                        {
                            var offerObj = await _offerRepository.GetSingle(x => x.Id == sms.ModuleRecordId);
                            if (offerObj != null)
                            {
                                string receipents = sms.PhoneNumbers != null ? JsonConvert.SerializeObject(sms.PhoneNumbers) : null;
                                await _offerServices.addHistory(offerObj, "Followup Sms Sent", receipents, null, true, model.SmsTemplateId, Constants.OFFER_HISTORY_TYPE_SMS);
                            }
                        }
                    }
                }
            }
            return true;
        }

        private async void cloneEarningAndDiscountsFromCustomer(int offerId, int? customerId)
        {
            if (customerId > 0)
            {
                var customerEarningAndDiscounts = await _customerEarningAndDiscountRepository.GetMultiple(x => x.CustomerId == customerId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var offerEarningAndDiscounts = new List<OfferEarningAndDiscount>();
                    foreach (var item in customerEarningAndDiscounts)
                    {
                        var offerEarningAndDiscount = _mapper.Map<OfferEarningAndDiscount>(item);
                        offerEarningAndDiscount.Id = 0;
                        offerEarningAndDiscount.OfferId = offerId;
                        offerEarningAndDiscounts.Add(offerEarningAndDiscount);
                    }
                    await _offerEarningAndDiscountRepository.AddMultiple(offerEarningAndDiscounts);
                }
            }
        }

        private async void cloneFixedPricingFromCustomerIntoOffer(int offerId, int? customerId)
        {
            if (customerId > 0)
            {
                var customerFixedPricings = await _customerFixedPricingRepository.GetMultiple(x => x.CustomerId == customerId);
                if (customerFixedPricings != null && customerFixedPricings.Any())
                {
                    var offerFixedPricings = new List<OfferHourPricing>();
                    foreach (var offerHourPricing in customerFixedPricings)
                    {
                        var offerFixedPricing = new OfferHourPricing()
                        {
                            OfferId = offerId,
                            Type = offerHourPricing.Type,
                            ProductId = offerHourPricing.ProductId,
                            WorkTypeId = offerHourPricing.WorkTypeId,
                            SalePrice = offerHourPricing.SalePrice
                        };
                        offerFixedPricings.Add(offerFixedPricing);
                    }

                    await _offerHoursPricingRepository.AddMultiple(offerFixedPricings);
                }
            }
        }

        private DynamicParameters ConstructReportParameter(ReportsOfferRequestModel request)
        {
            DynamicParameters parameters = new DynamicParameters();

            string customerIds = string.Empty;
            if (request.Customers != null && request.Customers.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(request.Customers);
            }
            parameters.Add("@customerIds", customerIds);

            var createdByIds = string.Empty;
            if (request.CreadtedByIds != null && request.CreadtedByIds.Count > 0)
            {
                createdByIds = JsonConvert.SerializeObject(request.CreadtedByIds);
            }
            parameters.Add("@createdByIds", createdByIds);

            var status = string.Empty;
            if (request.Status != null && request.Status.Count > 0)
            {
                status = JsonConvert.SerializeObject(request.Status);
            }
            parameters.Add("@status", status);

            parameters.Add("@projectLeadId", request.ProjectLeadId ?? 0);
            parameters.Add("@typeId", request.Type_Id ?? 0);

            parameters.Add("@createdAtFrom", request.CreatedFrom != null ? CommonHelper.GetSQLDateTime((DateTime)request.CreatedFrom) : "1950-01-01 00:00:00");
            parameters.Add("@createdAtTill", request.CreatedTo != null ? CommonHelper.GetSQLDateTime((DateTime)request.CreatedTo) : "9999-01-01 00:00:00");
            return parameters;
        }

        private async Task<List<OfferPerProdctReportViewModel>> GetProductListOfferReportPerProduct(ReportsOfferRequestModel request, IEnumerable<OfferStatusList> offerStatuses)
        {
            var parameters = ConstructReportParameter(request);
            List<OfferPerProdctReportViewModel> offerPerProdctReportViewModels = new List<OfferPerProdctReportViewModel>();
            IEnumerable<OfferPerProduct> listOfproducts = await _dBProcedureRepository.GetOfferReportPerProduct(parameters);

            if (listOfproducts != null && listOfproducts.Count() > 0)
            {
                var offerStatusIds = offerStatuses.Select(x => x.Id).ToList();


                offerPerProdctReportViewModels = listOfproducts
                .GroupBy(p => new { p.Product_Id, p.Description })
                .Select(group => new OfferPerProdctReportViewModel
                {
                    Product_Id = group.Key.Product_Id,
                    Number = group.FirstOrDefault().Number,
                    Description = group.Key.Description,
                    PriceTotalSum = group.Sum(p => p.Price),
                    TotalByStatus = group.GroupBy(p => p.StatusId)
                                        .ToDictionary(
                                            g => g.Key,
                                            g => new PriceAndPercentage
                                            {
                                                Price = g.Sum(p => p.Price),
                                                Percentage = group.Sum(p => p.Price) != 0
                                                    ? Math.Round((g.Sum(p => p.Price) / group.Sum(p => p.Price)) * 100, 2, MidpointRounding.AwayFromZero)
                                                    : 0
                                            })
                })
                .ToList();
            }
            return offerPerProdctReportViewModels;
        }
        private async Task<string> GeneratePdfWithContent(Offer obj, string htmlContent)
        {
            var lang = _authServices.GetSystemLang();

            if (obj != null && obj.Customer_Id > 0)
            {
                var customerbj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                if (customerbj != null && !string.IsNullOrEmpty(customerbj.Language))
                {
                    lang = customerbj.Language;
                }
            }


            var translations = await _translationRepository.GetAll();

            string offerNumber = string.Empty;
            if (obj.Number != null)
            {
                offerNumber = obj.Number.ToString();
            }

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            /*Adding Terms content header part*/

            string offerTemplateHeaderFileName = "offerHeader.txt";
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
            {
                offerTemplateHeaderFileName = "offerHeader_scanlift.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
                offerTemplateHeaderFileName = "offerHeader_Andheim.txt";
            }
            else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 9)
            {
                offerTemplateHeaderFileName = "offerHeader_Ejwiig.txt";
            }
            var headerTemplatepath = _hostingEnvironment.WebRootPath + "/HeaderTemplates/" + offerTemplateHeaderFileName;
            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }
            if (!string.IsNullOrEmpty(headerString))
            {
                string label = string.Empty;
                string customerName = string.Empty;
                string customerOrLead = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);

                if (obj.LeadId != null && obj.LeadId > 0)
                {
                    var leadObj = await _leadRepository.GetById(obj.LeadId ?? 0);
                    if (leadObj != null)
                    {
                        customerName = leadObj.Name;
                    }
                    customerOrLead = TranslationHelper.GetTextByTranslationKey("message.common.lead", lang, translations);
                }
                else
                {
                    var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        customerName = customerObj.Name;
                    }
                    customerOrLead = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                }
                
                headerString = headerString.Replace("{{customer_or_lead}}", customerOrLead);
                headerString = headerString.Replace("{{number_label}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.offerNumber", lang, translations));
                headerString = headerString.Replace("{{order_offer_number}}", offerNumber);
                headerString = headerString.Replace("{{customer_name}}", customerName);
                headerString = headerString.Replace("{{Report_Logo}}", commonSetting.Report_Logo);
            }

            string offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterPageInfo.txt";
            if (systemConfig != null)
            {
                if (systemConfig.Offer_Report_Pdf_Template_File_Id == 4)
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/ConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
                {
                    offerTemplateFooterFileName = "/OfferTemplates/OfferPdfFooterForAndheim.txt";
                }
                else if (systemConfig.Offer_Report_Pdf_Template_File_Id == 10)
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/DFWiigConfirmationReportFooterTemplate.txt";
                }
                else if (systemConfig != null && systemConfig.Offer_Report_Pdf_Template_File_Id == 11) // NOSO
                {
                    offerTemplateFooterFileName = "/OrderPDFTemplates/NosoConfimationReportFooterTemplate.txt";
                }
            }
            
            var footerTemplateFile = _hostingEnvironment.WebRootPath + offerTemplateFooterFileName;
            var footerText = string.Empty;
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }


            var generalSetting = await _settingsRepository.GetSingle(x => x.Id != 0);
            if (generalSetting == null)
            {
                generalSetting = new CommonSetting();
            }

            footerText = footerText.Replace("{{phone}}", generalSetting.ContactTelephone);
            footerText = footerText.Replace("{{company_information}}", generalSetting.Company_Information);
            footerText = footerText.Replace("{{post_address}}", generalSetting.Post_Address);
            footerText = footerText.Replace("{{email}}", generalSetting.ContactEmail);
            footerText = footerText.Replace("{{vat}}", generalSetting.VAT);
            footerText = footerText.Replace("{{organization_number}}", generalSetting.OrganizationNumber);

            if (systemConfig.Offer_Report_Pdf_Template_File_Id == 7)
            {
               footerText = footerText.Replace("{{organization_number}}", $"{generalSetting.OrganizationNumber} {generalSetting.OrganizationNumberPostFix}");
            }

            //
            footerText = footerText.Replace("{{lang_visitingAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.visitingAddress", lang, translations));
            footerText = footerText.Replace("{{lang_postalAddress}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.postalAddress", lang, translations));
            footerText = footerText.Replace("{{lang_telePhone}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.telePhone", lang, translations));
            //
            footerText = footerText.Replace("{{lang_orgNumber}}", TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumberShort", lang, translations));
            footerText = footerText.Replace("{{lang_companyRegNumber}}", TranslationHelper.GetTextByTranslationKey("message.offerReport.companyRegNo", lang, translations));
            footerText = footerText.Replace("{{lang_emailLabel}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.emailLabel", lang, translations));
            footerText = footerText.Replace("{{lang_page}}", TranslationHelper.GetTextByTranslationKey("message.invoicePdf.page", lang, translations));

            if (systemConfig != null) // Ejwiig template!
            {
                if (systemConfig.Offer_Report_Pdf_Template_File_Id == 9) // Ejwiig template!
                {
                    footerText = string.Empty;
                }
            }

            string fileName = $"{TranslationHelper.GetTextByTranslationKey("message.file.offer", lang, translations)}_{offerNumber}.pdf";

            return GeneratePdfReport(htmlContent, fileName, headerString, footerText);
        }
    }
}
