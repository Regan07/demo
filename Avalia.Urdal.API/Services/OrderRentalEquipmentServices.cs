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
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<RentalApprovalAttachment_File> _rentalAttachmentRepository;
        private readonly IDBRepository<RentalPauseAndResume> _rentalResumeAndPauseRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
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
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<RentalApprovalAttachment_File> rentalAttachmentRepository,
            IDBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository,
            IDBProcedureRepository dBProcedureRepository)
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
            _orderProductsRepository = orderProductsRepository;
            _rentalAttachmentRepository = rentalAttachmentRepository;
            _rentalResumeAndPauseRepository = rentalResumeAndPauseRepository;
            _dBProcedureRepository = dBProcedureRepository;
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
                if(string.IsNullOrEmpty(obj.RentalPeriod))
                {
                    obj.RentalPeriod = Constants.RENTAL_PRICE_PERIOD_DAY;
                }

                var newObj = await _rentalEquipmentsRepository.Add(obj);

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
                            
                            var rentalProduct = await createOrderRentalEquipmentFromRentalProduct(newObj, equipmentProduct, null, allProducts);
                            rentalProducts.Add(rentalProduct);

                            var childRows = equipmentProducts.Where(x => x.ParentId == equipmentProduct.Id);
                            if (childRows != null && childRows.Any())
                            {
                                foreach (var childProduct in childRows) 
                                {
                                    
                                    var rentalChildProduct = await createOrderRentalEquipmentFromRentalProduct(newObj, childProduct, rentalProduct, allProducts);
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

        public async Task<OrderRentalEquipmentProduct> createOrderRentalEquipmentFromRentalProduct(OrderRentalEquipment rentalEquipment, EquipmentProduct product, OrderRentalEquipmentProduct parentProduct, IEnumerable<DTO_ProductSimplifiedModelWithPriceAndVat> allProducts)
        {
            OrderRentalEquipmentProduct rentalProduct = JsonConvert.DeserializeObject<OrderRentalEquipmentProduct>(JsonConvert.SerializeObject(product));
            rentalProduct.RentalId = rentalEquipment.Id;

            // Get product price and set it!
            var productObj = allProducts.FirstOrDefault(x => x.Id == product.ProductId);
            if (productObj != null)
            {
                rentalProduct.ProductNumber = productObj.Number;
                rentalProduct.ProductName = productObj.Name;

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

            rentalProduct = await _rentalProductsRepository.Add(rentalProduct);

            return rentalProduct;
        }

        public async Task<bool> DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(OrderRentalEquipmentProduct orderRentalEquipmentProduct)
        {

            //Delete in orderoverview if already added
            var orderOverviews = await _orderOverviewsRepository.GetMultiple(x => x.EquipmentRentalProductId != null 
                                                                                    && x.EquipmentRentalProductId == orderRentalEquipmentProduct.Id 
                                                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0));
            if(orderOverviews != null && orderOverviews.Any())
            {
                var orderProductIds = orderOverviews.Select(x => x.Entry_Id);
                var orderProducts = await _orderProductsRepository.GetMultiple(x => orderProductIds.Contains(x.Id));

                foreach (var item in orderProducts)
                {
                    await _orderProductsRepository.Delete(item);
                }

                foreach (var item in orderOverviews)
                {
                    await _orderOverviewsRepository.Delete(item);
                }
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
            if(approvalObjOfCurrentEquipment != null && shouldRecreateApproval)
            {
                var orderOverviews = await _orderOverviewsRepository.GetMultiple(x => x.EquipmentRentalId != null && x.EquipmentRentalId == rentalEquipment.Id && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if(orderOverviews != null && orderOverviews.Any())
                {
                    var orderProductIds = orderOverviews.Select(x =>x.Entry_Id).ToList();
                    var orderProducts = await _orderProductsRepository.GetMultiple(x => x.EquipmentRentalId != null && x.EquipmentRentalId == rentalEquipment.Id && orderProductIds.Contains(x.Id));

                    foreach (var item in orderProducts)
                    {
                        await _orderProductsRepository.Delete(item);
                    }

                    foreach (var item in orderOverviews)
                    {
                        await _orderOverviewsRepository.Delete(item);
                    }

                    await _orderRentalApprovalsRepository.Delete(approvalObjOfCurrentEquipment);
                }
                
            }
        }

        public async Task<List<OrderRentalApprovalList>> OverviewProductsListForRentalApprovalAsync()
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

            var allHolidays = await _holidaysRepository.GetAll();

            List<OrderRentalApprovalList> approvalList = new List<OrderRentalApprovalList>();
            // var allOrderoverviewApprovalList = await _orderOverviewRepository.GetMultiple(x => x.EquipmentRentalProductId != null && x.EquipmentRentalProductId > 0 && (x.Invoice_Id == null || x.Invoice_Id == 0) && x.Created_On != null);
            if (rentalApprovals != null && rentalApprovals.Any())
            {
                var rentalApprovalsGroupedByDateList = rentalApprovals.OrderByDescending(x => x.CreatedOn).GroupBy(x => x.CreatedOn.Date);
                var approvalIds = rentalApprovals.Select(x => x.Id).ToList();
                var rentalAttachments = new List<RentalApprovalAttachment_File>();
                if (approvalIds != null)
                {
                    var attachments = await _rentalAttachmentRepository.GetMultiple(x => approvalIds.Contains(x.RentalApproval_Id ?? 0));
                    rentalAttachments = attachments.ToList();
                }
                foreach (var rentalApprovalsGroupedByDate in rentalApprovalsGroupedByDateList)
                {
                    OrderRentalApprovalList newApprovalList = new OrderRentalApprovalList();
                    newApprovalList.Date = rentalApprovalsGroupedByDate.Key;
                    newApprovalList.EquipmentsList = new List<RentalApprovalEquipment>();
                    foreach (var rentalApproval in rentalApprovalsGroupedByDate)
                    {
                        var rentalEquipment = allOrderEquipmentRental.FirstOrDefault(x => x.Id == rentalApproval.OrderRentalEquipmentId);
                        if (rentalEquipment != null)
                        {
                            var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == rentalEquipment.EquipmentId);

                            if (equipmentObj != null)
                            {
                                RentalApprovalEquipment equipment = new RentalApprovalEquipment();
                                equipment.Id = rentalApproval.Id;
                                equipment.EquipmentId = equipmentObj.Id;
                                equipment.EquipmentNumber = rentalEquipment.Number;
                                equipment.StartDate = rentalApproval.StartDate;
                                equipment.EndDate = rentalApproval.EndDate;
                                equipment.InvoiceDate = rentalApproval.InvoiceDate;
                                equipment.Days = rentalApproval.Days ?? 0;
                                equipment.PricePeriod = rentalEquipment.RentalPeriod;
                                equipment.IsQtyVaries = false;
                                equipment.OrderRentalEquipmentId = rentalApproval.OrderRentalEquipmentId;

                                equipment.EquipmentName = equipmentObj.Machine;
                                var fabricateObj = allFabricates.FirstOrDefault(x => x.Id == equipmentObj.Fabricate_Id);
                                if (fabricateObj != null)
                                {
                                    equipment.FabricateId = fabricateObj.Id;
                                    equipment.FabricateName = fabricateObj.Name;
                                }

                                var orderObj = allOrders.FirstOrDefault(x => x.Id == rentalEquipment.OrderId);
                                if (orderObj != null)
                                {

                                    equipment.OrderId = orderObj.Id;
                                    equipment.OrderNumber = orderObj.Number;
                                    equipment.OrderSharepointId = orderObj.SharePoint_Id;
                                    equipment.OrderResponsibleId = orderObj.Responsible_Id;
                                    equipment.OrderParticipants = orderObj.Participant;
                                    equipment.OrderProjectLeadId = orderObj.ProjectLead_Id;
                                    equipment.OrderStatus = orderObj.Status;
                                    equipment.OrderPaymentMethod = orderObj.PaymentMethod;
                                    equipment.OrderPaymentTerm = orderObj.Payment_Term;
                                    equipment.InvoiceReference = orderObj.InvoiceReference;

                                    var orderPaymentTerm = orderObj.Payment_Term ?? 0;

                                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                                    if (customerObj != null)
                                    {
                                        equipment.OrderCustomerEmail = customerObj.Invoice_Email ?? customerObj.Email;
                                        equipment.CustomerId = customerObj.Id;
                                        equipment.CustomerName = customerObj.Name;

                                        if(orderPaymentTerm == 0 && customerObj.PaymentTerm != null && customerObj.PaymentTerm != 0)
                                        {
                                            orderPaymentTerm = customerObj.PaymentTerm ?? 0;
                                        }
                                    }

                                    
                                    int? defaultPaymentTerms = orderPaymentTerm;
                                    if (equipment.InvoiceDate != null)
                                    {
                                        equipment.DueDate = equipment.InvoiceDate.Value.AddDays(defaultPaymentTerms ?? 0);
                                    }
                                    else
                                    {
                                        equipment.DueDate = DateTime.Now.AddDays(defaultPaymentTerms ?? 0);
                                    }
                                }
                                //var rentalEquipmentProducts = allOrderEquipmentRentalProducts.Where(x => x.RentalId == rentalEquipment.Id).ToList();

                                //var rentalEquipmentOrderOverviews = allOrderOverviews.Where(x => x.Order_Id == rentalEquipment.OrderId && x.EquipmentRentalId == rentalEquipment.Id && (x.Invoice_Id == null || (x.Invoice_Id != null && x.Invoice_Id == 0)));
                                //if (rentalEquipmentOrderOverviews != null && rentalEquipmentOrderOverviews.Any())
                                //{
                                //    equipment.Total = rentalEquipmentOrderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0); // 20428, 20668

                                //    if (rentalEquipmentProducts != null && rentalEquipmentProducts.Any())
                                //    {
                                //        var rentalEquipmentRecurringProducts = rentalEquipmentProducts.Where(x => x.IsRecurring == true);

                                //        if (rentalEquipmentRecurringProducts != null && rentalEquipmentRecurringProducts.Any())
                                //        {
                                //            var rentalEquipmentRecurringProductIds = rentalEquipmentRecurringProducts.Select(x => x.Id).ToList();

                                //            var rentalEquipmentRecurringProductOrderOverviews = rentalEquipmentOrderOverviews.Where(x => x.EquipmentRentalProductId != null && rentalEquipmentRecurringProductIds.Contains(x.EquipmentRentalProductId ?? 0));

                                //            if (rentalEquipmentRecurringProductOrderOverviews != null && rentalEquipmentRecurringProductOrderOverviews.Any())
                                //            {
                                //                var firstLineQty = rentalEquipmentRecurringProductOrderOverviews.FirstOrDefault().Qty ?? 0;
                                //                equipment.IsQtyVaries = !rentalEquipmentRecurringProductOrderOverviews.All(x => x.Qty == firstLineQty); // 20668
                                //            }
                                //        }
                                //    }
                                //}

                                //other order lines that are not from rental
                                var linesFromOrderOverviews = allOrderOverviews.Where(x => x.Order_Id == rentalEquipment.OrderId
                                                                                                && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                                                && x.Is_Excluded != true
                                                                                                && x.Is_Excluded_From_Invoice != true
                                                                                                && (x.PackageId == null || x.PackageId == 0)
                                                                                                && (x.MainPackageId == null || x.MainPackageId == 0));
                                if(linesFromOrderOverviews != null && linesFromOrderOverviews.Any())
                                {
                                    equipment.Total = linesFromOrderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0); // 21444
                                }

                                //if (rentalEquipmentProducts != null)
                                //{
                                //    var groupByRentalType = rentalEquipmentProducts.OrderBy(x => x.RentalType).GroupBy(x => x.RentalType);
                                //    var getTypesValue = groupByRentalType.Select(x => x.Key).ToList();
                                //    equipment.RentalTypesForOneTime = new List<RentalTypeForOneTime>();

                                //    foreach (var oneTimeType in allRentalTypesOneTime)
                                //    {
                                //        RentalTypeForOneTime oneTimeObj = new RentalTypeForOneTime();
                                //        oneTimeObj.TypeName = oneTimeType.Name;
                                //        oneTimeObj.Type = oneTimeType.Value;
                                //        oneTimeObj.Amount = 0;
                                //        equipment.RentalTypesForOneTime.Add(oneTimeObj);
                                //    }

                                //    foreach (var rentalType in groupByRentalType)
                                //    {
                                //        var getTypeObj = rentalType.FirstOrDefault();
                                //        if (getTypeObj != null)
                                //        {
                                //            if (getTypeObj.IsRecurring == true)
                                //            {
                                //                decimal totalPerDay = 0;
                                //                foreach (var item in rentalType)
                                //                {
                                //                    decimal qty = item.Qty ?? 0;
                                //                    decimal price = item.PriceExVat ?? 0;
                                //                    totalPerDay = totalPerDay + ((decimal)qty * price);
                                //                }
                                //                equipment.PerDay = totalPerDay;
                                //            }
                                //            else
                                //            {
                                //                var updatePriceDataIndex = equipment.RentalTypesForOneTime.FindIndex(x => x.Type == getTypeObj.RentalType);
                                //                if (updatePriceDataIndex != -1)
                                //                {
                                //                    decimal totalPerDay = 0;
                                //                    foreach (var item in rentalType)
                                //                    {
                                //                        decimal qty = item.Qty ?? 0;
                                //                        decimal price = item.PriceExVat ?? 0;
                                //                        totalPerDay = totalPerDay + ((decimal)qty * price);
                                //                    }
                                //                    equipment.RentalTypesForOneTime[updatePriceDataIndex].Amount = totalPerDay;// (decimal)rentalType.Sum(x => x.PriceExVat * x.Qty);
                                //                }
                                //            }
                                //        }
                                //    }
                                //}
                                //var otherTypesAmount = equipment.RentalTypesForOneTime.Sum(x => x.Amount);
                                // equipment.Total = (((decimal)equipment.Days * equipment.PerDay) + otherTypesAmount);
                                

                                // calculate the rental approval attachment count!
                                equipment.AttachmentCount = rentalAttachments.Where(x => x.RentalApproval_Id == rentalApproval.Id).Count();
                                newApprovalList.EquipmentsList.Add(equipment);
                            }
                        }
                    }
                    // same date orders, sorted by order number
                    newApprovalList.EquipmentsList = newApprovalList.EquipmentsList.OrderBy(x => x.OrderNumber).ToList();
                    approvalList.Add(newApprovalList);
                }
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

            var allRentalPauseAndResumes = await _rentalResumeAndPauseRepository.GetAll();

            var allHolidays = await _holidaysRepository.GetAll();

            rentalEquipments = rentalEquipments.Where(x => x.RentStart != null);

            foreach (var rentalEquipment in rentalEquipments)
            {
                if (rentalEquipment.RentEnd == null) rentalEquipment.RentEnd = DateTime.Now;
                
                if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_DAY)
                {
                    //if recurring then set values from days qty
                    int totalDays = (rentalEquipment.RentEnd.Value.Date - rentalEquipment.RentStart.Value.Date).Days + 1;

                    // check for pause and resume information subtract the days
                    var pausedDays = 0;
                    var rentalPauseResumeData = allRentalPauseAndResumes.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id);
                    if (rentalPauseResumeData != null && rentalPauseResumeData.Any())
                    {
                        var pauseForRental = rentalPauseResumeData.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.PausedOn != null).OrderBy(x => x.PausedOn).ToList();

                        foreach (var pauseData in pauseForRental)
                        {
                            var pausedAt = pauseData.PausedOn;
                            var resumedAt = pauseData.ResumedOn != null ? (DateTime)pauseData.ResumedOn : DateTime.Now.Date;
                            pausedDays += ((resumedAt - pausedAt).Days + 1);
                        }
                        totalDays = totalDays - pausedDays;
                    }

                    var allDatesBetweenStartAndEnd = CommonHelper.GetAllBetweenDates(rentalEquipment.RentStart.Value.Date, rentalEquipment.RentEnd.Value.Date);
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
                    if (rentalEquipment.SkipWeekends == true)
                    {
                        var weekendsCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday).Count();
                        totalDays = totalDays - weekendsCount;
                    }

                    rentalEquipment.RentalDays = totalDays;

                }
                else if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_WEEK)
                {
                    rentalEquipment.RentalDays = CommonHelper.GetQtyForRental(rentalEquipment.RentStart.Value.Date, rentalEquipment.RentEnd.Value.Date, Constants.RENTAL_PRICE_PERIOD_WEEK);
                }
                else if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
                {
                    rentalEquipment.RentalDays = CommonHelper.GetQtyForRental(rentalEquipment.RentStart.Value.Date, rentalEquipment.RentEnd.Value.Date, Constants.RENTAL_PRICE_PERIOD_MONTH);
                }

                rentalEquipment.RentalDays = rentalEquipment.RentalDays == null || rentalEquipment.RentalDays == 0 ? 1 : rentalEquipment.RentalDays;

                rentalEquipment.Total = ((rentalEquipment.PriceMonthly ?? 0) * (rentalEquipment.RentalDays ?? 1)) + (rentalEquipment.PriceOneTime ?? 0);
            }

            return rentalEquipments;
        }

    }
}
