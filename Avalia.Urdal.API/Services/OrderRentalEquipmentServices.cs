using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProcessDrive.Libs.PDOData.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging.Abstractions;
using System.Linq.Expressions;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{
    public class OrderRentalEquipmentServices : IOrderRentalEquipmentServices
    {
        private readonly IDBRepository<OrderRentalEquipment> _rentalEquipmentsRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _rentalProductsRepository;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<EquipmentProduct> _equipmentProductsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<RentalType> _rentalTypeRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentRepository;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _orderRentalEquipmentProductRepository;
        private readonly IDBRepository<OrderRentalApproval> _orderRentalApprovalsRepository;
        private readonly IDBRepository<Holiday> _holidaysRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewsRepository;
        private readonly IDBRepository<RentalApprovalAttachment_File> _rentalAttachmentRepository;
        private readonly IDBRepository<RentalPauseAndResume> _rentalResumeAndPauseRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkflowRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IOrderOverviewServices _orderOverviewServices;

        public OrderRentalEquipmentServices(
            IDBRepository<OrderRentalEquipment> rentalEquipmentsRepository,
            IDBRepository<OrderRentalEquipmentProduct> rentalProductsRepository,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<EquipmentProduct> equipmentProductsRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<RentalType> rentalTypeRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepository,
            IDBRepository<OrderRentalApproval> orderRentalApprovalsRepository,
            IDBRepository<Holiday> holidaysRepository,
            IDBRepository<OrderOverview> orderOverviewsRepository,
            IDBRepository<RentalApprovalAttachment_File> rentalAttachmentRepository,
            IDBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<ProductWorkFlow> productWorkflowRepository,
            IDBRepository<Currency> currencyRepository,
            IDBProcedureRepository dBProcedureRepository,
            IOrderOverviewServices orderOverviewServices)
        {
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _rentalEquipmentsRepository = rentalEquipmentsRepository;
            _rentalProductsRepository = rentalProductsRepository;
            _equipmentsRepository = equipmentsRepository;
            _equipmentProductsRepository = equipmentProductsRepository;
            _productsRepository = productsRepository;
            _ordersRepository = ordersRepository;
            _customersRepository = customersRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _rentalTypeRepository = rentalTypeRepository;
            _equipmentRepository = equipmentRepository;
            _orderRentalEquipmentRepository = orderRentalEquipmentRepository;
            _orderRentalEquipmentProductRepository = orderRentalEquipmentProductRepository;
            _orderRentalApprovalsRepository = orderRentalApprovalsRepository;
            _holidaysRepository = holidaysRepository;
            _orderOverviewsRepository = orderOverviewsRepository;
            _rentalAttachmentRepository = rentalAttachmentRepository;
            _rentalResumeAndPauseRepository = rentalResumeAndPauseRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _systemConfigRepository = systemConfigRepository;
            _orderOverviewServices = orderOverviewServices;
            _productWorkflowRepository = productWorkflowRepository;
            _currencyRepository = currencyRepository;
        }

        public async Task<OrderRentalEquipment> SaveRentalWithRentalProducts(OrderRentalEquipment obj)
        {
            // Add OrderEquipment Relation
            var orderEquipment = await _orderEquipmentsRepository.GetSingle(x => x.Equipment_Id == obj.EquipmentId && x.Order_Id == obj.OrderId);
            if (orderEquipment == null)
            {
                orderEquipment = new OrderEquipment();
                orderEquipment.Order_Id = obj.OrderId;
                orderEquipment.Equipment_Id = obj.EquipmentId;
                await _orderEquipmentsRepository.Add(orderEquipment);
            }

            var equipmentObj = await _equipmentsRepository.GetById(obj.EquipmentId);
            if (equipmentObj != null)
            {
                obj.Number = equipmentObj.Number;
                obj.SerialNumber = equipmentObj.Serial_Number;
                obj.Model = equipmentObj.Model_Id;
                obj.Barcode = equipmentObj.Barcode;

                var orderObj = await _ordersRepository.GetById(obj.OrderId);
                if (orderObj != null)
                {
                    if (orderObj.StartDate != null)
                    {
                        obj.RentStart = orderObj.StartDate;
                    }
                    if (orderObj.EndDate != null)
                    {
                        obj.RentEnd = orderObj.EndDate;
                    }
                }
                if (string.IsNullOrEmpty(obj.RentalPeriod))
                {
                    obj.RentalPeriod = Constants.RENTAL_PRICE_PERIOD_DAY;
                }
                obj.SkipWeekends = 0;

                var newObj = await _rentalEquipmentsRepository.Add(obj);

                decimal activeExchangeRate = 1;
                if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId > 0)
                {
                    var listOfCurrencies = await _currencyRepository.GetAll();
                    var currencies = listOfCurrencies.Where(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                    if (currencies != null && currencies.Any())
                    {
                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                        var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                        if (currencyExchangeRate != null)
                        {
                            activeExchangeRate = currencyExchangeRate.ExchangeRate;
                        }
                    }
                }

                // Get products!
                var equipmentProducts = await _equipmentProductsRepository.GetMultiple(x => x.Equipment_Id == obj.EquipmentId && x.IsRentalProduct);
                if (equipmentProducts != null && equipmentProducts.Any())
                {
                    var productIds = equipmentProducts.Select(x => x.ProductId).ToList();
                    var allProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => productIds.Contains(x.Id));
                    List<OrderRentalEquipmentProduct> rentalProducts = new List<OrderRentalEquipmentProduct>();

                    //as mentioned in #19140, if the product is recurring the make sure the rental/price period is same
                    equipmentProducts = equipmentProducts.Where(x => x.IsRecurring != true || (x.IsRecurring == true && x.PricePeriod == newObj.RentalPeriod));

                    foreach (var equipmentProduct in equipmentProducts)
                    {
                        // loop the parent rows only
                        if (equipmentProduct.ParentId == null || equipmentProduct.ParentId == 0)
                        {

                            var rentalProduct = await createOrderRentalEquipmentFromRentalProduct(newObj, equipmentProduct, null, allProducts, activeExchangeRate);
                            rentalProducts.Add(rentalProduct);

                            var childRows = equipmentProducts.Where(x => x.ParentId == equipmentProduct.Id);
                            if (childRows != null && childRows.Any())
                            {
                                foreach (var childProduct in childRows)
                                {
                                    var rentalChildProduct = await createOrderRentalEquipmentFromRentalProduct(newObj, childProduct, rentalProduct, allProducts, activeExchangeRate);
                                    rentalProducts.Add(rentalChildProduct);
                                }
                            }
                        }
                    }
                    // Update prices from children!
                    newObj.PriceMonthly = rentalProducts.Where(x => x.IsRecurring == true).Sum(x => (x.Qty ?? 0) * (x.PriceExVat));
                    newObj.PriceOneTime = rentalProducts.Where(x => x.IsRecurring != true).Sum(x => (x.Qty ?? 0) * (x.PriceExVat));
                    await _rentalEquipmentsRepository.Update(newObj);
                }
                return newObj;
            }
            else
            {
                return null;
            }
        }

        public async Task<OrderRentalEquipmentProduct> createOrderRentalEquipmentFromRentalProduct(OrderRentalEquipment rentalEquipment, EquipmentProduct product,
        OrderRentalEquipmentProduct parentProduct, IEnumerable<DTO_ProductSimplifiedModelWithPriceAndVat> allProducts, decimal activeExchangeRate)
        {
            OrderRentalEquipmentProduct rentalProduct = JsonConvert.DeserializeObject<OrderRentalEquipmentProduct>(JsonConvert.SerializeObject(product));
            rentalProduct.Id = 0;
            rentalProduct.RentalId = rentalEquipment.Id;

            // Get product price and set it!
            var productObj = allProducts.FirstOrDefault(x => x.Id == product.ProductId);
            if (productObj != null)
            {
                rentalProduct.ProductNumber = string.IsNullOrEmpty(rentalProduct.ProductNumber) ? productObj.Number : rentalProduct.ProductNumber;
                rentalProduct.ProductName = string.IsNullOrEmpty(rentalProduct.ProductName) ? productObj.Name : rentalProduct.ProductName;

                if (productObj.SalesPrice != null)
                {
                    rentalProduct.PriceExVat = productObj.SalesPrice ?? 0;

                    if (product.IsRecurring == true)
                    {
                        rentalProduct.FromDate = rentalEquipment.RentStart;
                        rentalProduct.UntilDate = rentalEquipment.RentEnd;
                    }
                }
            }

            if (parentProduct != null)
            {
                rentalProduct.ParentId = parentProduct.Id;

                if (string.IsNullOrEmpty(rentalProduct.InsuranceCostType))
                {
                    rentalProduct.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                }

                if (rentalProduct.InsuranceCostType == Constants.INSURANCE_COST_TYPE_PRICE)
                {
                    rentalProduct.PriceExVat = rentalProduct.InsuranceValue;
                }
                else
                {
                    rentalProduct.PriceExVat = ((parentProduct.PriceExVat ?? 0) * (rentalProduct.InsuranceValue ?? 0)) / 100;
                }
            }

            if (rentalProduct.PriceExVat != null && rentalProduct.PriceExVat != 0)
            {
                rentalProduct.PriceExVat = Math.Round( (decimal)rentalProduct.PriceExVat / activeExchangeRate, 2, MidpointRounding.AwayFromZero);
            }

            rentalProduct = await _rentalProductsRepository.Add(rentalProduct);

            return rentalProduct;
        }

        public async Task<bool> DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(OrderRentalEquipmentProduct orderRentalEquipmentProduct)
        {

            //Delete in orderoverview if already added
            var orderOverviews = await _orderOverviewsRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                                                    && x.EquipmentRentalProductId == orderRentalEquipmentProduct.Id
                                                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0));
            if (orderOverviews != null && orderOverviews.Any())
            {
                await _orderOverviewServices.DeleteOrderOverviews(orderOverviews);
            }

            await ReCalculateOrderRentalEquipmentPrice(orderRentalEquipmentProduct.RentalId);

            return true;
        }

        public async Task ReCalculateOrderRentalEquipmentPrice(int rentalId)
        {
            var rentalEquipment = await _rentalEquipmentsRepository.GetById(rentalId);
            if (rentalEquipment != null)
            {
                decimal? totalPriceMonthly = 0;
                decimal? totalPriceOneTime = 0;



                var rentalProducts = await _rentalProductsRepository.GetMultiple(x => x.RentalId == rentalEquipment.Id);
                foreach (var item in rentalProducts)
                {
                    if (item.IsRecurring != null && (bool)item.IsRecurring)
                    {
                        totalPriceMonthly += item.Qty != null ? (decimal)item.Qty * item.PriceExVat : 0;
                    }
                    else
                    {
                        totalPriceOneTime += item.Qty != null ? (decimal)item.Qty * item.PriceExVat : 0;
                    }
                }

                // Update prices from children!
                rentalEquipment.PriceMonthly = totalPriceMonthly;
                rentalEquipment.PriceOneTime = totalPriceOneTime;
                await _rentalEquipmentsRepository.Update(rentalEquipment);
            }
        }

        public async Task DeleteApprovalAndOrderoverviews(OrderRentalEquipment rentalEquipment, bool shouldRecreateApproval)
        {
            var approvalObjOfCurrentEquipment = await _orderRentalApprovalsRepository.GetSingle(x => x.OrderRentalEquipmentId == rentalEquipment.Id && !x.IsApproved);
            if (approvalObjOfCurrentEquipment != null && shouldRecreateApproval)
            {
                var orderOverviews = await _orderOverviewsRepository.GetMultiple(x => x.EquipmentRentalId != null && x.EquipmentRentalId == rentalEquipment.Id && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderOverviews != null && orderOverviews.Any())
                {

                    await _orderOverviewServices.DeleteOrderOverviews(orderOverviews);

                    await _orderRentalApprovalsRepository.Delete(approvalObjOfCurrentEquipment);
                }

            }
        }

        public async Task<List<OrderRentalApprovalList>> OverviewProductsListForRentalApprovalAsync(OrderRentalApprovalListFilterModel filterModel)
        {
            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimpliedModelWithPaymentTerm>();
            var allOrders = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndCustomerEmailAndPaymentMethodAndInvoiceRef>();
            var allOrderOverviews = await _orderOverviewsRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelForRentalEquipment>();
            var allFabricates = await _equipmentFabricateRepository.GetAll();
            var rentalTypes = await _rentalTypeRepository.GetAll();
            var allRentalTypesOneTime = rentalTypes.ToList().Where(x => x.IsRecurring == null || !(bool)x.IsRecurring).OrderBy(x => x.Name).ToList();
            var allEquipments = await _equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithMachineAndSharePointId>();
            var allOrderEquipmentRental = await _orderRentalEquipmentRepository.GetAll();
            var rentalEquipmentIds = allOrderEquipmentRental.Select(x => x.Id).ToList();
            var allOrderEquipmentRentalProducts = await _orderRentalEquipmentProductRepository.GetMultiple(x => (!x.IsInvoiced || (x.IsRecurring != null && (bool)x.IsRecurring))
                                                    && rentalEquipmentIds.Contains(x.RentalId));

            var rentalApprovals = await _orderRentalApprovalsRepository.GetMultiple(x => !x.IsApproved);
            var productWorkflows = await _productWorkflowRepository.GetAll();


            var allHolidays = await _holidaysRepository.GetAll();

            List<OrderRentalApprovalList> approvalList = new List<OrderRentalApprovalList>();
            // var allOrderoverviewApprovalList = await _orderOverviewRepository.GetMultiple(x => x.EquipmentRentalProductId != null && x.EquipmentRentalProductId > 0 && (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Created_On != null);
            if (rentalApprovals != null && rentalApprovals.Any())
            {

                List<int> orderIdsToConsider = new List<int>();
                Dictionary<int, List<OrderRentalApproval>> orderAndItsInvoiceProposals = new Dictionary<int, List<OrderRentalApproval>>();

                foreach (var rentalApproval in rentalApprovals)
                {
                    var rentalEquipment = allOrderEquipmentRental.FirstOrDefault(x => x.Id == rentalApproval.OrderRentalEquipmentId);
                    if (rentalEquipment != null)
                    {
                        orderIdsToConsider.Add(rentalEquipment.OrderId);
                        if (orderAndItsInvoiceProposals.ContainsKey(rentalEquipment.OrderId))
                        {
                            orderAndItsInvoiceProposals[rentalEquipment.OrderId].Add(rentalApproval);
                        }
                        else
                        {
                            orderAndItsInvoiceProposals.Add(rentalEquipment.OrderId, new List<OrderRentalApproval> { rentalApproval });
                        }
                    }
                }

                if (orderIdsToConsider.Any())
                {
                    orderIdsToConsider = orderIdsToConsider.Distinct().ToList();
                }

                //var rentalApprovalsGroupedByDateList = rentalApprovals.OrderByDescending(x => x.CreatedOn).GroupBy(x => x.CreatedOn.Date);
                var approvalIds = rentalApprovals.Select(x => x.Id).ToList();
                var rentalAttachments = new List<RentalApprovalAttachment_File>();
                if (approvalIds != null)
                {
                    var attachments = await _rentalAttachmentRepository.GetMultiple(x => approvalIds.Contains(x.RentalApproval_Id ?? 0));
                    rentalAttachments = attachments.ToList();
                }


                var allOrderList = new List<RentalApprovalOrder>();

                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);

                foreach (var orderId in orderIdsToConsider)
                {

                    List<OrderRentalApproval> currentOrdersInvoicePrposals = new List<OrderRentalApproval>();
                    if (orderAndItsInvoiceProposals.TryGetValue(orderId, out currentOrdersInvoicePrposals))
                    {

                    }
                    var orderObj = allOrders.FirstOrDefault(x => x.Id == orderId);
                    if (orderObj != null && currentOrdersInvoicePrposals != null && currentOrdersInvoicePrposals.Any())
                    {
                        RentalApprovalOrder rentalApprovalOrder = new RentalApprovalOrder();

                        var startDate = currentOrdersInvoicePrposals.OrderBy(x => x.StartDate).FirstOrDefault().StartDate;
                        var endDate = currentOrdersInvoicePrposals.OrderByDescending(x => x.EndDate).FirstOrDefault().EndDate;


                        rentalApprovalOrder.StartDate = startDate;
                        rentalApprovalOrder.EndDate = endDate;
                        rentalApprovalOrder.InvoiceDate = currentOrdersInvoicePrposals.OrderByDescending(x => x.InvoiceDate).FirstOrDefault().InvoiceDate;
                        //   rentalApprovalOrder.Days = rentalApproval.Days ?? 0;
                        //   rentalApprovalOrder.PricePeriod = rentalEquipment.RentalPeriod;
                        rentalApprovalOrder.IsQtyVaries = false;

                        rentalApprovalOrder.OrderId = orderObj.Id;
                        rentalApprovalOrder.OrderNumber = orderObj.Number;
                        rentalApprovalOrder.OrderSharepointId = orderObj.SharePoint_Id;
                        rentalApprovalOrder.OrderResponsibleId = orderObj.Responsible_Id;
                        rentalApprovalOrder.OrderParticipants = orderObj.Participant;
                        rentalApprovalOrder.OrderProjectLeadId = orderObj.ProjectLead_Id;
                        rentalApprovalOrder.OrderStatus = orderObj.Status;
                        rentalApprovalOrder.OrderPaymentMethod = orderObj.PaymentMethod;
                        rentalApprovalOrder.OrderPaymentTerm = orderObj.Payment_Term;
                        rentalApprovalOrder.InvoiceReference = orderObj.InvoiceReference;

                        var orderPaymentTerm = orderObj.Payment_Term ?? 0;

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                        if (customerObj != null)
                        {
                            rentalApprovalOrder.OrderCustomerEmail = customerObj.Invoice_Email ?? customerObj.Email;
                            rentalApprovalOrder.CustomerId = customerObj.Id;
                            rentalApprovalOrder.CustomerName = customerObj.Name;

                            if (orderPaymentTerm == 0 && customerObj.PaymentTerm != null && customerObj.PaymentTerm != 0)
                            {
                                orderPaymentTerm = customerObj.PaymentTerm ?? 0;
                            }
                        }


                        int? defaultPaymentTerms = orderPaymentTerm;
                        if (rentalApprovalOrder.InvoiceDate != null)
                        {
                            rentalApprovalOrder.DueDate = rentalApprovalOrder.InvoiceDate.Value.AddDays(defaultPaymentTerms ?? 0);
                        }
                        else
                        {
                            rentalApprovalOrder.DueDate = DateTime.Now.AddDays(defaultPaymentTerms ?? 0);
                        }

                        rentalApprovalOrder.CanDoApprove = true;
                        var linesFromOrderOverviews = allOrderOverviews.Where(x => x.Order_Id == orderId
                                                                                            && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                                            && x.Is_Excluded != true
                                                                                            && x.Is_Excluded_From_Invoice != true
                                                                                            && (x.PackageId == null || x.PackageId == 0)
                                                                                            && (x.MainPackageId == null || x.MainPackageId == 0)
                                                                                            && (x.Parent_Row == null || x.Parent_Row == 0));
                        if (linesFromOrderOverviews != null && linesFromOrderOverviews.Any())
                        {
                            rentalApprovalOrder.Total = linesFromOrderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0); // 21444
                            rentalApprovalOrder.Total_Sum_Incl_Vat = linesFromOrderOverviews.Sum(x => x.Price ?? 0); // 21444

                            if (systemConfig != null && systemConfig.WarehouseEnabled == true)
                            {
                                var allProductIds = linesFromOrderOverviews.Where(x =>x.Product_Id != null && x.Product_Id != 0).Select(x => x.Product_Id).ToList();

                                var stockableProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => x.StockItem != null && x.StockItem == true && allProductIds.Contains(x.Id)) ?? new List<DTO_ProductSimplifiedModelWithPriceAndVat>();

                                bool isMissingWarehouseLocation = linesFromOrderOverviews.Any(line =>
                                    stockableProducts.Any(product => product.Id == line.Product_Id &&
                                        (line.WarehouseId == null || line.WarehouseId == 0 || line.LocationId == null || line.LocationId == 0)));

                                var batchProducts = stockableProducts.Where(x => (x.BatchRequired && x.IsPackage != true) || (x.IsPackage == true && x.Workflow_Id != null && _orderOverviewServices.IsWINPackage(systemConfig, x, productWorkflows.ToList()))).ToList();
                                if (batchProducts == null) batchProducts = new List<DTO_ProductSimplifiedModelWithPriceAndVat>();
                                bool isMissingBatch = linesFromOrderOverviews.Any(line =>
                                    batchProducts.Any(product => product.Id == line.Product_Id && string.IsNullOrEmpty(line.BatchNumber)));

                                rentalApprovalOrder.CanDoApprove = !(isMissingWarehouseLocation || isMissingBatch);
                            }
                            rentalApprovalOrder.Total_Sum_Incl_Vat = linesFromOrderOverviews.Sum(x => x.Price ?? 0); // 21444

                            var currentOrderApprovalIds = currentOrdersInvoicePrposals.Select(x => x.Id).ToList();
                            rentalApprovalOrder.AttachmentCount = rentalAttachments.Where(x => x.RentalApproval_Id != null && currentOrderApprovalIds.Contains((int)x.RentalApproval_Id)).Count();

                            allOrderList.Add(rentalApprovalOrder);
                        }
                    }
                }

                if (allOrderList != null && allOrderList.Any())
                {
                    if (filterModel != null)
                    {
                        if (filterModel.OrderResponsibleId != null && filterModel.OrderResponsibleId > 0)
                        {
                            allOrderList = allOrderList.Where(x => x.OrderResponsibleId == filterModel.OrderResponsibleId).ToList();
                        }

                        if (!string.IsNullOrEmpty(filterModel.SearchTerm))
                        {
                            //Do search
                            var searchTerm = filterModel.SearchTerm.ToLower();
                            allOrderList = allOrderList.Where(x => (!string.IsNullOrEmpty(x.CustomerName) && x.CustomerName.ToLower().Contains(searchTerm))
                                                                    || (x.OrderNumber != null && x.OrderNumber.Value.ToString().Contains(searchTerm))
                                                                    || (!string.IsNullOrEmpty(x.InvoiceReference) && x.InvoiceReference.Contains(searchTerm))
                                                                    ).ToList();
                        }
                    }
                }

                if(allOrderList != null && allOrderList.Any())
                {
                    var groupedByDateList = allOrderList.GroupBy(x => x.InvoiceDate).ToList();
                    foreach (var groupBy in groupedByDateList)
                    {
                        if (groupBy.Key != null) // the issue occurend here, some records have null as invoice date  04.05.2024
                        {
                            OrderRentalApprovalList newApprovalList = new OrderRentalApprovalList();
                            newApprovalList.Date = groupBy.Key.Value;
                            // same date orders, sorted by order number
                            newApprovalList.OrderList = groupBy.OrderBy(x => x.OrderNumber).ToList();

                            approvalList.Add(newApprovalList);
                        }
                    }
                }
            }

            if (approvalList.Any())
            {
                approvalList = approvalList.OrderByDescending(x => x.Date).ToList();
            }

            return approvalList;
        }

        public async Task<IEnumerable<OrderRentalEquipmentReportResult>> GetReport(OrderRentalEquipmentReportFilter filter)
        {
            DynamicParameters parameters = new DynamicParameters();

            var equipmentIds = string.Empty;
            if (filter.EquipmentIds != null && filter.EquipmentIds.Count > 0)
            {
                equipmentIds = JsonConvert.SerializeObject(filter.EquipmentIds);
            }
            parameters.Add("@equipmentIds", equipmentIds);

            var typeIds = string.Empty;
            if (filter.TypeIds != null && filter.TypeIds.Count > 0)
            {
                typeIds = JsonConvert.SerializeObject(filter.TypeIds);
            }
            parameters.Add("@typeIds", typeIds);

            var orderIds = string.Empty;
            if (filter.OrderIds != null && filter.OrderIds.Count > 0)
            {
                orderIds = JsonConvert.SerializeObject(filter.OrderIds);
            }
            parameters.Add("@orderIds", orderIds);

            var customerIds = string.Empty;
            if (filter.CustomerIds != null && filter.CustomerIds.Count > 0)
            {
                customerIds = JsonConvert.SerializeObject(filter.CustomerIds);
            }
            parameters.Add("@customerIds", customerIds);

            parameters.Add("@rentFrom", filter.RentFrom);
            parameters.Add("@rentTill", filter.RentTill);

            var rentalEquipments = await _dBProcedureRepository.GetOrderRentalEquipmentReport(parameters);

            var allOrderRentalProducts = await _orderRentalEquipmentProductRepository.GetAllWithProjection<DTO_OrderRentalEquipmentProductSimplifiedModel>();

            var oneTimeRentalProducts = allOrderRentalProducts.Where(x => x.IsRecurring == null || x.IsRecurring == false);

            var allRentalPauseAndResumes = await _rentalResumeAndPauseRepository.GetAll();

            string sqlQueryToReadAllOrderLines = @"SELECT oo.Id, oo.Entry_Type, oo.Entry_Id, oo.Net_Price, oo.Qty, oo.Vat, oo.Sum_Ex_Vat, oo.Cost, oo.EquipmentRentalId, oo.EquipmentRentalProductId, oo.Created_On, oo.Is_Excluded, oo.Is_Excluded_From_Invoice
                                                    FROM OrderOverview oo
                                                    JOIN [Order] o ON oo.Order_Id = o.Id
                                                    JOIN OrderType ot ON o.Type_Id = ot.Id
                                                    WHERE (ot.IsRental = 1 OR oo.EquipmentRentalId is not null)
                                                    AND oo.Created_On IS NOT NULL
                                                    AND CAST(oo.Created_On AS DATE) >= @RentFrom
                                                    AND CAST(oo.Created_On AS DATE) <= @RentTill"
                                                ;

            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@RentFrom", CommonHelper.GetSQLDateTime(filter.RentFrom));
            dynamicParameters.Add("@RentTill", CommonHelper.GetSQLDateTime(filter.RentTill));

            var allOrderLines = await _dBProcedureRepository.ExecuteCustomScript<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId>(sqlQueryToReadAllOrderLines, dynamicParameters);

            //var allOrderLines = await _orderOverviewsRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId>(x => 
            //                                                                                        ( (x.EquipmentRentalId != null && x.EquipmentRentalId != 0) || x.or
            //                                                                                     && x.Created_On != null && x.Created_On.Value.Date >= filter.RentFrom && x.Created_On.Value.Date <= filter.RentTill);

            IEnumerable<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId> oneTimeRentalOrderLines = new List<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId>();

            if (oneTimeRentalProducts != null && oneTimeRentalProducts.Any())
            {
                var oneTimeRentalProductIds = oneTimeRentalProducts.Select(x => x.Id);
                oneTimeRentalOrderLines = await _orderOverviewsRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId>(x => x.EquipmentRentalProductId != null && x.EquipmentRentalProductId != 0 && oneTimeRentalProductIds.Contains((int)x.EquipmentRentalProductId));
            }

            var allHolidays = await _holidaysRepository.GetAll();

            rentalEquipments = rentalEquipments.Where(x => x.ReportStartDate != null);

            foreach (var rentalEquipment in rentalEquipments)
            {
                if (rentalEquipment.ReportEndDate == null) rentalEquipment.ReportEndDate = DateTime.Now;

                DateTime rentalStartDate = rentalEquipment.ReportStartDate.Value;
                DateTime rentalEndDate = rentalEquipment.ReportEndDate.Value;

                DateTime? orderlinesAddedTill = null;

                decimal totalRecurringSumFromOrderLines = 0;
                decimal totalRecurringQtyFromOrderLines = 0;

                //make this onetime price 0 by default
                rentalEquipment.PriceOneTime = 0;

                var currentAllOneTimeRentalOrderLines = oneTimeRentalOrderLines.Where(x => x.EquipmentRentalId == rentalEquipment.Id).ToList();
                if (currentAllOneTimeRentalOrderLines != null && currentAllOneTimeRentalOrderLines.Any())
                {
                    var currentAllOneTimeRentalOrderLinesIds = currentAllOneTimeRentalOrderLines.Select(x => (int)x.EquipmentRentalProductId).ToList();
                    var oneTimeProductsThatArenotYetAddedToOrderOverview = allOrderRentalProducts.Where(x => !currentAllOneTimeRentalOrderLinesIds.Contains(x.Id) && x.RentalId == rentalEquipment.Id && (x.IsRecurring == null || x.IsRecurring == false));
                    if (oneTimeProductsThatArenotYetAddedToOrderOverview != null && oneTimeProductsThatArenotYetAddedToOrderOverview.Any())
                    {
                        rentalEquipment.PriceOneTime = oneTimeProductsThatArenotYetAddedToOrderOverview.Sum(x => (x.Qty ?? 0) * (x.PriceExVat ?? 0));
                    }
                }

                var currentRentalOrderLines = allOrderLines.Where(x => x.EquipmentRentalId == rentalEquipment.Id).ToList();
                if (currentRentalOrderLines != null && currentRentalOrderLines.Any())
                {
                    DateTime? lastDateOfOrderLine = currentRentalOrderLines.OrderByDescending(x => x.Created_On).FirstOrDefault().Created_On;
                    if (lastDateOfOrderLine != null && lastDateOfOrderLine != DateTime.MinValue)
                    {
                        orderlinesAddedTill = lastDateOfOrderLine;

                        //CALCULATE ONE TIME PRICE VALUE
                        var oneTimeRentalProductsInCurrentOrder = allOrderRentalProducts.Where(x => x.RentalId == rentalEquipment.Id && (x.IsRecurring == null || x.IsRecurring == false));
                        if (oneTimeRentalProductsInCurrentOrder != null && oneTimeRentalProductsInCurrentOrder.Any())
                        {
                            var oneTimeRentalProductsInCurrentOrderIds = oneTimeRentalProductsInCurrentOrder.Select(x => x.Id).ToList();
                            var oneTimeProductOrderLines = currentRentalOrderLines.Where(x => (x.Is_Excluded == null || x.Is_Excluded == false)
                                                                                            && (x.Is_Excluded_From_Invoice == null || x.Is_Excluded_From_Invoice == false)
                                                                                            && x.EquipmentRentalProductId != null && x.EquipmentRentalProductId != 0
                                                                                            && oneTimeRentalProductsInCurrentOrderIds.Contains((int)x.EquipmentRentalProductId)).ToList();
                            if (oneTimeProductOrderLines != null && oneTimeProductOrderLines.Any())
                            {
                                //sum the price of all onetime products added to overview
                                rentalEquipment.PriceOneTime = oneTimeProductOrderLines.Sum(x => x.Sum_Ex_Vat ?? 0);
                            }
                        }

                        //CALCULATE TOTAL OF Recurring lines
                        var recurringRentalProductsInCurrentOrder = allOrderRentalProducts.Where(x => x.RentalId == rentalEquipment.Id && (x.IsRecurring != null && x.IsRecurring == true));
                        if (recurringRentalProductsInCurrentOrder != null && recurringRentalProductsInCurrentOrder.Any())
                        {
                            var recurringRentalProductsInCurrentOrderIds = recurringRentalProductsInCurrentOrder.Select(x => x.Id).ToList();
                            var recurringProductOrderLines = currentRentalOrderLines.Where(x => (x.Is_Excluded == null || x.Is_Excluded == false)
                                                                                            && (x.Is_Excluded_From_Invoice == null || x.Is_Excluded_From_Invoice == false)
                                                                                            && x.EquipmentRentalProductId != null && x.EquipmentRentalProductId != 0
                                                                                            && recurringRentalProductsInCurrentOrderIds.Contains((int)x.EquipmentRentalProductId));
                            if (recurringProductOrderLines != null && recurringProductOrderLines.Any())
                            {
                                //sum the price of all onetime products added to overview
                                var sumOfRecurringLines = recurringProductOrderLines.Sum(x => x.Sum_Ex_Vat ?? 0);
                                totalRecurringSumFromOrderLines = sumOfRecurringLines;

                                //calcualte qty
                                //to calculate the qty, sum all qty and find average
                                totalRecurringQtyFromOrderLines = calculateRentalQty(rentalEquipment, rentalStartDate.Date, orderlinesAddedTill.Value.Date, allRentalPauseAndResumes, allHolidays);
                            }
                        }

                    }
                }

                decimal calcualtedTotalDaysOfRental = 0;
                if (orderlinesAddedTill != null && orderlinesAddedTill.Value.Date <= rentalEndDate.Date)
                {
                    //if some orderlines were added, then set the rentalstartdate to next day of the orderline's date, so the next calculation will start from there.
                    rentalStartDate = orderlinesAddedTill.Value.AddDays(1);

                    calcualtedTotalDaysOfRental = calculateRentalQty(rentalEquipment, rentalStartDate, rentalEndDate, allRentalPauseAndResumes, allHolidays);
                }
                else if(orderlinesAddedTill != null && orderlinesAddedTill != DateTime.MinValue)
                {
                    //this means already the orderlines have covered all summing and qty calculation, so no need of calculating any more qties with start and end dates
                    calcualtedTotalDaysOfRental = 0;
                }
                else if(orderlinesAddedTill == null)
                {
                    //this means, no orderlines were read for this rental, then calculate the days with current rental start and end date
                    calcualtedTotalDaysOfRental = calculateRentalQty(rentalEquipment, rentalStartDate.Date, rentalEndDate, allRentalPauseAndResumes, allHolidays);
                }

                rentalEquipment.RentalDays = totalRecurringQtyFromOrderLines + calcualtedTotalDaysOfRental;

                rentalEquipment.Total = totalRecurringSumFromOrderLines + ((rentalEquipment.PricePerRental ?? 0) * calcualtedTotalDaysOfRental); // + (rentalEquipment.PriceOneTime ?? 0); // Don't include one time price on rental #22525

                if(rentalEquipment.RentalDays == null || rentalEquipment.RentalDays == 0)
                {
                    rentalEquipment.RentalDays = 1;
                }
                rentalEquipment.PricePerRental = Math.Round((rentalEquipment.Total ?? 0) / (decimal)rentalEquipment.RentalDays, 2);
            }

            return rentalEquipments;
        }

        private decimal calculateRentalQty(OrderRentalEquipmentReportResult rentalEquipment, DateTime rentalStartDate, DateTime rentalEndDate, IEnumerable<RentalPauseAndResume> allRentalPauseAndResumes, IEnumerable<Holiday> allHolidays)
        {
            var pausePeriods = new List<(DateTime pauseStart, DateTime pauseEnd)>();
            DateTime effectivePauseStart, effectivePauseEnd;
            int pausedDays = 0;
            var rentalPauseResumeData = allRentalPauseAndResumes.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id);
            if (rentalPauseResumeData != null && rentalPauseResumeData.Any())
            {
                foreach (var pauseData in rentalPauseResumeData)
                {
                    var pausedAt = pauseData.PausedOn;
                    var resumedAt = pauseData.ResumedOn != null ? (DateTime)pauseData.ResumedOn : DateTime.Now.Date;

                    // Only count pause days that fall within the current rental period
                    effectivePauseStart = pausedAt > rentalStartDate ? pausedAt : rentalStartDate;
                    effectivePauseEnd = resumedAt < rentalEndDate ? resumedAt : rentalEndDate;

                    // Only add pause days if the pause period overlaps with current rental period
                    if (effectivePauseStart <= effectivePauseEnd && pausedAt <= rentalEndDate && resumedAt >= rentalStartDate)
                    {
                        pausedDays += ((effectivePauseEnd - effectivePauseStart).Days + 1);
                        pausePeriods.Add((effectivePauseStart, effectivePauseEnd));
                    }
                }
            }

            decimal calcualtedTotalDaysOfRental = 0;
            if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_DAY)
            {
                //if recurring then set values from days qty
                int totalDays = (rentalEndDate.Date - rentalStartDate.Date).Days + 1;

                // check for pause and resume information subtract the days
                totalDays = totalDays - pausedDays;

                var allDatesBetweenStartAndEnd = CommonHelper.GetAllBetweenDates(rentalStartDate.Date, rentalEndDate.Date);
                //skip holidays in the rental period
                if (rentalEquipment.SkipHolidays == true)
                {
                    int holidaysCount = 0;
                    foreach (var item in allDatesBetweenStartAndEnd)
                    {
                        if (allHolidays.Any(x => x.Date.Date == item.Date.Date))
                        {
                            holidaysCount++;
                        }
                    }
                    totalDays = totalDays - holidaysCount;
                }

                //skip weekends in the rental period
                int skipWeekendsOption = rentalEquipment.SkipWeekends ?? Constants.SKIP_WEEKENDS_NONE;
                if (skipWeekendsOption == Constants.SKIP_WEEKENDS_WEEKENDS)
                {
                    var weekendsCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday).Count();
                    totalDays = totalDays - weekendsCount;
                }
                else if (skipWeekendsOption == Constants.SKIP_WEEKENDS_SATURDAY)
                {
                    var saturdaysCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday).Count();
                    totalDays = totalDays - saturdaysCount;
                }
                else if (skipWeekendsOption == Constants.SKIP_WEEKENDS_SUNDAY)
                {
                    var sundaysCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Sunday).Count();
                    totalDays = totalDays - sundaysCount;
                }

                calcualtedTotalDaysOfRental = totalDays;

            }
            else if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_WEEK)
            {
                calcualtedTotalDaysOfRental = CommonHelper.GetQtyForRental(rentalStartDate.Date, rentalEndDate.Date, Constants.RENTAL_PRICE_PERIOD_WEEK, pausePeriods);
            }
            else if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
            {
                calcualtedTotalDaysOfRental = CommonHelper.GetQtyForRental(rentalStartDate.Date, rentalEndDate.Date, Constants.RENTAL_PRICE_PERIOD_MONTH, pausePeriods);
            }
            return calcualtedTotalDaysOfRental;
        }
    }
}