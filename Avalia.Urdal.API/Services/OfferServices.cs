using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OfferServices : IOfferServices
    {
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOverviewRepository;
        private readonly IDBRepository<OfferProduct> _offerProductsRepository;

        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _customerContactsRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        private readonly IDBRepository<OrderImage> _orderImagesRepository;
        private readonly IDBRepository<OfferImage> _offerImagesRepository;

        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
        private readonly IHostingEnvironment _hostingEnvironment;

        public OfferServices(IDBRepository<Offer> offersRepository,
            IDBRepository<OfferOrderOverview> offerOverviewRepository,
            IDBRepository<OfferProduct> offerProductsRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<OrderCategory> orderCategoryRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IMapper mapper,
            IAuthServices authServices,
            IModuleFolderServices moduleFolderServices,
            IDocumentManagementServices documentManagementServices,
            IDBRepository<WarehouseLocation> warehouseLocationRepository,
            IDBRepository<Warehouse> warehousesRepository,
            IDBRepository<OrderImage> orderImagesRepository,
            IDBRepository<OfferImage> offerImagesRepository,
            IDBRepository<Contact> customerContactsRepository,
            IHostingEnvironment hostingEnvironment)
        {
            _mapper = mapper;
            _offersRepository = offersRepository;
            _offerOverviewRepository = offerOverviewRepository;
            _offerProductsRepository = offerProductsRepository;
            _projectRepository = projectRepository;
            _customersRepository = customersRepository;

            _ordersRepository = ordersRepository;
            _usersRepository = usersRepository;
            _orderProductsRepository = orderProductsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _orderCategoryRepository = orderCategoryRepository;
            _orderTypeRepository = orderTypeRepository;
            _customerAddressRepository = customerAddressRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _warehousesRepository = warehousesRepository;
            _customerContactsRepository = customerContactsRepository;

            _moduleFolderServices = moduleFolderServices;
            _documentManagementServices = documentManagementServices;

            _orderImagesRepository = orderImagesRepository;
            _offerImagesRepository = offerImagesRepository;

            _authServices = authServices;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages)
        {
            var offerObj = await _offersRepository.GetById(offerId);
            if (offerObj == null)
            {
                return null;
            }

            Order order = new Order();
            order.Number = nextOrderNumber;
            order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
            if (offerObj.Customer_Id != null)
            {
                order.CustomerId = offerObj.Customer_Id ?? 0;
                if (order.CustomerId > 0)
                {
                    // setting a customer default address
                    var customerAdresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == order.CustomerId);
                    if (customerAdresses.Count() > 0)
                    {
                        var customerAddressObj = customerAdresses.FirstOrDefault(x => x.IsDefault == true);
                        if (customerAddressObj != null)
                        {
                            order.DeliveryAddress = customerAddressObj.Id;
                            order.ProjectAddressId = customerAddressObj.Id;
                        }

                    }
                }
            }
            if (offerObj.Contact_Id != null)
            {
                order.Contact_Id = offerObj.Contact_Id ?? 0;
                var customerContact = await _customerContactsRepository.GetSingle(x => x.Id == offerObj.Contact_Id);
                if (customerContact != null)
                {
                    order.CustomerPhone = customerContact.MobilePhone;
                    order.CustomerEmail = customerContact.Email;
                }
            }

            var userId = _authServices.GetUserId();

            // setting a defualt order category
            var orderCategory = await _orderCategoryRepository.GetSingle(x => x.IsDefault == true);
            if (orderCategory != null)
            {
                order.Category_Id = orderCategory.Id;
            }

            // setting a defualt order type
            var orderType = await _orderTypeRepository.GetSingle(x => x.IsDefault == true);
            if (orderType != null)
            {
                order.Type_Id = orderType.Id;
            }

            // setting a project lead id
            // From active User
            if (order.ProjectLead_Id == null || order.ProjectLead_Id <= 0)
            {
                order.ProjectLead_Id = userId;
            }
            // From Selected Project
            order.Project_Id = offerObj.Project_Id;
            if (order.Project_Id != null && order.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetSingle(x => x.Id == order.Project_Id);
                if (projectObj != null)
                {
                    order.ProjectLead_Id = projectObj.ProjectLead_Id;
                }
            }

            order.Created_On = DateTime.Now;
            order.Created_By = userId;
            order.Your_Reference = offerObj.Your_Reference;
            order.Internal_Comments = offerObj.Description;//in offer description is the internal comments
            order.ParentOfferId = offerObj.Id;
            order.Contact_Id = offerObj.Contact_Id;
            order.Payment_Term = offerObj.Payment_Term;

            //Order text and deliverty terms 
            order.StandardOrderText = offerObj.StandardOrderText;
            order.StandardDeliveryTerms = offerObj.StandardDeliveryTerms;

            //sync to sharepoint
            order = await _moduleFolderServices.SyncOrderFolder(order);

            if (copyFoldersAndDocuments)
            {
                // copy offer documents to order
                await _documentManagementServices.CopyFolder(offerObj.SharePoint_Id, order.SharePoint_Id, offerObj.AzureSharePath, order.AzureSharePath);
            }


            order = await _ordersRepository.Add(order);

            if (copyImages)
            {
                var offerImages = await _offerImagesRepository.GetMultiple(x => x.Offer_Id == offerObj.Id);
                foreach (var image in offerImages)
                {
                    var orderImage = _mapper.Map<OrderImage>(image);
                    orderImage.Id = 0;
                    orderImage.Order_Id = order.Id;
                    string webRootPath = _hostingEnvironment.WebRootPath;
                    string filePath = webRootPath + orderImage.File_Path;
                    if (File.Exists(filePath))
                    {
                        string fileName = Path.GetFileName(image.File_Path);
                        string newFilePath = ModuleImagesHelper.GetOrderPathAndFilename(_authServices.GetDomain(), _hostingEnvironment.WebRootPath, order.Id.ToString(), fileName);
                        string destImagePath = _hostingEnvironment.WebRootPath + newFilePath;
                        if (File.Exists(destImagePath))
                        {
                            File.Delete(destImagePath);
                        }
                        File.Copy(filePath, destImagePath);

                        orderImage.File_Path = newFilePath;
                    }

                    await _orderImagesRepository.Add(orderImage);
                }
            }

            var allWarehouses = await _warehousesRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            if (copyProducts)
            {
                //need to copy the orderproducts && orderoverviews
                var offerProducts = await _offerProductsRepository.GetMultiple(x => x.OrderId == offerId);
                var offerOverviews = await _offerOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                foreach (var offerOverviewObj in offerOverviews)
                {
                    //add overview
                    var orderOverview = _mapper.Map<OrderOverview>(offerOverviewObj);
                    orderOverview.Id = 0;

                    if (offerOverviewObj.Entry_Id != 0)
                    {
                        var offerProduct = offerProducts.FirstOrDefault(x => x.Id == offerOverviewObj.Entry_Id);
                        if (offerProduct != null)
                        {
                            var orderProduct = _mapper.Map<OrderProduct>(offerProduct);
                            orderProduct.Id = 0;
                            orderProduct.OrderId = order.Id;

                            if (orderProduct.ProductId != null && orderProduct.ProductId != 0)
                            {
                                Warehouse defaultWarehouse = null;
                                //set default warehouse and location
                                if (allWarehouses != null && allWarehouses.Count() == 1)
                                {
                                    defaultWarehouse = allWarehouses.FirstOrDefault();
                                }
                                else
                                {
                                    defaultWarehouse = allWarehouses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                }
                                if (defaultWarehouse != null)
                                {
                                    WarehouseLocation warehouseLocation = null;
                                    var currentWarehouseLocations = allWarehouseLocations.Where(x => x.WarehouseId == defaultWarehouse.Id);
                                    if (currentWarehouseLocations != null && currentWarehouseLocations.Count() == 1)
                                    {
                                        warehouseLocation = currentWarehouseLocations.FirstOrDefault();
                                    }
                                    else if (currentWarehouseLocations != null)
                                    {
                                        warehouseLocation = currentWarehouseLocations.FirstOrDefault(x => (bool)x.IsDefault);
                                    }
                                    if (warehouseLocation != null)
                                    {
                                        orderProduct.WarehouseId = defaultWarehouse.Id;
                                        orderProduct.LocationId = warehouseLocation.Id;
                                    }
                                }
                            }

                            orderProduct = await _orderProductsRepository.Add(orderProduct);

                            orderOverview.Entry_Id = orderProduct.Id;

                            orderOverview.WarehouseId = orderProduct.WarehouseId;
                            orderOverview.LocationId = orderProduct.LocationId;
                        }
                    }

                    orderOverview.Order_Id = order.Id;
                    orderOverview.Tripletex_Id = null;
                    orderOverview.Tripletex_Url = null;
                    orderOverview.Created_On = DateTime.Now;
                    orderOverview.Created_By = userId;
                    orderOverview.Modified_By = userId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Invoice_Id = null;
                    orderOverview.Invoice_Item_Id = null;
                    orderOverview.Is_Excluded = null;

                    orderOverview = await _orderOverviewRepository.Add(orderOverview);
                }
            }

            //update orderid in offer
            offerObj.ChildOrderId = order.Id;
            await _offersRepository.Update(offerObj);

            return order;
        }

        public async Task<Offer> CreateOfferFromOrder(int orderId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts, bool copyImages)
        {
            var orderObj = await _ordersRepository.GetById(orderId);
            if (orderObj == null)
            {
                return null;
            }

            Offer offer = new Offer();
            offer.Number = nextOrderNumber;
            offer.Name = orderObj.Name ?? string.Empty;
            offer.Status = Constants.OFFER_STATE_DRAFT;
            if (orderObj.CustomerId != 0)
            {
                offer.Customer_Id = orderObj.CustomerId;
            }
            var userId = _authServices.GetUserId();

            offer.Created_On = DateTime.Now;
            offer.Created_By = userId;
            offer.Your_Reference = orderObj.Your_Reference ?? string.Empty;
            offer.Description = orderObj.Internal_Comments;//in offer description is internalcomments
            offer.ParentOrderId = orderObj.Id;
            offer.Contact_Id = orderObj.Contact_Id;

            offer.Payment_Term = orderObj.Payment_Term;
            offer.Our_Reference = userId;
            offer.Project_Id = orderObj.Project_Id;
            //Order text and deliverty terms 
            offer.StandardOrderText = orderObj.StandardOrderText;
            offer.StandardDeliveryTerms = orderObj.StandardDeliveryTerms;

            //sync to sharepoint
            offer = await _moduleFolderServices.SyncOfferFolder(offer);

            if (copyFoldersAndDocuments)
            {
                // copy offer documents to order
                await _documentManagementServices.CopyFolder(orderObj.SharePoint_Id, offer.SharePoint_Id, orderObj.AzureSharePath, offer.AzureSharePath);
            }

            offer = await _offersRepository.Add(offer);


            if (copyImages)
            {
                var orderImages = await _orderImagesRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                foreach (var image in orderImages)
                {
                    var offerImage = _mapper.Map<OfferImage>(image);
                    offerImage.Id = 0;
                    offerImage.Offer_Id = offer.Id;
                    string webRootPath = _hostingEnvironment.WebRootPath;
                    string filePath = webRootPath + offerImage.File_Path;
                    if(File.Exists(filePath))
                    {
                        string fileName = Path.GetFileName(image.File_Path);
                        string newFilePath = ModuleImagesHelper.GetOfferPathAndFilename(_authServices.GetDomain(), _hostingEnvironment.WebRootPath, offer.Id.ToString(), fileName);
                        string destImagePath = _hostingEnvironment.WebRootPath + newFilePath;
                        if(File.Exists(destImagePath))
                        {
                            File.Delete(destImagePath);
                        }
                        File.Copy(filePath, destImagePath);

                        offerImage.File_Path = newFilePath;
                    }

                    await _offerImagesRepository.Add(offerImage);
                }
            }

            var allWarehouses = await _warehousesRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            if (copyProducts)
            {
                //need to copy the orderproducts && orderoverviews
                var orderProducts = await _orderProductsRepository.GetMultiple(x => x.OrderId == orderId);
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
                foreach (var orderOverviewObj in orderOverviews)
                {
                    //add overview
                    var orderOverview = _mapper.Map<OfferOrderOverview>(orderOverviewObj);
                    orderOverview.Id = 0;

                    if (orderOverviewObj.Entry_Id != 0)
                    {
                        var orderProduct = orderProducts.FirstOrDefault(x => x.Id == orderOverviewObj.Entry_Id);
                        if (orderProduct != null)
                        {
                            var offerProduct = _mapper.Map<OfferProduct>(orderProduct);
                            offerProduct.Id = 0;
                            offerProduct.OrderId = offer.Id;

                            offerProduct = await _offerProductsRepository.Add(offerProduct);
                            orderOverview.Entry_Id = offerProduct.Id;
                        }
                    }

                    orderOverview.Offer_Id = offer.Id;
                    orderOverview.Tripletex_Id = null;
                    orderOverview.Tripletex_Url = null;
                    orderOverview.Created_On = DateTime.Now;
                    orderOverview.Created_By = userId;
                    orderOverview.Modified_By = userId;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.Invoice_Id = null;
                    orderOverview.Invoice_Item_Id = null;
                    orderOverview.Is_Excluded = null;

                    orderOverview = await _offerOverviewRepository.Add(orderOverview);
                }

            }

            //update orderid in offer
            orderObj.ChildOfferId = offer.Id;
            await _ordersRepository.Update(orderObj);

            return offer;
        }

        public async Task<List<Offer>> CopyOffers(List<int> offerIds, int nextOfferNumber)
        {
            List<Offer> result = new List<Offer>();
            if (offerIds != null && offerIds.Count > 0)
            {
                var offers = await _offersRepository.GetMultiple(x => offerIds.Contains(x.Id));
                var allOfferProducts = await _offerProductsRepository.GetAll();
                var allOfferOverviews = await _offerOverviewRepository.GetAll();

                foreach (var offer in offers)
                {
                    var newObj = CommonHelper.Clone(offer);
                    newObj.Id = 0;
                    newObj.Number = nextOfferNumber;
                    newObj.SharePoint_Id = null;
                    newObj.SharePoint_Link = null;
                    var userId = _authServices.GetUserId();
                    newObj.Created_By = userId;
                    newObj.Created_On = DateTime.Now;
                    newObj.Updated_On = DateTime.Now;
                    newObj.Updated_By = userId;

                    newObj.DeclinedComments = null;
                    newObj.Status = Constants.OFFER_STATE_DRAFT;
                    newObj.IsUserActionSubmitted = false;
                    newObj.ParentOrderId = null;
                    newObj.ChildOrderId = null;

                    //sync to sharepoint
                    newObj = await _moduleFolderServices.SyncOfferFolder(newObj);

                    newObj = await _offersRepository.Add(newObj);

                    result.Add(newObj);

                    //copy the offer products 
                    var offerProducts = allOfferProducts.Where(x => x.OrderId == offer.Id);
                    var offerOverviews = allOfferOverviews.Where(x => x.Offer_Id == offer.Id);
                    foreach (var item in offerProducts)
                    {
                        var offerOverviewObj = offerOverviews.FirstOrDefault(x => x.Entry_Id == item.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                        if (offerOverviewObj != null)
                        {
                            var orderProduct = CommonHelper.Clone(item);
                            orderProduct.Id = 0;
                            orderProduct.OrderId = newObj.Id;
                            orderProduct = await _offerProductsRepository.Add(orderProduct);

                            //add overview
                            var orderOverview = CommonHelper.Clone(offerOverviewObj);
                            orderOverview.Id = 0;
                            orderOverview.Offer_Id = newObj.Id;
                            orderOverview.Entry_Id = orderProduct.Id;
                            orderOverview.Tripletex_Id = null;
                            orderOverview.Tripletex_Url = null;
                            orderOverview.Created_On = DateTime.Now;
                            orderOverview.Created_By = userId;
                            orderOverview.Modified_By = userId;
                            orderOverview.Modified_On = DateTime.Now;
                            orderOverview = await _offerOverviewRepository.Add(orderOverview);
                        }
                    }

                    //increase the number
                    nextOfferNumber++;
                }
            }
            return result;
        }

        public async Task<List<OrderReportResult>> GetReportResult(ReportsOfferRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            var getAllOffers = await _offersRepository.GetAll();
            var offerOverviewItems = await _offerOverviewRepository.GetAll();
            var allUsers = await _usersRepository.GetAll();
            var allCustomers = await _customersRepository.GetAll();

            if (request != null)
            {

                if (request.Customers != null && request.Customers.Count > 0)
                {
                    getAllOffers = getAllOffers.Where(x => request.Customers.Contains(x.Customer_Id ?? 0));
                }
                if (request.Status != null && request.Status.Count > 0)
                {
                    getAllOffers = getAllOffers.Where(x => x.Status != null && request.Status.Contains((int)x.Status));
                }
                if (request.CreatedFrom != null)
                {
                    getAllOffers = getAllOffers.Where(x => x.Created_On >= request.CreatedFrom);
                }
                if (request.CreatedTo != null)
                {
                    getAllOffers = getAllOffers.Where(x => x.Created_On <= request.CreatedTo);
                }
                if (request.Type_Id != null && request.Type_Id != 0)
                {
                    getAllOffers = getAllOffers.Where(x => x.Type == request.Type_Id);
                }
                if (request.ProjectLeadId != null && request.ProjectLeadId != 0)
                {
                    getAllOffers = getAllOffers.Where(x => x.ProjectLead_Id == request.ProjectLeadId);
                }
            }

            if (getAllOffers != null)
            {
                foreach (var offer in getAllOffers)
                {
                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = offer.Id;

                    reportItem.CreatedBy = offer.Created_By;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    reportItem.Name = offer.Name;
                    reportItem.Number = offer.Number.ToString();
                    reportItem.StartDate = offer.StartDate;
                    reportItem.EndDate = offer.EndDate;

                    reportItem.Status = offer.Status ?? 0;
                    reportItem.SharePoint_Id = offer.SharePoint_Id;
                    reportItem.ProjectLead_Id = offer.ProjectLead_Id;

                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == offer.Customer_Id);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                    }

                    reportItem = calculateReportForOrder(reportItem, offer, offerOverviewItems);

                    // reportItem.Products = new List<ProductView>();

                    results.Add(reportItem);
                }
            }
            return results;
        }

        private OrderReportResult calculateReportForOrder(OrderReportResult reportItem, Offer offer, IEnumerable<OfferOrderOverview> offerOverviewItems)
        {
            var getOrderOverviews = offerOverviewItems.Where(x => x.Offer_Id == offer.Id);

            // reportItem.Invoiced_Excl_Vat = getOrderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0);
            reportItem.Total_Db = getOrderOverviews.Sum(x => x.DB ?? 0);

            // reportItem.MaterialCost = getOrderOverviews.Sum(x => x.Cost ?? 0);
            reportItem.Total_Cost = getOrderOverviews.Sum(x => x.Cost ?? 0);

            return reportItem;
        }

        public string GenerateReportExcel(string reportName, List<OrderReportResult> records, List<string> columns)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "number":
                                title = "Nummer";
                                break;
                            case "customer_name":
                                title = "Kunde";
                                break;
                            case "startdate":
                                title = "Startdato";
                                break;
                            case "status":
                                title = "Status";
                                break;
                            //case "totalhours":
                            //    title = "Timer logget";
                            //    break;
                            //case "hourscost":
                            //    title = "Timekostnad";
                            //    break;
                            //case "materialcost":
                            //    title = "Materialkostnad";
                            //    break;
                            //case "invoiced_excl_vat":
                            //    title = "Faktura eks. MVA";
                            //    break;
                            //case "invoiced_incl_vat":
                            //    title = "Faktura ink. MVA";
                            //    break;
                            //case "total_uninvoiced_cost":
                            //    title = "Total ufakturert kostnad";
                            //    break;
                            case "total_cost":
                                title = "Total kostnad";
                                break;
                            //case "totalcostonlysupplierinvoiceandhours":
                            //    title = "Faktisk kost (bare lev. faktura og timer)";
                            //    break;
                            case "total_db":
                                title = "Total DB";
                                break;
                            case "createdbyinitial":
                                title = "Laget av";
                                break;
                        }

                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                        excelColumnIndex++;
                    }
                }
                foreach (var item in records)
                {
                    row++;
                    excelColumnIndex = 0;
                    for (int i = 0; i < columns.Count; i++)
                    {
                        if (columns.Contains(columns[i]))
                        {
                            object value = string.Empty;
                            switch (columns[i])
                            {
                                case "number":
                                    value = item.Number;
                                    break;
                                case "customer_name":
                                    value = item.Customer_Name;
                                    break;
                                case "startdate":
                                    value = item.StartDate != null ? Convert.ToDateTime(item.StartDate).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "status":
                                    value = CommonHelper.GetOfferStatus(item.Status ?? 0);
                                    break;
                                //case "totalhours":
                                //    {
                                //        var totalHours = Math.Round(item.TotalHours, 2, MidpointRounding.AwayFromZero);
                                //        if (totalHours != 0)
                                //        {
                                //            value = totalHours;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }

                                //    }
                                //    break;
                                //case "hourscost":
                                //    {
                                //        var hourcost = Math.Round(item.HoursCost, 2, MidpointRounding.AwayFromZero);
                                //        if (hourcost != 0)
                                //        {
                                //            value = hourcost;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                                //        }
                                //    }
                                //    break;
                                //case "materialcost":
                                //    {
                                //        var materialcost = Math.Round(item.MaterialCost, 2, MidpointRounding.AwayFromZero);
                                //        if (materialcost != 0)
                                //        {
                                //            value = materialcost;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }
                                //    }
                                //    break;
                                //case "invoiced_excl_vat":
                                //    {
                                //        var exclVat = Math.Round(item.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                //        if (exclVat != 0)
                                //        {
                                //            value = exclVat;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }

                                //    }
                                //    break;
                                //case "invoiced_incl_vat":
                                //    {
                                //        var inclVat = Math.Round(item.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero);
                                //        if (inclVat != 0)
                                //        {
                                //            value = inclVat;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }
                                //    }
                                //    break;
                                //case "total_uninvoiced_cost":
                                //    {
                                //        var totalUninvoicedCost = Math.Round(item.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero);
                                //        if (totalUninvoicedCost != 0)
                                //        {
                                //            value = totalUninvoicedCost;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }
                                //    }
                                //    break;
                                case "total_cost":
                                    {
                                        var totalCost = Math.Round(item.Total_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalCost != 0)
                                        {
                                            value = totalCost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                //case "totalcostonlysupplierinvoiceandhours":
                                //    {
                                //        var totalcostonlysupplierinvoiceandhours = Math.Round(item.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero);
                                //        if (totalcostonlysupplierinvoiceandhours != 0)
                                //        {
                                //            value = totalcostonlysupplierinvoiceandhours;
                                //            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                //        }

                                //    }
                                //    break;
                                case "total_db":
                                    {
                                        var total_db = Math.Round(item.Total_Db, 2, MidpointRounding.AwayFromZero);
                                        if (total_db != 0)
                                        {
                                            value = total_db;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "createdbyinitial":
                                    value = item.CreatedByInitial;
                                    break;
                            }

                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }
                }

                row++;
                row++;
                excelColumnIndex = 0;
                var recordsList = records.ToList();
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        decimal value = 0;
                        switch (columns[i])
                        {
                            case "number":
                                break;
                            case "customer_name":
                                break;
                            case "startdate":
                                break;
                            case "status":
                                break;
                            //case "totalhours":
                            //    value = recordsList.Sum(x => Math.Round(x.TotalHours, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            //case "hourscost":
                            //    value = recordsList.Sum(x => Math.Round(x.HoursCost, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            case "materialcost":
                                value = recordsList.Sum(x => Math.Round(x.MaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            //case "invoiced_excl_vat":
                            //    value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            //case "invoiced_incl_vat":
                            //    value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            //case "total_uninvoiced_cost":
                            //    value = recordsList.Sum(x => Math.Round(x.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            //case "totalcostonlysupplierinvoiceandhours":
                            //    value = recordsList.Sum(x => Math.Round(x.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero));
                            //    break;
                            case "total_db":
                                value = recordsList.Sum(x => Math.Round(x.Total_Db, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "createdbyinitial":
                                break;
                        }

                        Color colFromHex = ColorTranslator.FromHtml("#ffbac0");
                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                        excelColumnIndex++;
                    }
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save();
            }
            return filePath;
        }
    }
}
