using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalEquipmentProductController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalEquipmentProduct> _commonManipulations;
        private readonly IDBRepository<Equipment> _equipmentsRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentRepository;
        private readonly IDBRepository<OrderRentalApproval> _orderRentalApprovalRepository;

        private readonly IOrderRentalEquipmentServices _orderRentalEquipmentServices;
        private readonly IAuthServices _authServices;
        public OrderRentalEquipmentProductController(IDBRepository<OrderRentalEquipmentProduct> commonManipulations,
            IDBRepository<Equipment> equipmentsRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
            IOrderRentalEquipmentServices orderRentalEquipmentServices,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;

            _equipmentsRepository = equipmentsRepository;
            _productRepository = productRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentModelRepository = equipmentModelRepository;

            _orderRentalEquipmentRepository = orderRentalEquipmentRepository;
            _orderRentalApprovalRepository = orderRentalApprovalRepository;
            _orderRentalEquipmentServices = orderRentalEquipmentServices;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipmentProduct>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProductWithInsurance>> Get(int id)
        {

            OrderRentalEquipmentProductWithInsurance result = null;
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                result = JsonConvert.DeserializeObject<OrderRentalEquipmentProductWithInsurance>(JsonConvert.SerializeObject(obj));
                var insuranceRow = await _commonManipulations.GetSingle(x => x.ParentId == obj.Id);
                if (insuranceRow != null)
                {
                    result.InsuranceProduct_Id = insuranceRow.ProductId;
                    result.InsuranceProduct_Value = insuranceRow.InsuranceValue;
                    result.InsuranceProduct_CostType = insuranceRow.InsuranceCostType;
                }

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
            [FromServices] IPDOData<OrderRentalEquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        private async Task<OrderRentalEquipmentProduct> createOrderRentalEquipmentProduct(OrderRentalEquipmentProductWithInsurance obj)
        {
            var newObj = await _commonManipulations.Add(obj);

            if (obj.InsuranceProduct_Id != null && obj.InsuranceProduct_Id > 0)
            {
                var insuranceRow = CommonHelper.Clone<OrderRentalEquipmentProduct>(obj);
                insuranceRow.Id = 0;
                insuranceRow.IsInsurance = true;
                insuranceRow.Qty = 1;
                insuranceRow.ParentId = newObj.Id;
                insuranceRow.Comments = string.Empty;
                insuranceRow.ProductId = obj.InsuranceProduct_Id ?? 0;
                insuranceRow.InsuranceValue = obj.InsuranceProduct_Value; // need to confirm
                insuranceRow.InsuranceCostType = obj.InsuranceProduct_CostType;

                insuranceRow.ProductName = string.Empty;
                insuranceRow.ProductNumber = string.Empty;

                var insuranceProductObj = await _productRepository.GetById(obj.InsuranceProduct_Id ?? 0);
                if (insuranceProductObj != null)
                {
                    insuranceRow.ProductName = insuranceProductObj.Name;
                    insuranceRow.ProductNumber = insuranceProductObj.Number;
                }

                if (string.IsNullOrEmpty(insuranceRow.InsuranceCostType))
                {
                    insuranceRow.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
                }

                if (insuranceRow.InsuranceCostType == Constants.INSURANCE_COST_TYPE_PRICE)
                {
                    insuranceRow.PriceExVat = insuranceRow.InsuranceValue;
                }
                else
                {
                    insuranceRow.PriceExVat = ((newObj.PriceExVat ?? 0) * (insuranceRow.InsuranceValue ?? 0)) / 100;
                }

                insuranceRow = await _commonManipulations.Add(insuranceRow);
            }

            return newObj;
        }


        private async Task<OrderRentalEquipmentProduct> updateOrderRentalEquipmentProduct(OrderRentalEquipmentProduct obj)
        {
            var equipmentProduct = await _commonManipulations.GetById(obj.Id);

            if (equipmentProduct != null)
            {
                if (obj.IsInsurance == true)
                {
                    var parentRow = await _commonManipulations.GetSingle(x => x.Id == (obj.ParentId ?? 0));

                    obj = updatePriceFromParentRow(obj, parentRow);
                }
                else
                {
                    var insuranceRow = await _commonManipulations.GetSingle(x => x.ParentId == equipmentProduct.Id);
                    if (insuranceRow != null)
                    {
                        insuranceRow = updatePriceFromParentRow(insuranceRow, obj);

                        insuranceRow = await _commonManipulations.Update(insuranceRow);
                    }
                }

                equipmentProduct = await _commonManipulations.Update(obj);
            }

            return equipmentProduct;
        }

        private OrderRentalEquipmentProduct updatePriceFromParentRow(OrderRentalEquipmentProduct obj, OrderRentalEquipmentProduct parentRow)
        {
            if (string.IsNullOrEmpty(obj.InsuranceCostType))
            {
                obj.InsuranceCostType = Constants.INSURANCE_COST_TYPE_PRICE;
            }

            if (obj.InsuranceCostType == Constants.INSURANCE_COST_TYPE_PERCENTAGE)
            {
                if (parentRow != null)
                {
                    obj.PriceExVat = ((parentRow.PriceExVat ?? 0) * (obj.InsuranceValue ?? 0)) / 100;
                }
                else
                {
                    obj.PriceExVat = 0;
                }
            }
            else
            {
                obj.PriceExVat = obj.InsuranceValue;
            }

            return obj;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Post(
          [FromServices] IDBRepository<OrderProduct> _orderProductRepository,
          [FromServices] IOrderOverviewServices orderOverviewServices,
          [FromServices] IDBRepository<Product> productsRepository,
          [FromServices] IDBRepository<Warehouse> warehouseRepository,
          [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
          [FromServices] IDBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository,
          [FromServices] IDBRepository<Holiday> holidaysRepository,
          [FromServices] IDBRepository<Currency> _currencyRepository,
          [FromServices] IDBRepository<CurrencyList> _currencyListRepository,
          [FromServices] IOrderProductServices _orderProductServices,
          [FromServices] ICurrencyServices _currencyServices,
          [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<RentalSetting> _rentalSettingsRepository,
            [FromServices] IDBRepository<ProductUnit> _productUnitRepository,
          OrderRentalEquipmentProductWithInsurance obj)
        {
            var newObj = await createOrderRentalEquipmentProduct(obj);

            var newRentalProducts = new List<OrderRentalEquipmentProduct>() { newObj };

            var insuranceRowObj = await _commonManipulations.GetSingle(x => x.ParentId == newObj.Id);

            if (insuranceRowObj != null)
            {
                newRentalProducts.Add(insuranceRowObj);
            }

            bool AddQtyToDescription = false;
            var rentalSettings = await _rentalSettingsRepository.GetSingle(x => x.Id > 0);
            if (rentalSettings != null)
            {
                AddQtyToDescription = rentalSettings.AddQtyToDescription ?? false;
            }

            await _orderRentalEquipmentServices.ReCalculateOrderRentalEquipmentPrice(newObj.RentalId);

            var allCurrencies = await _currencyRepository.GetAll();
            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var defaultCurrencyObj = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);

            //check if this rental is already added on orderoverview, if yes add this as well into orderoverview
            var allUnapprovedEntries = await _orderRentalApprovalRepository.GetMultiple(x => x.OrderRentalEquipmentId == newObj.RentalId && !x.IsApproved);
            OrderRentalApproval rentalApproval = null;
            if (allUnapprovedEntries != null && allUnapprovedEntries.Any())
            {
                rentalApproval = allUnapprovedEntries.OrderByDescending(x => x.EndDate).FirstOrDefault();
            }

            if (rentalApproval != null && rentalApproval.StartDate != null && rentalApproval.EndDate != null)
            {
                foreach (var item in newRentalProducts)
                {
                    var productObj = await productsRepository.GetSingle(x => x.Id == item.ProductId);
                    var rentalEquipment = await _orderRentalEquipmentRepository.GetById(item.RentalId);
                    if (productObj != null && rentalEquipment != null)
                    {
                        var orderObj = await orderRepository.GetById(rentalEquipment.OrderId);

                        //yes this rental is already added to orderoverview
                        var allWarehouses = await warehouseRepository.GetAll();
                        var allWarehouseLocations = await warehouseLocationRepository.GetAll();

                        var skipHolidays = rentalEquipment.SkipHolidays == true;
                        var skipWeekends = rentalEquipment.SkipWeekends ?? 0; // Get the integer value directly

                        var allHolidays = await holidaysRepository.GetAll();

                        OrderProduct orderProduct = new OrderProduct();
                        orderProduct.OrderId = rentalEquipment.OrderId;
                        orderProduct.ProductId = item.ProductId;

                        orderProduct.ProductNumber = item.ProductNumber ?? productObj.Number;
                        orderProduct.Product_Text = item.ProductName ?? productObj.Name;

                        if (AddQtyToDescription)
                        {
                            string unitName = "stk";
                            if(productObj != null && productObj.UnitId != null && productObj.UnitId != 0)
                            {
                                var unitObj = await _productUnitRepository.GetById(productObj.UnitId ?? 0);
                                if(unitObj != null)
                                {
                                    unitName = unitObj.Name;
                                }
                            }
                            // Get qty from the OrderRentalEquipmentProduct record
                            decimal rentalProductQty = item.Qty ?? 0;
                            orderProduct.Product_Text = $"{orderProduct.Product_Text}, {rentalProductQty} {unitName}";
                        }

                        orderProduct.ProductGroupId = productObj.Group_Id;
                        orderProduct.EquipmentRentalId = rentalEquipment.Id;
                        orderProduct.EquipmentRentalProductId = item.Id;
                        orderProduct.Comments = item.Comments;

                        if (item.IsRecurring == true)
                        {

                            string equipmentInfo = await constructCommentsForRentalRecurringProduct(item);
                            DateTime actualStartDate = rentalApproval.StartDate.Value.Date;
                            DateTime actualEndDate = rentalApproval.EndDate.Value.Date;
                            
                            var rentalPauseResumeData = await rentalResumeAndPauseRepository.GetMultiple(x => x.OrderRentalEquipmentId == rentalEquipment.Id);
                            var pauseForRental = rentalPauseResumeData.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id).OrderBy(x => x.PausedOn).ToList();
                            var pausePeriods = new List<(DateTime pauseStart, DateTime pauseEnd)>();
                            DateTime effectivePauseStart, effectivePauseEnd;
                            var pausedDays = 0;
                            foreach (var pauseData in pauseForRental)
                            {
                                var pausedAt = pauseData.PausedOn;
                                var resumedAt = pauseData.ResumedOn != null ? (DateTime)pauseData.ResumedOn : DateTime.Now.Date;
                                
                                // Only count pause days that fall within the current rental period
                                effectivePauseStart = pausedAt > actualStartDate ? pausedAt : actualStartDate;
                                effectivePauseEnd = resumedAt < actualEndDate ? resumedAt : actualEndDate;

                                // Only add pause days if the pause period overlaps with current rental period
                                if (effectivePauseStart <= effectivePauseEnd && pausedAt <= actualEndDate && resumedAt >= actualStartDate)
                                {
                                    pausedDays += ((effectivePauseEnd - effectivePauseStart).Days + 1);
                                    pausePeriods.Add((effectivePauseStart, effectivePauseEnd));
                                }
                            }
                            
                            
                            DateTime currentStartDate = rentalApproval.StartDate.Value.Date;
                            DateTime currentEndDate = rentalApproval.EndDate.Value.Date;

                            if (item.PricePeriod == Constants.RENTAL_PRICE_PERIOD_DAY)
                            {
                                //if recurring then set values from days qty
                                int totalDays = (rentalApproval.EndDate.Value.Date - rentalApproval.StartDate.Value.Date).Days + 1;

                                // check for pause and resume information subtract the days

                                totalDays = (totalDays - pausedDays);

                                totalDays = removeHolidaysAndWeekendDaysCount(totalDays, rentalApproval.StartDate.Value.Date, rentalApproval.EndDate.Value.Date, allHolidays, skipHolidays, skipWeekends);


                                int currentProductTotalDays = totalDays;
                                if (item.FromDate != null || item.UntilDate != null)
                                {
                                    if (item.FromDate != null && item.FromDate.Value.Date >= rentalApproval.StartDate.Value.Date)
                                    {
                                        currentStartDate = item.FromDate.Value.Date;
                                    }
                                    if (item.UntilDate != null && item.UntilDate.Value.Date <= rentalApproval.EndDate.Value.Date)
                                    {
                                        currentEndDate = item.UntilDate.Value.Date;
                                    }
                                    pausedDays = 0;
                                    foreach (var pausePeriod in pausePeriods)
                                    {
                                        var productEffectivePauseStart = pausePeriod.pauseStart > currentStartDate ? pausePeriod.pauseStart : currentStartDate;
                                        var productEffectivePauseEnd = pausePeriod.pauseEnd < currentEndDate ? pausePeriod.pauseEnd : currentEndDate;

                                        if (productEffectivePauseStart <= productEffectivePauseEnd && pausePeriod.pauseStart <= currentEndDate && pausePeriod.pauseEnd >= currentStartDate)
                                        {
                                            pausedDays += ((productEffectivePauseEnd - productEffectivePauseStart).Days + 1);
                                        }
                                    }

                                    currentProductTotalDays = (((currentEndDate - currentStartDate).Days + 1) - pausedDays);
                                    actualStartDate = currentStartDate;
                                    actualEndDate = currentEndDate;

                                    currentProductTotalDays = removeHolidaysAndWeekendDaysCount(currentProductTotalDays, currentStartDate, currentEndDate, allHolidays, skipHolidays, skipWeekends);
                                }

                                //first calculate price with actual qty
                                decimal actualQty = item.Qty ?? 0;
                                decimal price = item.PriceExVat ?? 0;
                                price = price * actualQty;

                                orderProduct.Cost = price;
                                orderProduct.Price = price;

                                //then set values from days qty
                                orderProduct.Qty = currentProductTotalDays;
                            }
                            else if (item.PricePeriod == Constants.RENTAL_PRICE_PERIOD_WEEK)
                            {
                                decimal totalWeeks = CommonHelper.GetQtyForRental(rentalApproval.StartDate.Value.Date, rentalApproval.EndDate.Value.Date, Constants.RENTAL_PRICE_PERIOD_WEEK, pausePeriods);
                                if (totalWeeks == 0)
                                {
                                    totalWeeks = 1;
                                }
                                decimal currentProductTotalWeeks = totalWeeks;
                                if (item.FromDate != null || item.UntilDate != null)
                                {
                                    if (item.FromDate != null && item.FromDate.Value.Date >= currentStartDate)
                                    {
                                        currentStartDate = item.FromDate.Value.Date;
                                    }
                                    if (item.UntilDate != null && item.UntilDate.Value.Date <= currentEndDate)
                                    {
                                        currentEndDate = item.UntilDate.Value.Date;
                                    }

                                    // Calculate pause periods within the product's date range
                                    var productPausePeriods = new List<(DateTime pauseStart, DateTime pauseEnd)>();
                                    foreach (var pausePeriod in pausePeriods)
                                    {
                                        var productEffectivePauseStart = pausePeriod.pauseStart > currentStartDate ? pausePeriod.pauseStart : currentStartDate;
                                        var productEffectivePauseEnd = pausePeriod.pauseEnd < currentEndDate ? pausePeriod.pauseEnd : currentEndDate;

                                        if (productEffectivePauseStart <= productEffectivePauseEnd && pausePeriod.pauseStart <= currentEndDate && pausePeriod.pauseEnd >= currentStartDate)
                                        {
                                            productPausePeriods.Add((productEffectivePauseStart, productEffectivePauseEnd));
                                        }
                                    }

                                    currentProductTotalWeeks = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_WEEK, productPausePeriods);
                                    if (currentProductTotalWeeks == 0)
                                    {
                                        currentProductTotalWeeks = 1;
                                    }
                                }

                                decimal actualQty = item.Qty ?? 0;
                                decimal price = item.PriceExVat ?? 0;
                                price = price * actualQty;

                                orderProduct.Cost = price;
                                orderProduct.Price = price;

                                //then set values from days qty
                                orderProduct.Qty = currentProductTotalWeeks;

                                actualStartDate = currentStartDate;
                                actualEndDate = currentEndDate;
                            }
                            else if (item.PricePeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
                            {
                                decimal totalMonths = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_MONTH, pausePeriods);
                                if (totalMonths == 0)
                                {
                                    totalMonths = 1;
                                }

                                 decimal currentProductTotalMonths = totalMonths;

                                if (item.FromDate != null || item.UntilDate != null)
                                {
                                    if (item.FromDate != null && item.FromDate.Value.Date >= currentStartDate)
                                    {
                                        currentStartDate = item.FromDate.Value.Date;
                                    }
                                    if (item.UntilDate != null && item.UntilDate.Value.Date <= currentEndDate)
                                    {
                                        currentEndDate = item.UntilDate.Value.Date;
                                    }

                                    // Calculate pause periods within the product's date range
                                    var productPausePeriods = new List<(DateTime pauseStart, DateTime pauseEnd)>();
                                    foreach (var pausePeriod in pausePeriods)
                                    {
                                        var productEffectivePauseStart = pausePeriod.pauseStart > currentStartDate ? pausePeriod.pauseStart : currentStartDate;
                                        var productEffectivePauseEnd = pausePeriod.pauseEnd < currentEndDate ? pausePeriod.pauseEnd : currentEndDate;

                                        if (productEffectivePauseStart <= productEffectivePauseEnd && pausePeriod.pauseStart <= currentEndDate && pausePeriod.pauseEnd >= currentStartDate)
                                        {
                                            productPausePeriods.Add((productEffectivePauseStart, productEffectivePauseEnd));
                                        }
                                    }

                                    currentProductTotalMonths = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_MONTH, productPausePeriods);
                                    if (currentProductTotalMonths == 0)
                                    {
                                        currentProductTotalMonths = 1;
                                    }
                                }

                                decimal actualQty = item.Qty ?? 0;
                                decimal price = item.PriceExVat ?? 0;
                                price = price * actualQty;

                                orderProduct.Cost = price;
                                orderProduct.Price = price;

                                //then set values from days qty
                                orderProduct.Qty = currentProductTotalMonths;

                                actualStartDate = currentStartDate;
                                actualEndDate = currentEndDate;
                            }
                            else if(item.PricePeriod == Constants.RENTAL_PRICE_PERIOD_QUARTER)
                            {
                                decimal totalQuarters = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_QUARTER, pausePeriods);
                                if (totalQuarters == 0)
                                {
                                    totalQuarters = 1;
                                }
                                decimal currentProductTotalQuarters = totalQuarters;

                                if (item.FromDate != null || item.UntilDate != null)
                                {
                                    if (item.FromDate != null && item.FromDate.Value.Date >= currentStartDate)
                                    {
                                        currentStartDate = item.FromDate.Value.Date;
                                    }
                                    if (item.UntilDate != null && item.UntilDate.Value.Date <= currentEndDate)
                                    {
                                        currentEndDate = item.UntilDate.Value.Date;
                                    }

                                    // Calculate pause periods within the product's date range
                                    var productPausePeriods = new List<(DateTime pauseStart, DateTime pauseEnd)>();
                                    foreach (var pausePeriod in pausePeriods)
                                    {
                                        var productEffectivePauseStart = pausePeriod.pauseStart > currentStartDate ? pausePeriod.pauseStart : currentStartDate;
                                        var productEffectivePauseEnd = pausePeriod.pauseEnd < currentEndDate ? pausePeriod.pauseEnd : currentEndDate;

                                        if (productEffectivePauseStart <= productEffectivePauseEnd && pausePeriod.pauseStart <= currentEndDate && pausePeriod.pauseEnd >= currentStartDate)
                                        {
                                            productPausePeriods.Add((productEffectivePauseStart, productEffectivePauseEnd));
                                        }
                                    }

                                    currentProductTotalQuarters = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_QUARTER, productPausePeriods);
                                    if (currentProductTotalQuarters == 0)
                                    {
                                        currentProductTotalQuarters = 1;
                                    }
                                }

                                decimal actualQty = item.Qty ?? 0;
                                decimal price = item.PriceExVat ?? 0;
                                price = price * actualQty;

                                orderProduct.Cost = price;
                                orderProduct.Price = price;

                                //then set values from days qty
                                orderProduct.Qty = currentProductTotalQuarters;

                                actualStartDate = currentStartDate;
                                actualEndDate = currentEndDate;
                            }

                            if (!string.IsNullOrEmpty(equipmentInfo))
                            {
                                orderProduct.Comments = $"{equipmentInfo} \n Periode: {actualStartDate.ToString("dd.MM.yyyy")} - {actualEndDate.ToString("dd.MM.yyyy")}. {item.Comments ?? string.Empty}";
                            }
                            else
                            {
                                orderProduct.Comments = $"Periode: {actualStartDate.ToString("dd.MM.yyyy")} - {actualEndDate.ToString("dd.MM.yyyy")}. {item.Comments ?? string.Empty}";
                            }
                        }
                        else
                        {
                            orderProduct.Cost = item.PriceExVat ?? 0;
                            orderProduct.Price = item.PriceExVat ?? 0;
                            //then set values from days qty
                            orderProduct.Qty = item.Qty ?? 0;
                        }
                        if (orderProduct.Qty > 0)
                        {
                            orderProduct.DateUsed = DateTime.Now;

                            //Calculate the currency once as per #26385
                            orderProduct = _orderProductServices.CurrencyCalculationBeforeAdd(orderObj, orderProduct, allCurrencies, defaultCurrencyObj);

                            orderProduct = await orderOverviewServices.AddOrderProductWithWWarehouseDetails(orderProduct, allWarehouses.ToList(), allWarehouseLocations.ToList());

                            orderProduct = await _orderProductRepository.Add(orderProduct);
                            await orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { orderProduct }, null);
                        }
                    }
                }
            }

            return newObj;
        }

        private int removeHolidaysAndWeekendDaysCount(int totalDays, DateTime startDate, DateTime endDate, IEnumerable<Holiday> allHolidays, bool skipHolidays, int skipWeekends)
        {

            var allDatesBetweenStartAndEnd = CommonHelper.GetAllBetweenDates(startDate, endDate);
            //skip holidays in the rental period
            if (skipHolidays)
            {
                var holidaysCount = filterHolidayDates(allDatesBetweenStartAndEnd, allHolidays).Count();

                totalDays = totalDays - holidaysCount;
            }

            //skip weekends in the rental period based on dropdown selection
            if (skipWeekends == Constants.SKIP_WEEKENDS_WEEKENDS)
            {
                // Skip both Saturday and Sunday
                var weekendsCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday).Count();
                totalDays = totalDays - weekendsCount;
            }
            else if (skipWeekends == Constants.SKIP_WEEKENDS_SATURDAY)
            {
                // Skip only Saturday
                var saturdayCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday).Count();
                totalDays = totalDays - saturdayCount;
            }
            else if (skipWeekends == Constants.SKIP_WEEKENDS_SUNDAY)
            {
                // Skip only Sunday
                var sundayCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Sunday).Count();
                totalDays = totalDays - sundayCount;
            }
            // For SKIP_WEEKENDS_NONE (0), no weekend days are skipped

            return totalDays;
        }

        private List<DateTime> filterHolidayDates(List<DateTime> listOfDates, IEnumerable<Holiday> allHolidays)
        {
            //skip holidays in the rental period
            List<DateTime> holydayDatesOnSpecificRange = new List<DateTime>();
            foreach (var item in listOfDates)
            {
                if (allHolidays.Any(x => x.Date.Date == item.Date.Date))
                {
                    holydayDatesOnSpecificRange.Add(item.Date.Date);
                }
            }

            return holydayDatesOnSpecificRange;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Put(
            [FromServices] IDBRepository<OrderOverview> _orderOverviewRepository,
            [FromServices] IDBRepository<OrderProduct> _orderProductRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IDBRepository<RentalSetting> _rentalSettingsRepository,
            [FromServices] IDBRepository<ProductUnit> _productUnitRepository,
            int id, [FromBody] OrderRentalEquipmentProduct obj)
        {
            var newObj = await updateOrderRentalEquipmentProduct(obj);

            if (newObj == null)
            {
                return NotFound();
            }

            if (newObj != null)
            {
                await _orderRentalEquipmentServices.ReCalculateOrderRentalEquipmentPrice(newObj.RentalId);

                //if this has orderoverview and update it
                var orderProducts = await _orderProductRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId != null && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderProducts != null)
                {
                    foreach (var item in orderProducts)
                    {
                        decimal? price = 0;
                        if (newObj.IsRecurring != null && (bool)newObj.IsRecurring)
                        {
                            price = newObj.Qty * newObj.PriceExVat;
                        }
                        else
                        {
                            item.Qty = newObj.Qty ?? 0;
                            price = newObj.PriceExVat;
                        }
                        item.Cost = price;
                        item.Price = price;

                        item.Comments = newObj.Comments;
                        await _orderProductRepository.Update(item);
                    }
                }

                

                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId != null && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderOverviews != null)
                {
                    bool AddQtyToDescription = false;
                    var rentalSettings = await _rentalSettingsRepository.GetSingle(x => x.Id > 0);
                    if (rentalSettings != null)
                    {
                        AddQtyToDescription = rentalSettings.AddQtyToDescription ?? false;
                    }

                    OrderRentalApproval rentalApproval = await _orderRentalApprovalRepository.GetSingle(x => x.OrderRentalEquipmentId == newObj.RentalId && !x.IsApproved);
                    if (rentalApproval == null) rentalApproval = new OrderRentalApproval();

                    foreach (var item in orderOverviews)
                    {

                        decimal? price = 0;
                        string comments = newObj.Comments;
                        if (newObj.IsRecurring != null && (bool)newObj.IsRecurring)
                        {
                            price = newObj.Qty * newObj.PriceExVat;

                            string equipmentInfo = await constructCommentsForRentalRecurringProduct(newObj);
                            DateTime endDate = DateTime.Now;
                            if (rentalApproval.EndDate != null)
                            {
                                endDate = rentalApproval.EndDate.Value;
                            }

                            if (!string.IsNullOrEmpty(equipmentInfo))
                            {
                                comments = $"{equipmentInfo} \n Periode: {rentalApproval.StartDate.Value.ToString("dd.MM.yyyy")} - {endDate.Date.ToString("dd.MM.yyyy")}. {newObj.Comments ?? string.Empty}";
                            }
                            else
                            {
                                comments = $"Periode: {rentalApproval.StartDate.Value.ToString("dd.MM.yyyy")} - {endDate.Date.ToString("dd.MM.yyyy")}. {newObj.Comments ?? string.Empty}";
                            }
                        }
                        else
                        {
                            item.Qty = newObj.Qty != null ? (decimal)newObj.Qty : 0;
                            item.To_Invoice = item.Qty;
                            price = newObj.PriceExVat;
                        }

                        item.Base_Price = price;
                        item.Net_Price = price;
                        item.Comments = comments;

                        item.Number = newObj.ProductNumber;
                        item.Description = newObj.ProductName;

                        if (AddQtyToDescription)
                        {
                            string unitName = "stk";
                            if(item != null && item.Unit_Id != null && item.Unit_Id != 0)
                            {
                                var unitObj = await _productUnitRepository.GetById(item.Unit_Id ?? 0);
                                if(unitObj != null)
                                {
                                    unitName = unitObj.Name;
                                }
                            }
                            // Use newObj.Qty from OrderRentalEquipmentProduct instead of item.Qty
                            item.Description = $"{newObj.ProductName}, {newObj.Qty ?? 0} {unitName}";
                        }

                        var orderOverviewObj = orderOverviewServices.DoAllSummingForOrderOverview(item);
                        await _orderOverviewRepository.Update(orderOverviewObj);
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<string> constructCommentsForRentalRecurringProduct(OrderRentalEquipmentProduct rentalEquipmentProduct)
        {
            var rentalEquipment = await _orderRentalEquipmentRepository.GetById(rentalEquipmentProduct.RentalId);
            string equipmentInfo = string.Empty;
            if (rentalEquipment != null)
            {
                string fabricateModelName = string.Empty;
                var equipmentInfos = new List<string>() { rentalEquipment.Number };

                var tenantDomain = _authServices.GetDomain();
                List<string> tenantsDontWantAllEquipmentData = new List<string>() { "dfbergen_no", "scanlift", "scanliftmaskin_no" };
                List<string> tenantsWantOnlyEquipmentSerialNumber = new List<string>() { "dfgroup_as" };//as asked here #25341
                if (!tenantsDontWantAllEquipmentData.Contains(tenantDomain))//DONT INCLUDEANY EQUIPMENT INFO EXCEPT NUMBER FOR DFRENTAL AS ASKED BY VITALI HERE #19760, on 4.1.2024 Kent also wants the same for scanlift tenant
                {
                    equipmentInfos.Add(rentalEquipment.SerialNumber);

                    var equipmentObj = await _equipmentsRepository.GetById(rentalEquipment.EquipmentId);
                    if (equipmentObj != null)
                    {
                        if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                        {
                            var equipmentFabricateObj = await _equipmentFabricateRepository.GetById((int)equipmentObj.Fabricate_Id);
                            if (equipmentFabricateObj != null)
                            {
                                fabricateModelName = equipmentFabricateObj.Name;
                            }
                        }

                        if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                        {
                            var equipmentModelObj = await _equipmentModelRepository.GetById((int)equipmentObj.Model_Id);
                            if (equipmentModelObj != null)
                            {
                                fabricateModelName = string.IsNullOrEmpty(fabricateModelName) ? equipmentModelObj.Name : $"{fabricateModelName} {equipmentModelObj.Name}";
                            }
                        }

                        if (!string.IsNullOrEmpty(fabricateModelName))
                        {
                            equipmentInfos.Add(fabricateModelName);
                        }

                        if (equipmentObj.Pnr != null && equipmentObj.Pnr > 0)
                        {
                            equipmentInfos.Add(equipmentObj.Pnr.ToString());
                        }
                    }
                }

                equipmentInfos = equipmentInfos.Where(x => !string.IsNullOrEmpty(x)).ToList();
                if (equipmentInfos.Count > 0)
                {
                    if (tenantsDontWantAllEquipmentData.Contains(tenantDomain))//20.6.23 - as asked by Vitali on this task #19127 for this tenant specifically, on 4.1.2024 Kent also wants the same for scanlift tenant
                    {
                        equipmentInfo = $"ID: {String.Join(" \n ", equipmentInfos.ToArray())}";
                    }
                    else
                    {
                        equipmentInfo = $"Maskin: {String.Join(" \n ", equipmentInfos.ToArray())}";
                    }
                }

                if (tenantsWantOnlyEquipmentSerialNumber.Contains(tenantDomain))
                {
                    //AS PER #25341, make the equipmentinfo set with only serial number
                    equipmentInfo = rentalEquipment.SerialNumber;
                }
            }

            return equipmentInfo;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
         [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices,
         int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var rentalId = obj.RentalId;
                await _commonManipulations.Delete(obj);
                await orderRentalEquipmentServices.DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(obj);

                // delete its child rows as well
                var childrenRecords = await _commonManipulations.GetMultiple(x => x.ParentId != null && x.ParentId == obj.Id);
                await _commonManipulations.DeleteMultiple(x => x.ParentId != null && x.ParentId == obj.Id);

                //do the deletion for insurance rows, which are usually the child records
                if (childrenRecords != null && childrenRecords.Any())
                {
                    foreach (var child in childrenRecords)
                    {
                        await orderRentalEquipmentServices.DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(child);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _commonManipulations.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var obj in objs)
                {
                    await _commonManipulations.Delete(obj);

                    // delete its child rows as well
                    var childrenRecords = await _commonManipulations.GetMultiple(x => x.ParentId != null && x.ParentId == obj.Id);
                    await _commonManipulations.DeleteMultiple(x => x.ParentId != null && x.ParentId == obj.Id);

                    await orderRentalEquipmentServices.DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(obj);

                    //do the deletion for insurance rows, which are usually the child records
                    if (childrenRecords != null && childrenRecords.Any())
                    {
                        foreach (var child in childrenRecords)
                        {
                            await orderRentalEquipmentServices.DeleteRentalProductAndReCalculateOrderRentalEquipmentPrice(child);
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
    }
}
