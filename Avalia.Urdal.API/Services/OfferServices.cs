using AutoMapper;
using Avalia.Urdal.API.Helpers;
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
    public class OfferServices : IOfferServices
    {
        private readonly IDBRepository<Offer> _offersRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOverviewRepository;
        private readonly IDBRepository<OfferProduct> _offerProductsRepository;

        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoryRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationRepository;
        private readonly IDBRepository<Warehouse> _warehousesRepository;
        
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;

        public OfferServices(IDBRepository<Offer> offersRepository,
            IDBRepository<OfferOrderOverview> offerOverviewRepository,
            IDBRepository<OfferProduct> offerProductsRepository,
            IDBRepository<Project> projectRepository,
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
            IDBRepository<Warehouse> warehousesRepository)
        {
            _mapper = mapper;
            _offersRepository = offersRepository;
            _offerOverviewRepository = offerOverviewRepository;
            _offerProductsRepository = offerProductsRepository;
            _projectRepository = projectRepository;

            _ordersRepository = ordersRepository;
            _orderProductsRepository = orderProductsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _orderCategoryRepository = orderCategoryRepository;
            _orderTypeRepository = orderTypeRepository;
            _customerAddressRepository = customerAddressRepository;
            _warehouseLocationRepository = warehouseLocationRepository;
            _warehousesRepository = warehousesRepository;
            
            _moduleFolderServices = moduleFolderServices;
            _documentManagementServices = documentManagementServices;

            _authServices = authServices;
        }

        public async Task<Order> CreateOrderFromOffer(int offerId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts)
        {
            var offerObj = await _offersRepository.GetById(offerId);
            if(offerObj == null)
            {
                return null;
            }

            Order order = new Order();
            order.Number = nextOrderNumber;
            order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
            if(offerObj.Customer_Id != null)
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
            order.Description = offerObj.Description;
            order.ParentOfferId = offerObj.Id;
            order.Contact_Id = offerObj.Contact_Id;

            //Order text and deliverty terms 
            order.StandardOrderText = offerObj.StandardOrderText;
            order.StandardDeliveryTerms = offerObj.StandardDeliveryTerms;

            //sync to sharepoint
            order = await _moduleFolderServices.SyncOrderFolder(order);

            if(copyFoldersAndDocuments)
            {
                // copy offer documents to order
                await _documentManagementServices.CopyFolder(offerObj.SharePoint_Id, order.SharePoint_Id, offerObj.AzureSharePath, order.AzureSharePath);
            }
            

            order = await _ordersRepository.Add(order);

            var allWarehouses = await _warehousesRepository.GetAll();
            var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

            if(copyProducts)
            {
                //need to copy the orderproducts && orderoverviews
                var offerProducts = await _offerProductsRepository.GetMultiple(x => x.OrderId == offerId);
                var offerOverviews = await _offerOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
                foreach (var item in offerProducts)
                {
                    var offerOverviewObj = offerOverviews.FirstOrDefault(x => x.Entry_Id == item.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
                    if (offerOverviewObj != null)
                    {
                        var orderProduct = _mapper.Map<OrderProduct>(item);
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

                        //add overview
                        var orderOverview = _mapper.Map<OrderOverview>(offerOverviewObj);
                        orderOverview.Id = 0;
                        orderOverview.Order_Id = order.Id;
                        orderOverview.Entry_Id = orderProduct.Id;
                        orderOverview.Tripletex_Id = null;
                        orderOverview.Tripletex_Url = null;
                        orderOverview.Created_On = DateTime.Now;
                        orderOverview.Created_By = userId;
                        orderOverview.Modified_By = userId;
                        orderOverview.Modified_On = DateTime.Now;
                        orderOverview.WarehouseId = orderProduct.WarehouseId;
                        orderOverview.LocationId = orderProduct.LocationId;

                        orderOverview = await _orderOverviewRepository.Add(orderOverview);
                    }
                }

            }

            //update orderid in offer
            offerObj.ChildOrderId = order.Id;
            await _offersRepository.Update(offerObj);

            return order;
        }

        //public async Task<Order> CreateOfferFromOrder(int orderId, int nextOrderNumber, bool copyFoldersAndDocuments, bool copyProducts)
        //{
        //    var orderObj = await _ordersRepository.GetById(orderId);
        //    if (orderObj == null)
        //    {
        //        return null;
        //    }

        //    Offer order = new Offer();
        //    order.Number = nextOrderNumber;
        //    order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
        //    if (offerObj.Customer_Id != null)
        //    {
        //        order.CustomerId = offerObj.Customer_Id ?? 0;
        //        if (order.CustomerId > 0)
        //        {
        //            // setting a customer default address
        //            var customerAdresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == order.CustomerId);
        //            if (customerAdresses.Count() > 0)
        //            {
        //                var customerAddressObj = customerAdresses.FirstOrDefault(x => x.IsDefault == true);
        //                if (customerAddressObj != null)
        //                {
        //                    order.DeliveryAddress = customerAddressObj.Id;
        //                    order.ProjectAddressId = customerAddressObj.Id;
        //                }

        //            }
        //        }
        //    }

        //    var userId = _authServices.GetUserId();

        //    // setting a defualt order category
        //    var orderCategory = await _orderCategoryRepository.GetSingle(x => x.IsDefault == true);
        //    if (orderCategory != null)
        //    {
        //        order.Category_Id = orderCategory.Id;
        //    }

        //    // setting a defualt order type
        //    var orderType = await _orderTypeRepository.GetSingle(x => x.IsDefault == true);
        //    if (orderType != null)
        //    {
        //        order.Type_Id = orderType.Id;
        //    }

        //    // setting a project lead id
        //    // From active User
        //    if (order.ProjectLead_Id == null || order.ProjectLead_Id <= 0)
        //    {
        //        order.ProjectLead_Id = userId;
        //    }
        //    // From Selected Project
        //    order.Project_Id = offerObj.Project_Id;
        //    if (order.Project_Id != null && order.Project_Id > 0)
        //    {
        //        var projectObj = await _projectRepository.GetSingle(x => x.Id == order.Project_Id);
        //        if (projectObj != null)
        //        {
        //            order.ProjectLead_Id = projectObj.ProjectLead_Id;
        //        }
        //    }

        //    order.Created_On = DateTime.Now;
        //    order.Created_By = userId;
        //    order.Your_Reference = offerObj.Your_Reference;
        //    order.Description = offerObj.Description;
        //    order.ParentOfferId = offerObj.Id;
        //    order.Contact_Id = offerObj.Contact_Id;

        //    //Order text and deliverty terms 
        //    order.StandardOrderText = offerObj.StandardOrderText;
        //    order.StandardDeliveryTerms = offerObj.StandardDeliveryTerms;

        //    //sync to sharepoint
        //    order = await _moduleFolderServices.SyncOrderFolder(order);

        //    if (copyFoldersAndDocuments)
        //    {
        //        // copy offer documents to order
        //        await _documentManagementServices.CopyFolder(offerObj.SharePoint_Id, order.SharePoint_Id, offerObj.AzureSharePath, order.AzureSharePath);
        //    }


        //    order = await _ordersRepository.Add(order);

        //    var allWarehouses = await _warehousesRepository.GetAll();
        //    var allWarehouseLocations = await _warehouseLocationRepository.GetAll();

        //    if (copyProducts)
        //    {
        //        //need to copy the orderproducts && orderoverviews
        //        var offerProducts = await _offerProductsRepository.GetMultiple(x => x.OrderId == offerId);
        //        var offerOverviews = await _offerOverviewRepository.GetMultiple(x => x.Offer_Id == offerId);
        //        foreach (var item in offerProducts)
        //        {
        //            var offerOverviewObj = offerOverviews.FirstOrDefault(x => x.Entry_Id == item.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
        //            if (offerOverviewObj != null)
        //            {
        //                var orderProduct = _mapper.Map<OrderProduct>(item);
        //                orderProduct.Id = 0;
        //                orderProduct.OrderId = order.Id;

        //                if (orderProduct.ProductId != null && orderProduct.ProductId != 0)
        //                {
        //                    Warehouse defaultWarehouse = null;
        //                    //set default warehouse and location
        //                    if (allWarehouses != null && allWarehouses.Count() == 1)
        //                    {
        //                        defaultWarehouse = allWarehouses.FirstOrDefault();
        //                    }
        //                    else
        //                    {
        //                        defaultWarehouse = allWarehouses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
        //                    }
        //                    if (defaultWarehouse != null)
        //                    {
        //                        WarehouseLocation warehouseLocation = null;
        //                        var currentWarehouseLocations = allWarehouseLocations.Where(x => x.WarehouseId == defaultWarehouse.Id);
        //                        if (currentWarehouseLocations != null && currentWarehouseLocations.Count() == 1)
        //                        {
        //                            warehouseLocation = currentWarehouseLocations.FirstOrDefault();
        //                        }
        //                        else if (currentWarehouseLocations != null)
        //                        {
        //                            warehouseLocation = currentWarehouseLocations.FirstOrDefault(x => (bool)x.IsDefault);
        //                        }
        //                        if (warehouseLocation != null)
        //                        {
        //                            orderProduct.WarehouseId = defaultWarehouse.Id;
        //                            orderProduct.LocationId = warehouseLocation.Id;
        //                        }
        //                    }
        //                }

        //                orderProduct = await _orderProductsRepository.Add(orderProduct);

        //                //add overview
        //                var orderOverview = _mapper.Map<OrderOverview>(offerOverviewObj);
        //                orderOverview.Id = 0;
        //                orderOverview.Order_Id = order.Id;
        //                orderOverview.Entry_Id = orderProduct.Id;
        //                orderOverview.Tripletex_Id = null;
        //                orderOverview.Tripletex_Url = null;
        //                orderOverview.Created_On = DateTime.Now;
        //                orderOverview.Created_By = userId;
        //                orderOverview.Modified_By = userId;
        //                orderOverview.Modified_On = DateTime.Now;
        //                orderOverview.WarehouseId = orderProduct.WarehouseId;
        //                orderOverview.LocationId = orderProduct.LocationId;

        //                orderOverview = await _orderOverviewRepository.Add(orderOverview);
        //            }
        //        }

        //    }

        //    //update orderid in offer
        //    offerObj.ChildOrderId = order.Id;
        //    await _offersRepository.Update(offerObj);

        //    return order;
        //}

        public async Task CopyOffers(List<int> offerIds, int nextOfferNumber)
        {
            if(offerIds != null && offerIds.Count > 0)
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

                    //sync to sharepoint
                    newObj = await _moduleFolderServices.SyncOfferFolder(newObj);

                    newObj = await _offersRepository.Add(newObj);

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
        }
    }
}
