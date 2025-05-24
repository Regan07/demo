using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DTO;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using DigitoolService.Lib.Services;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Text;


namespace DigitoolService.Lib
{
    public class RentalEquipmentProductsResultAndErrors
    {
        public List<RentalEquipmentAndProducts> RentalEquipmentAndProducts { get; set; }
        public List<string> Errors { get; set; }
    }

    public class RentalServicesV2 : IRentalServicesV2
    {
        string baseUrl = string.Empty;
        string openApiSecret = string.Empty;
        string username = string.Empty;
        string password = string.Empty;
        string token = string.Empty;

        private readonly IConfiguration _configuration;

        public RentalServicesV2(IConfiguration configuration)
        {
            _configuration = configuration;

            // Call Digitool Api to sync the orderoverview rows!
            baseUrl = _configuration["APIUrl"];
            openApiSecret = _configuration["OpenAPISecret"];
            username = _configuration["Digitool_Username"];
            password = _configuration["Password"];
        }

        public void CheckForNewRental(Tenant tenant, DateTime todaysDate)
        {
            List<string> errors = new List<string>();
            try
            {
                Log.Info("Checking Rental for : " + tenant.Domain);
                DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                DBRepository<OrderRentalApproval> rentalApprovalRepository = new DBRepository<OrderRentalApproval>(_configuration, tenant);
                var allOrders = orderRepository.GetMultipleWithProjection<DTO_OrderSimpliedModelWithRentalInvoicePeriod>(x => !string.IsNullOrEmpty(x.RentalInvoicePeriod));

                RentalEquipmentModelView modelView = new RentalEquipmentModelView();
                modelView.Secret = openApiSecret;
                modelView.Domain = tenant.Domain;
                var equipmentProductsAndErrors = GetEquipmentProductsForInvoice(tenant, allOrders, todaysDate);
                modelView.RentalAndProducts = equipmentProductsAndErrors.RentalEquipmentAndProducts;

                errors = equipmentProductsAndErrors.Errors;

                if(errors == null)
                {
                    errors = new List<string>();
                }

                if (modelView.RentalAndProducts != null && modelView.RentalAndProducts.Count > 0)
                {
                    UserModel userModel = new UserModel();
                    userModel.UserName = username;
                    userModel.Password = password;
                    userModel.CustomerDomain = tenant.CustomerSubDomain;

                    Log.Info("Uer creds : " + JsonConvert.SerializeObject(userModel));

                    ServiceCallHelper<AuthResponse> authResponse = new ServiceCallHelper<AuthResponse>(baseUrl, $"api/auth", null, userModel, false);
                    if (authResponse.Response != null)
                    {
                        try
                        {
                            string token = authResponse.Response.token;
                            var url = $"api/orderoverview/create_orderoverview_from_rental";
                            ServiceCallHelper<bool> serviceCall = new ServiceCallHelper<bool>(baseUrl, url, token, modelView, false);
                            if (serviceCall.Response)
                            {
                                foreach (var item in modelView.RentalAndProducts)
                                {
                                    OrderRentalApproval rentalApproval = rentalApprovalRepository.GetSingle(x => x.OrderRentalEquipmentId == item.OrderRentalEquipment.Id && !x.IsApproved);
                                    if (rentalApproval == null)
                                    {
                                        rentalApproval = new OrderRentalApproval();
                                        rentalApproval.StartDate = item.StartDate;
                                        rentalApproval.EndDate = item.EndDate;
                                        rentalApproval.InvoiceDate = DateTime.Now.Date;
                                        rentalApproval.CreatedOn = DateTime.Now.Date;
                                        rentalApproval.OrderRentalEquipmentId = item.OrderRentalEquipment.Id;
                                        rentalApproval.Days = item.Days;
                                        rentalApproval.RecurringPeriodCount = item.RecurringRentalPeriod;
                                        rentalApprovalRepository.Add(rentalApproval);
                                    }
                                    else
                                    {
                                        rentalApproval.InvoiceDate = DateTime.Now.Date;
                                        rentalApproval.CreatedOn = DateTime.Now.Date;
                                        rentalApproval.EndDate = item.EndDate;
                                        rentalApproval.RecurringPeriodCount = item.RecurringRentalPeriod;
                                        rentalApproval.Days = (rentalApproval.Days ?? 0) + (item.Days ?? 0);
                                        rentalApprovalRepository.Update(rentalApproval);//do only update
                                    }
                                }
                                Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                            }
                            else
                            {
                                Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Failed to sync the rental");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error(ex.ToString());
                            errors.Add(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string error = $"Tenant: {tenant.Domain}, CheckForNewRental() - {ex.ToString()}";
                Log.Info(error);
                errors.Add(error);
            }

            if(errors != null && errors.Count > 0)
            {
                string body = string.Join(Environment.NewLine, errors);
                SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
                var smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration(tenant);

                var peopleToNotifyOnRentalIssues = _configuration["PeopleToNotifyOnRentalIssues"];
                var toAddressesToNotifyIssues = peopleToNotifyOnRentalIssues.Split(';').ToList();

                string envName = _configuration["EnvName"];

                MailSender.SendMailAsync(smtpConfiguration, "noreply@avalia.no", toAddressesToNotifyIssues, null, null, $"Critical: {envName} :: {tenant.Domain} - Rental Issue", body, null);
            }
        }

        private RentalEquipmentProductsResultAndErrors GetEquipmentProductsForInvoice(Tenant tenant, List<DTO_OrderSimpliedModelWithRentalInvoicePeriod> allOrders, DateTime todaysDate)
        {
            RentalEquipmentProductsResultAndErrors rentalEquipmentProductsResultAndErrors = new RentalEquipmentProductsResultAndErrors();
            List<string> errors = new List<string>(); 
            try
            {

                //string dbName = tenant.DBName;
                DBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository = new DBRepository<RentalPauseAndResume>(_configuration, tenant);
                DBRepository<OrderRentalEquipment> orderRentalEquipmentRepository = new DBRepository<OrderRentalEquipment>(_configuration, tenant);
                DBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductsRepository = new DBRepository<OrderRentalEquipmentProduct>(_configuration, tenant);
                DBRepository<PricePeriodForRental> pricePeriodRentalRepository = new DBRepository<PricePeriodForRental>(_configuration, tenant);
                DBRepository<OrderRentalApproval> rentalApprovalRepository = new DBRepository<OrderRentalApproval>(_configuration, tenant);
                DBRepository<EquipmentFabricate> equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, tenant);
                DBRepository<EquipmentModel> equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, tenant);
                DBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(_configuration, tenant);
                DBRepository<Holiday> holidays = new DBRepository<Holiday>(_configuration, tenant);
                DBRepository<OrderOverview> orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);

                var allEquipmentFabricates = equipmentFabricateRepository.GetAll();
                var allEquipmentModels = equipmentModelRepository.GetAll();
                var allEquipments = equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithFabricateAndModelAndPnr>();

                var allOrderRentalApprovalList = rentalApprovalRepository.GetAll();

                var allHolidays = holidays.GetAll();

                List<RentalEquipmentAndProducts> toBeInvoicedProducts = new List<RentalEquipmentAndProducts>();

                var allRentalEquipments = orderRentalEquipmentRepository.GetMultiple(x => x.RentStart != null && x.RentStart.Value <= DateTime.Now && (x.IsPaused == null || x.IsPaused == false));
                // &&
               // (x.RentEnd == null
               //     || (x.RentEnd != null && DbFunctions.TruncateTime(x.RentEnd) <= DbFunctions.TruncateTime(DateTime.Now))
               //     || (x.RentEnd != null && DbFunctions.TruncateTime(x.RentEnd) >= DbFunctions.TruncateTime(DateTime.Now)))

                var createdApprovalProducts = allOrderRentalApprovalList.Select(x => x.OrderRentalEquipmentId).ToList();

                var rentalEquipmentIds = allRentalEquipments.Select(x => x.Id).ToList();
                var allRentalPauseResumeData = rentalResumeAndPauseRepository.GetMultiple(x => rentalEquipmentIds.Contains(x.OrderRentalEquipmentId));

                var allRentalEquipmentProducts = orderRentalEquipmentProductsRepository.GetMultiple(x => (!x.IsInvoiced || (x.IsRecurring != null && (bool)x.IsRecurring))
                                                    && rentalEquipmentIds.Contains(x.RentalId));

                Log.Info($"GetEquipmentProductsForInvoice() => Found rental equipments : {allRentalEquipments.Count()}");

                foreach (var rentalEquipment in allRentalEquipments)
                {
                    try
                    {
                        var orderObj = allOrders.Find(x => x.Id == rentalEquipment.OrderId);
                        if (orderObj != null)
                        {
                            RentalEquipmentAndProducts rentalEquipmentAndProducts = new RentalEquipmentAndProducts();
                            rentalEquipmentAndProducts.OrderRentalEquipment = new OrderRentalEquipment();
                            rentalEquipmentAndProducts.OrderRentalEquipmentProducts = new List<OrderRentalEquipmentProductModel>();

                            var rentalProducts = allRentalEquipmentProducts.Where(x => x.RentalId == rentalEquipment.Id).ToList();

                            string invoicePeriod = orderObj.RentalInvoicePeriod;
                            DateTime startDate = todaysDate.Date;
                            DateTime endDate = todaysDate.Date;
                            bool canAdd = false;
                            int totalDays = 0;

                            var rentalApproval = allOrderRentalApprovalList.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id).OrderByDescending(x => x.EndDate).FirstOrDefault();

                            switch (invoicePeriod)
                            {
                                case Constants.ORDER_RENTAL_PERIOD_1_LAST:
                                    {
                                        Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_1_LAST} : Before Calculation");
                                        // DateTime firstOfThisMonth = new DateTime(todaysDate.Year, todaysDate.Month, 1);

                                        //what is supposed to be the last invoice date for this invoice period/style ?
                                        //this is "monthly" invoicing, so if today is the current month's last date or last month's last date would be the last invoicable date

                                        DateTime lastDateOfThisMonth = new DateTime(todaysDate.Year, todaysDate.Month, DateTime.DaysInMonth(todaysDate.Year, todaysDate.Month));

                                        DateTime invoiceableEndDate = lastDateOfThisMonth;

                                        //since the invoice proposal should be created exactly on month's last date, check if today is the month's last date, if not then take last month's last date
                                        if (invoiceableEndDate.Date != todaysDate.Date)
                                        {
                                            DateTime lastMonth = todaysDate.AddMonths(-1);

                                            DateTime lastMonthsLastDate = new DateTime(lastMonth.Year, lastMonth.Month, DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month));
                                            invoiceableEndDate = lastMonthsLastDate;
                                        }

                                        RentalDetailsView detailsView = calculateInvoiceableDatesAndTotalNumbersOfDays(allOrderRentalApprovalList, rentalEquipment, rentalApproval, invoiceableEndDate, todaysDate.Date);
                                        canAdd = detailsView.CanAdd;
                                        startDate = detailsView.StartDate;
                                        endDate = detailsView.EndDate;
                                        totalDays = detailsView.TotalDays;

                                        Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_1_LAST} : After Calculation");
                                        break;
                                    }
                                case Constants.ORDER_RENTAL_PERIOD_16_15:
                                    {
                                        DateTime fiteenthOfCurrentMonth = new DateTime(todaysDate.Year, todaysDate.Month, 15);

                                        DateTime invoiceableEndDate = fiteenthOfCurrentMonth;

                                        //if today is less than curren month's 15, then take last month's 15
                                        if (invoiceableEndDate.Date > todaysDate.Date)
                                        {
                                            DateTime lastMonth = todaysDate.AddMonths(-1);

                                            DateTime fiteenthOfLastMonth = new DateTime(lastMonth.Year, lastMonth.Month, 15);
                                            invoiceableEndDate = fiteenthOfLastMonth;
                                        }

                                        RentalDetailsView detailsView = calculateInvoiceableDatesAndTotalNumbersOfDays(allOrderRentalApprovalList, rentalEquipment, rentalApproval, invoiceableEndDate, todaysDate.Date);
                                        canAdd = detailsView.CanAdd;
                                        startDate = detailsView.StartDate;
                                        endDate = detailsView.EndDate;
                                        totalDays = detailsView.TotalDays;

                                        break;
                                    }
                                case Constants.ORDER_RENTAL_PERIOD_MON_LAST_SUN:
                                    {
                                        Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_MON_LAST_SUN} : Before Calculation");

                                        DateTime lastSundayOfCurrentMonth = GetLastDayOfWeekOfMonth(todaysDate.Month, todaysDate.Year, DayOfWeek.Sunday);

                                        DateTime invoiceableEndDate = lastSundayOfCurrentMonth;

                                        //if today is less than this month's last sunday, then take last month's last sunday
                                        if (invoiceableEndDate.Date > todaysDate.Date)
                                        {
                                            DateTime lastMonth = todaysDate.AddMonths(-1);

                                            DateTime lastSundayOfLastMonth = GetLastDayOfWeekOfMonth(lastMonth.Month, lastMonth.Year, DayOfWeek.Sunday);
                                            invoiceableEndDate = lastSundayOfLastMonth;
                                        }

                                        RentalDetailsView detailsView = calculateInvoiceableDatesAndTotalNumbersOfDays(allOrderRentalApprovalList, rentalEquipment, rentalApproval, invoiceableEndDate, todaysDate.Date);
                                        canAdd = detailsView.CanAdd;
                                        startDate = detailsView.StartDate;
                                        endDate = detailsView.EndDate;
                                        totalDays = detailsView.TotalDays;

                                        Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_MON_LAST_SUN} : After Calculation");
                                        break;
                                    }
                                case Constants.ORDER_RENTAL_PERIOD_AT_THE_END:
                                    {
                                        if (rentalEquipment.RentEnd != null)
                                        {
                                            Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_AT_THE_END} : Before Calculation");
                                            DateTime startDateOfRent = rentalEquipment.RentStart.Value;
                                            DateTime endDateLocal = rentalEquipment.RentEnd.Value;

                                            DateTime currentDate = todaysDate.Date;

                                            if (endDateLocal.Date < todaysDate)
                                            {
                                                currentDate = endDateLocal.Date;
                                            }

                                            if (startDateOfRent.Date <= currentDate && rentalEquipment.RentEnd != null && endDateLocal.Date <= currentDate)
                                            {
                                                // at the end the rental: get the products
                                                canAdd = true;
                                                startDate = startDateOfRent;
                                                endDate = endDateLocal;
                                            }

                                            DateTime invoiceableEndDate = endDateLocal;

                                            RentalDetailsView detailsView = calculateInvoiceableDatesAndTotalNumbersOfDays(allOrderRentalApprovalList, rentalEquipment, rentalApproval, invoiceableEndDate, todaysDate.Date);
                                            canAdd = detailsView.CanAdd;
                                            startDate = detailsView.StartDate;
                                            endDate = detailsView.EndDate;
                                            totalDays = detailsView.TotalDays;
                                            Log.Info($"GetEquipmentProductsForInvoice() => {Constants.ORDER_RENTAL_PERIOD_AT_THE_END} : After Calculation");
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }

                            //Log.Info($"GetEquipmentProductsForInvoice() => Period calculations done");

                            bool isOnlyForLateEntryOneTimePaymentProduct = false;
                            List<int> lateEntryRentalProductIdsTobeApproved = new List<int>();
                            if(!canAdd && rentalEquipment.RentEnd != null && rentalEquipment.RentEnd.Value.Date < DateTime.Today.Date)
                                //if canadd is false and rental is also in past, check if there are any uninvoiced one time paid products
                            {
                                Log.Info("Coming inside the block to check for uninvoiced rows in ended Rental");

                                //when system says it cannot add this, just check if there is any uninvoiced onetime payment product, then in that scenario it has to create a new proposal as per #21646
                                var uninvoicedOneTimePaymentProducts = rentalProducts.Where(x => x.RentalId == rentalEquipment.Id && !x.IsInvoiced && (x.IsRecurring == null || x.IsRecurring == false));
                                if(uninvoicedOneTimePaymentProducts != null && uninvoicedOneTimePaymentProducts.Count() > 0)
                                {
                                    Log.Info("Found uninvoicedOneTimePaymentProducts, count = " + uninvoicedOneTimePaymentProducts.Count());
                                    foreach (var uninvoicedOneTimePaymentProduct in uninvoicedOneTimePaymentProducts)
                                    {
                                        var respectiveOrderoverviewObj = orderOverviewRepository.GetSingle(x => x.EquipmentRentalProductId == uninvoicedOneTimePaymentProduct.Id);
                                        if(respectiveOrderoverviewObj == null)
                                        {
                                            //if only the rental product has not been added to orderoverview then include it.
                                            canAdd = true;
                                            isOnlyForLateEntryOneTimePaymentProduct = true;
                                            startDate = todaysDate.Date;
                                            if(rentalApproval != null && rentalApproval.EndDate != null)
                                            {
                                                startDate = rentalApproval.EndDate.Value.Date;
                                            }
                                            endDate = DateTime.Now;
                                            lateEntryRentalProductIdsTobeApproved.Add(uninvoicedOneTimePaymentProduct.Id);
                                        }
                                    }
                                }
                            }

                            if (
                                (canAdd && !allOrderRentalApprovalList.Any(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.EndDate != null && x.EndDate.Value.Date == endDate.Date)) 
                                || (isOnlyForLateEntryOneTimePaymentProduct && lateEntryRentalProductIdsTobeApproved.Count > 0) 
                                )
                            {
                                rentalEquipmentAndProducts.StartDate = startDate;
                                rentalEquipmentAndProducts.EndDate = endDate;

                                // check for pause and resume information subtract the days
                                var pauseForRental = allRentalPauseResumeData.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.PausedOn != null).OrderBy(x => x.PausedOn).ToList();
                                var pausedDays = 0;
                                foreach (var pauseData in pauseForRental)
                                {
                                    var pausedAt = pauseData.PausedOn;
                                    var resumedAt = pauseData.ResumedOn != null ? (DateTime)pauseData.ResumedOn : DateTime.Now.Date;
                                    pausedDays += ((resumedAt - pausedAt).Days + 1);
                                }
                                totalDays = totalDays - pausedDays;

                                var skipHolidays = rentalEquipment.SkipHolidays != null && (bool)rentalEquipment.SkipHolidays;
                                var skipWeekends = rentalEquipment.SkipWeekends != null && (bool)rentalEquipment.SkipWeekends;

                                totalDays = removeHolidaysAndWeekendDaysCount(totalDays, startDate, endDate, allHolidays, skipHolidays, skipWeekends);


                                decimal totalMonths = CommonHelper.GetQtyForRental(startDate, endDate, Constants.RENTAL_PRICE_PERIOD_MONTH);
                                if (totalMonths == 0)
                                {
                                    totalMonths = 1;
                                }

                                decimal totalWeeks = CommonHelper.GetQtyForRental(startDate, endDate, Constants.RENTAL_PRICE_PERIOD_WEEK);
                                if (totalWeeks == 0)
                                {
                                    totalWeeks = 1;
                                }

                                int totalApprovedApprovalsSoFarCreatedForThisRental = allOrderRentalApprovalList.Where(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.IsApproved).Count();

                                rentalEquipmentAndProducts.OrderRentalEquipment = rentalEquipment;
                                var rentalOverviewProducts = JsonConvert.SerializeObject(rentalProducts);
                                var deserializedProducts = JsonConvert.DeserializeObject<List<OrderRentalEquipmentProductModel>>(rentalOverviewProducts);
                                var toBeAddedInvoicedProducts = new List<OrderRentalEquipmentProductModel>();
                                if (deserializedProducts != null)
                                {
                                    foreach (var product in deserializedProducts)
                                    {
                                        if (!isOnlyForLateEntryOneTimePaymentProduct && product.IsRecurring != null && (bool)product.IsRecurring)
                                        {
                                            string fabricateModelName = string.Empty;
                                            var equipmentInfos = new List<string>() { rentalEquipment.Number };

                                            List<string> tenantsDontWantAllEquipmentData = new List<string>() { "dfbergen_no", "scanlift", "scanliftmaskin_no" };
                                            List<string> tenantsWantOnlyEquipmentSerialNumber = new List<string>() { "dfgroup_as" };//as asked here #24667


                                            if (!tenantsDontWantAllEquipmentData.Contains(tenant.Domain))//DONT INCLUDE ANY EQUIPMENT INFO EXCEPT NUMBER FOR DFRENTAL AS ASKED BY VITALI HERE #19760, on 4.1.2024 Kent also wants the same for scanlift tenant
                                            {
                                                equipmentInfos.Add(rentalEquipment.SerialNumber);

                                                var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == rentalEquipment.EquipmentId);
                                                if (equipmentObj != null)
                                                {
                                                    if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                                                    {
                                                        var equipmentFabricateObj = allEquipmentFabricates.FirstOrDefault(x => x.Id == equipmentObj.Fabricate_Id);
                                                        if (equipmentFabricateObj != null)
                                                        {
                                                            fabricateModelName = equipmentFabricateObj.Name;
                                                        }
                                                    }

                                                    if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                                                    {
                                                        var equipmentModelObj = allEquipmentModels.FirstOrDefault(x => x.Id == equipmentObj.Model_Id);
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
                                            string equipmentInfo = string.Empty;
                                            if (equipmentInfos.Count > 0)
                                            {
                                                if (tenantsDontWantAllEquipmentData.Contains(tenant.Domain))//20.6.23 - as asked by Vitali on this task #19127 for this tenant specifically, on 4.1.2024 Kent also wants the same for scanlift tenant
                                                {
                                                    equipmentInfo = $"ID: {String.Join(" \n ", equipmentInfos.ToArray())}";
                                                }
                                                else
                                                {
                                                    equipmentInfo = $"Maskin: {String.Join(" \n ", equipmentInfos.ToArray())}";
                                                }
                                            }

                                            if (tenantsWantOnlyEquipmentSerialNumber.Contains(tenant.Domain))
                                            {
                                                //AS PER #25341, make the equipmentinfo set with only serial number
                                                equipmentInfo = rentalEquipment.SerialNumber;
                                            }

                                            DateTime currentStartDate = startDate;

                                            //if the product has never been invoiced before, then it means it is newly added now, so take its or the Rental's start date as the start in this scenario
                                            if(!product.IsInvoiced && totalApprovedApprovalsSoFarCreatedForThisRental > 0)
                                            {
                                                //this means there had been some approvals created already, but this product was never been invoiced, so it should be invoiced from the beginning
                                                if(rentalEquipment.RentStart != null)
                                                {
                                                    currentStartDate = rentalEquipment.RentStart.Value;
                                                }
                                            }

                                            DateTime currentEndDate = endDate;

                                            switch (product.PricePeriod)
                                            {

                                                case Constants.RENTAL_PRICE_PERIOD_DAY:
                                                    {
                                                        int currentProductTotalDays = totalDays;
                                                        if (product.FromDate != null || product.UntilDate != null)
                                                        {
                                                            if (product.FromDate != null && product.FromDate.Value.Date >= currentStartDate)
                                                            {
                                                                currentStartDate = product.FromDate.Value.Date;
                                                            }
                                                            if (product.UntilDate != null && product.UntilDate.Value.Date <= endDate)
                                                            {
                                                                currentEndDate = product.UntilDate.Value.Date;
                                                            }

                                                            currentProductTotalDays = (((currentEndDate - currentStartDate).Days + 1) - pausedDays);

                                                            currentProductTotalDays = removeHolidaysAndWeekendDaysCount(currentProductTotalDays, currentStartDate, currentEndDate, allHolidays, skipHolidays, skipWeekends);
                                                        }

                                                        //first calculate price with actual qty
                                                        decimal actualQty = (decimal)(product.Qty ?? 0);
                                                        decimal price = product.PriceExVat ?? 0;
                                                        price = price * actualQty;

                                                        //then set values from days qty
                                                        product.PriceExVat = price;
                                                        product.Qty = currentProductTotalDays;
                                                    }
                                                    break;
                                                case Constants.RENTAL_PRICE_PERIOD_WEEK:
                                                    {
                                                        decimal currentProductTotalWeeks = totalWeeks;
                                                        if (product.FromDate != null || product.UntilDate != null)
                                                        {
                                                            if (product.FromDate != null && product.FromDate.Value.Date >= currentStartDate)
                                                            {
                                                                currentStartDate = product.FromDate.Value.Date;
                                                            }
                                                            if (product.UntilDate != null && product.UntilDate.Value.Date <= endDate)
                                                            {
                                                                currentEndDate = product.UntilDate.Value.Date;
                                                            }

                                                            currentProductTotalWeeks = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_WEEK);
                                                            if (currentProductTotalWeeks == 0)
                                                            {
                                                                currentProductTotalWeeks = 1;
                                                            }
                                                        }

                                                        //first calculate price with actual qty
                                                        decimal actualQty = product.Qty ?? 0;
                                                        decimal price = product.PriceExVat ?? 0;
                                                        price = price * actualQty;

                                                        //then set values from days qty
                                                        product.PriceExVat = price;
                                                        product.Qty = currentProductTotalWeeks;
                                                    }
                                                    break;
                                                case Constants.RENTAL_PRICE_PERIOD_MONTH:
                                                    {
                                                        decimal currentProductTotalMonths = totalMonths;
                                                        if (product.FromDate != null || product.UntilDate != null)
                                                        {
                                                            if (product.FromDate != null && product.FromDate.Value.Date >= currentStartDate)
                                                            {
                                                                currentStartDate = product.FromDate.Value.Date;
                                                            }
                                                            if (product.UntilDate != null && product.UntilDate.Value.Date <= endDate)
                                                            {
                                                                currentEndDate = product.UntilDate.Value.Date;
                                                            }

                                                            currentProductTotalMonths = CommonHelper.GetQtyForRental(currentStartDate, currentEndDate, Constants.RENTAL_PRICE_PERIOD_MONTH);
                                                            if (currentProductTotalMonths == 0)
                                                            {
                                                                currentProductTotalMonths = 1;
                                                            }
                                                        }

                                                        //first calculate price with actual qty
                                                        decimal actualQty = product.Qty ?? 0;
                                                        decimal price = product.PriceExVat ?? 0;
                                                        price = price * actualQty;

                                                        //then set values from days qty
                                                        product.PriceExVat = price;
                                                        product.Qty = currentProductTotalMonths;
                                                    }
                                                    break;
                                            }

                                            string comments = string.IsNullOrEmpty(product.Comments) ? string.Empty : "\n" + product.Comments;

                                            if (!string.IsNullOrEmpty(equipmentInfo))
                                            {
                                                product.Comments = $"{equipmentInfo} \n Periode: {currentStartDate.ToString("dd.MM.yyyy")} - {currentEndDate.ToString("dd.MM.yyyy")}. {comments}";
                                            }
                                            else
                                            {
                                                product.Comments = $"Periode: {currentStartDate.ToString("dd.MM.yyyy")} - {currentEndDate.ToString("dd.MM.yyyy")}. {comments}";
                                            }
                                            

                                            if (product.Qty > 0 && currentEndDate >= currentStartDate)
                                            {
                                                toBeAddedInvoicedProducts.Add(product);
                                            }
                                        }
                                        else
                                        {
                                            if(isOnlyForLateEntryOneTimePaymentProduct)
                                            {
                                                if(lateEntryRentalProductIdsTobeApproved != null && lateEntryRentalProductIdsTobeApproved.Contains(product.Id))
                                                {
                                                    toBeAddedInvoicedProducts.Add(product);
                                                }
                                            }
                                            else
                                            {
                                                toBeAddedInvoicedProducts.Add(product);
                                            }
                                        }
                                    }
                                    if (toBeAddedInvoicedProducts.Count > 0)
                                    {

                                        if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_MONTH)
                                        {
                                            rentalEquipmentAndProducts.Days = totalMonths;
                                        }
                                        else if (rentalEquipment.RentalPeriod == Constants.RENTAL_PRICE_PERIOD_WEEK)
                                        {
                                            rentalEquipmentAndProducts.Days = totalWeeks;
                                        }
                                        else
                                        {
                                            rentalEquipmentAndProducts.Days = totalDays;
                                        }

                                        rentalEquipmentAndProducts.OrderRentalEquipmentProducts.AddRange(toBeAddedInvoicedProducts);
                                        toBeInvoicedProducts.Add(rentalEquipmentAndProducts);
                                    }
                                }
                            }

                            Log.Info($"GetEquipmentProductsForInvoice() => DONE!");
                        }
                    }
                    catch (Exception ex)
                    {
                        string error = $"Tenant: {tenant.Domain}, GetEquipmentProductsForInvoice() {ex.ToString()}, EquipmentRentalInfo: {JsonConvert.SerializeObject(rentalEquipment)}";
                        Log.Error(error);
                        errors.Add(error);
                    }
                }
                rentalEquipmentProductsResultAndErrors.RentalEquipmentAndProducts = toBeInvoicedProducts;
            }
            catch (Exception ex)
            {
                string error = $"Tenant: {tenant.Domain}, GetEquipmentProductsForInvoice() ${ex.ToString()}";
                Log.Error(error);
                errors.Add(error);
            }
            rentalEquipmentProductsResultAndErrors.Errors = errors;
            return rentalEquipmentProductsResultAndErrors;
        }

        public DateTime GetLastDayOfWeekOfMonth(int month, int year, DayOfWeek targetDayOfWeek)
        {
            DateTime lastDayOfMonth = new DateTime(year, month, DateTime.DaysInMonth(year, month));
            DayOfWeek lastDayOfWeek = lastDayOfMonth.DayOfWeek;
            int difference = targetDayOfWeek - lastDayOfWeek;
            if (difference > 0)
            {
                difference -= 7;
            }
            return lastDayOfMonth.AddDays(difference);
        }

        private int removeHolidaysAndWeekendDaysCount(int totalDays, DateTime startDate, DateTime endDate, List<Holiday> allHolidays, bool skipHolidays, bool skipWeekends)
        {

            var allDatesBetweenStartAndEnd = CommonHelper.GetAllBetweenDates(startDate, endDate);
            //skip holidays in the rental period
            if (skipHolidays)
            {
                var holidaysCount = filterHolidayDates(allDatesBetweenStartAndEnd, allHolidays).Count();

                totalDays = totalDays - holidaysCount;
            }

            //skip weekends in the rental period
            if (skipWeekends)
            {
                var weekendsCount = allDatesBetweenStartAndEnd.Where(d => d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday).Count();

                totalDays = totalDays - weekendsCount;
            }


            return totalDays;
        }

        private List<DateTime> filterHolidayDates(List<DateTime> listOfDates, List<Holiday> allHolidays)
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

        private RentalDetailsView calculateInvoiceableDatesAndTotalNumbersOfDays(
            List<OrderRentalApproval> allOrderRentalApprovalList,
            OrderRentalEquipment rentalEquipment,
            OrderRentalApproval rentalApproval,
            DateTime invoiceableEndDate,
            DateTime todayDate)
        {
            Log.Info($"calculateTotalNumbersOnDays() => : Before calculation...");
            RentalDetailsView detailsView = new RentalDetailsView();

            //if Rentals' end date is lesser than invoiceableEndDate then take that or if the Rental end date is lesser than today's date take that
            if (rentalEquipment.RentEnd != null && (rentalEquipment.RentEnd.Value.Date < invoiceableEndDate.Date || rentalEquipment.RentEnd.Value.Date <= todayDate))
            {
                invoiceableEndDate = rentalEquipment.RentEnd.Value.Date;
            }

            //check if there exists any approval with same end date
            DateTime invoiceableStartDate = rentalEquipment.RentStart.Value.Date;

            //if there exists any approval (the last approval) then take it's next day as the invoiceablestart date, also check if the rental end date is lesser than that approval's end date
            if (rentalApproval != null && rentalApproval.EndDate != null && invoiceableStartDate <= rentalApproval.EndDate)
            {
                invoiceableStartDate = rentalApproval.EndDate.Value.AddDays(1);
            }

            if (invoiceableStartDate <= invoiceableEndDate)
            {
                bool isSameExists = allOrderRentalApprovalList.Any(x => x.OrderRentalEquipmentId == rentalEquipment.Id && x.EndDate != null && x.EndDate.Value.Date == invoiceableEndDate.Date);
                if (!isSameExists)
                {
                    detailsView.CanAdd = true;
                    detailsView.StartDate = invoiceableStartDate;
                    detailsView.EndDate = invoiceableEndDate;
                }

                detailsView.TotalDays = (invoiceableEndDate - invoiceableStartDate).Days + 1;
            }

            Log.Info($"calculateTotalNumbersOnDays() => : After calculation...");
            return detailsView;
        }

        public void CreateNewInvoice(Tenant tenant)
        {

            SmtpMailboxServices smtpMailboxServices = new SmtpMailboxServices(_configuration);
            var smtpConfiguration = smtpMailboxServices.GetSmtpConfiguration(tenant);

            var peopleToNotifyOnRentalIssues = _configuration["PeopleToNotifyOnRentalIssues"];
            var toAddressesToNotifyIssues = peopleToNotifyOnRentalIssues.Split(';').ToList();

            try
            {

                DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                DBRepository<OrderOverview> orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, tenant);
                DBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(_configuration, tenant);
                DBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<InvoiceSetting> invoiceSettingsRepository = new DBRepository<InvoiceSetting>(_configuration, tenant);
                DBRepository<OrderRentalEquipment> orderRentalEquipmentRepository = new DBRepository<OrderRentalEquipment>(_configuration, tenant);
                DBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepository = new DBRepository<OrderRentalEquipmentProduct>(_configuration, tenant);
                DBRepository<OrderRentalApproval> orderRentalApprovalRepository = new DBRepository<OrderRentalApproval>(_configuration, tenant);
                DBRepository<User> usersRepository = new DBRepository<User>(_configuration, tenant);

                CommonSetting commonSetting = new CommonSetting();

                UserModel userModel = new UserModel();
                userModel.UserName = username;
                userModel.Password = password;
                userModel.CustomerDomain = tenant.CustomerSubDomain;
                // Get access token!
                ServiceCallHelper<AuthResponse> authResponse = new ServiceCallHelper<AuthResponse>(baseUrl, $"api/auth", null, userModel, false);
                if (authResponse.Response != null)
                {

                    var allOrderRentalApproval = orderRentalApprovalRepository.GetMultiple(x => x.IsApproved && (x.IsInvoiced == null || !(bool)x.IsInvoiced)
                                                                                                    && x.InvoiceDate != null && x.InvoiceDate.Value <= DateTime.Now);
                    var allOrderRentalEquipment = orderRentalEquipmentRepository.GetAll();
                    var allOrderOverview = orderOverviewRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelWith_InvoiceId_And_EquipmentRentalId>();
                    var allEquipmentRentalProducts = orderRentalEquipmentProductRepository.GetAll();

                    var allUsers = usersRepository.GetAll();

                    token = authResponse.Response.token;
                    commonSetting = authResponse.Response.commonsetting;

                    List<RentalApprovalAndRentalEquipmentWithOrderId> rentalApprovalAndEquipmentWithOrders = new List<RentalApprovalAndRentalEquipmentWithOrderId>();

                    foreach (var rentalApproval in allOrderRentalApproval)
                    {
                        var equipmentRental = allOrderRentalEquipment.FirstOrDefault(x => x.Id == rentalApproval.OrderRentalEquipmentId);
                        if (equipmentRental != null)
                        {
                            RentalApprovalAndRentalEquipmentWithOrderId obj = new RentalApprovalAndRentalEquipmentWithOrderId();
                            obj.OrderId = equipmentRental.OrderId;
                            obj.OrderRentalApproval = rentalApproval;
                            obj.OrderRentalEquipment = equipmentRental;
                            rentalApprovalAndEquipmentWithOrders.Add(obj);
                        }
                    }

                    var groupedByOrderList = rentalApprovalAndEquipmentWithOrders.GroupBy(x => x.OrderId);

                    var orderIds = rentalApprovalAndEquipmentWithOrders.Select(x => x.OrderId).ToList();

                    var allOrders = orderRepository.GetMultiple(x => orderIds.Contains(x.Id));


                    foreach (var rentalApprovalGroupedByOrder in groupedByOrderList)
                    {
                        try
                        {
                            MultipleIntIds ids = new MultipleIntIds();
                            ids.ids = new List<int>();
                            ids.approvalIds = new List<int>();

                            List<int?> invoicableEquipmentProductIds = new List<int?>();
                            List<DateTime> invoiceDates = new List<DateTime>();
                            foreach (var item in rentalApprovalGroupedByOrder)
                            {
                                var equipmentRental = item.OrderRentalEquipment;

                                var rentalInvoicableRows = allOrderOverview.Where(x => (x.Invoice_Id == null || x.Invoice_Id == 0) && x.EquipmentRentalId != null && x.EquipmentRentalId == equipmentRental.Id);
                                var currentInvoicableEquipmentProductIds = rentalInvoicableRows.Select(x => x.EquipmentRentalProductId).ToList();
                                invoicableEquipmentProductIds.AddRange(currentInvoicableEquipmentProductIds);

                                var invoicableIds = rentalInvoicableRows.Select(x => x.Id);

                                ids.ids.AddRange(invoicableIds.ToList());

                                if (ids.InvoiceDate == null && item.OrderRentalApproval != null && item.OrderRentalApproval.InvoiceDate != null)
                                {
                                    invoiceDates.Add(item.OrderRentalApproval.InvoiceDate.Value);
                                }
                            }
                            ids.InvoiceDate = invoiceDates.OrderByDescending(x => x).FirstOrDefault();

                            var approvalIdList = rentalApprovalGroupedByOrder.Where(x => x.OrderRentalApproval != null && x.OrderRentalApproval.Id > 0).Select(x => x.OrderRentalApproval.Id).ToList();
                            ids.approvalIds.AddRange(approvalIdList);

                            //22.2.2024 : also include the other orderlines from order as requested in #21444
                            var allInvoiceableLinesFromCurrentOrder = allOrderOverview.Where(x => x.Order_Id == rentalApprovalGroupedByOrder.Key && (x.Invoice_Id == null || x.Invoice_Id == 0));
                            List<int> allInvoiceableLinesIdsFromCurrentOrder = new List<int>();
                            if (allInvoiceableLinesFromCurrentOrder != null && allInvoiceableLinesFromCurrentOrder.Any())
                            {
                                ids.ids.AddRange(allInvoiceableLinesFromCurrentOrder.Select(x => x.Id));
                            }

                            if (ids.ids != null && ids.ids.Count > 0)
                            {
                                // To create new invoice!
                                // create_invoice_from_order, save_orderlines_and_create_invoice (choose one or create one on API)
                                ServiceCallHelper<InvoiceResponseModel> createInvoiceService = new ServiceCallHelper<InvoiceResponseModel>(baseUrl, $"api/invoices/create_invoice_from_order_for_rental/{rentalApprovalGroupedByOrder.Key}", token, ids, false);
                                Log.Info("response from invoice creation: " + JsonConvert.SerializeObject(createInvoiceService.Response));
                                if (createInvoiceService.Response != null)
                                {
                                    InvoiceResponseModel invoice = createInvoiceService.Response;
                                    // Generate PDF filename
                                    int invoiceId = invoice.Id;

                                    if(invoiceId > 0)
                                    {
                                        //invoice created sucessfully

                                        //call this here, so even if invoice sharing is failing, this is set
                                        doTheInvoicedFlagSettingForRentalProducts(rentalApprovalGroupedByOrder, invoicableEquipmentProductIds, allEquipmentRentalProducts,
                                                                orderRentalApprovalRepository, orderRentalEquipmentRepository, orderRentalEquipmentProductRepository);
                                    }

                                    // Get html content!
                                    string fileName = $"faktura_{invoice.Number}.pdf";

                                    // Complete the invoice with either EHF/Email
                                    if (invoice.Completion_Type == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF)
                                    {
                                        // Generate EHF!
                                        InvoiceEHFModel invoiceEHFModel = new InvoiceEHFModel();
                                        invoiceEHFModel.Id = invoiceId;
                                        invoiceEHFModel.Type = 1;
                                        invoiceEHFModel.Attachment_FileName = fileName;
                                        ServiceCallHelper<InvoiceCompleteActionResult> ehfServiceCall = new ServiceCallHelper<InvoiceCompleteActionResult>(baseUrl, "api/invoices/generate_ehf/", token, invoiceEHFModel, false);
                                        if (ehfServiceCall.Response != null)
                                        {
                                            Log.Error($"Invoice created! Type = EHF:" + JsonConvert.SerializeObject(ehfServiceCall.Response));
                                            if(ehfServiceCall.Response.Status == 500)
                                            {
                                                throw new Exception($"Issue with EHF sending. Error: {ehfServiceCall.Response.ErrorMessage}");
                                            }
                                        }
                                        else
                                        {
                                            Log.Error($"Invoice created failed! Type = EHF");
                                            throw new Exception($"Issue with EHF sending. No response was received from API, please check.");
                                        }
                                    }
                                    else if (invoice.Completion_Type == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND)
                                    {
                                        // Send email!
                                        string emailId = string.Empty;
                                        string subject = string.Empty;
                                        string body = string.Empty;
                                        string invoiceStatus = invoice.Status;

                                        var customerObj = customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                                        if (customerObj != null)
                                        {
                                            emailId = customerObj.Invoice_Email;
                                            if (string.IsNullOrEmpty(emailId))
                                            {
                                                emailId = customerObj.Email;
                                            }
                                        }
                                        var invoiceSettings = invoiceSettingsRepository.GetSingle(x => x.Id != 0);
                                        if (invoiceSettings != null)
                                        {
                                            subject = !string.IsNullOrEmpty(invoiceSettings.Mail_Subject) ? $"{invoiceSettings.Mail_Subject} {(invoice.Number != null && invoice.Number > 0 ? invoice.Number : null)}" : $"Faktura fra {commonSetting.PartyName} {(invoice.Number != null && invoice.Number > 0 ? invoice.Number : null)}";
                                            body = $"{invoiceSettings.Mail_Body} {((!string.IsNullOrEmpty(invoiceSettings.Mail_Body) || !string.IsNullOrEmpty(invoiceSettings.Mail_Signature)) ? "\n\n\n" : "")} {invoiceSettings.Mail_Signature}";
                                        }

                                        List<string> toAddress = new List<string>();
                                        if (!string.IsNullOrEmpty(emailId))
                                        {
                                            toAddress.Add(emailId);
                                            InvoiceShareModel shareModel = new InvoiceShareModel();
                                            shareModel.to = toAddress;
                                            shareModel.subject = subject;
                                            shareModel.body = body;
                                            shareModel.visiblefilename = $"faktura_{invoice.Number}.pdf";
                                            shareModel.filename = fileName;
                                            shareModel.FromMailAddress = smtpConfiguration.From;
                                            ServiceCallHelper<InvoiceCompleteActionResult> shareServiceCall = new ServiceCallHelper<InvoiceCompleteActionResult>(baseUrl, $"api/invoices/share/{invoiceId}", token, shareModel, false);
                                            if (shareServiceCall.Response != null)
                                            {
                                                Log.Error($"Invoice created! Type = EMAIL:" + JsonConvert.SerializeObject(shareServiceCall.Response));

                                                if (shareServiceCall.Response.Status == 500)
                                                {
                                                    throw new Exception($"Issue with Email sending. Error: {shareServiceCall.Response.ErrorMessage}");
                                                }
                                            }
                                            else
                                            {
                                                Log.Error($"Invoice created failed! Type = EMAIL");
                                                throw new Exception("Issue with mail sending. No response was received from API, please check.");
                                            }
                                        }
                                        else
                                        {
                                            // send a mail to user

                                            throw new Exception($"Customer email is missing!!!");
                                        }
                                    } 
                                    else if (invoice.Completion_Type == Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD)
                                    {
                                        var rentalApproval = rentalApprovalGroupedByOrder.FirstOrDefault();
                                        if (rentalApproval != null && rentalApproval.OrderRentalApproval != null && rentalApproval.OrderRentalApproval.ApprovedBy != null)
                                        {
                                            var approverUserObj = allUsers.FirstOrDefault(x => x.Id == rentalApproval.OrderRentalApproval.ApprovedBy);
                                            if (approverUserObj != null && !string.IsNullOrEmpty(approverUserObj.Email))
                                            {
                                                var orderObj = allOrders.FirstOrDefault(x => x.Id == invoice.Order_Id);
                                                if (orderObj != null)
                                                {
                                                    // send mail to approver, for remind manual invoice send
                                                    var subject = "Faktura ikke sendt og er klar for nedlasting";

                                                    var body = constructSendManualInvoiceNotificationMailSubejct(approverUserObj, orderObj, invoice);

                                                    MailSender.SendMailAsync(smtpConfiguration, smtpConfiguration.From, new List<string>() { approverUserObj.Email }, null, null, subject, body, new List<AttachmentModel>());
                                                }
                                            }
                                            else
                                            {
                                                throw new Exception("The approver is missing the email!");
                                            }
                                        }
                                    }

                                    foreach (var item in rentalApprovalGroupedByOrder)
                                    {
                                        var rentalApproval = item.OrderRentalApproval;
                                        // Set Invoiced to rental approval!
                                        rentalApproval.IsInvoiced = true;
                                        orderRentalApprovalRepository.Update(rentalApproval);

                                        var equipmentRental = item.OrderRentalEquipment;
                                        //set equipment rental as invoiced
                                        equipmentRental.IsInvoiced = true;
                                        orderRentalEquipmentRepository.Update(equipmentRental);

                                        // Set Invoiced to order rental products!
                                        if (invoicableEquipmentProductIds != null)
                                        {
                                            foreach (var equipmentProductId in invoicableEquipmentProductIds)
                                            {
                                                var rentalProduct = allEquipmentRentalProducts.Find(x => x.Id == equipmentProductId);
                                                if (rentalProduct != null)
                                                {
                                                    rentalProduct.IsInvoiced = true;
                                                    rentalProduct.InvoicedDate = DateTime.Now;
                                                    orderRentalEquipmentProductRepository.Update(rentalProduct);
                                                }
                                            }
                                            // throw new Exception("Issue with mail sending. Customer email is missing to send Email.");
                                        }
                                    }

                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"Rental Order ID: {rentalApprovalGroupedByOrder.Key}, Invoice failed due to, " + ex.ToString());
                            var orderObj = orderRepository.GetById(rentalApprovalGroupedByOrder.Key);
                            int? orderNumber = 0;
                            if(orderObj != null)
                            {
                                orderNumber = orderObj.Number;
                            }
                            string body = $"Issue with order {orderNumber} (Id:{rentalApprovalGroupedByOrder.Key}) while creating invoice. Error: {ex.ToString()}";
                            string envName = _configuration["EnvName"];
                            MailSender.SendMailAsync(smtpConfiguration, "noreply@avalia.no", toAddressesToNotifyIssues, null, null, $"Critical: {envName} :: {tenant.Domain} - Rental Issue", body, null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
                string envName = _configuration["EnvName"];
                MailSender.SendMailAsync(smtpConfiguration, "noreply@avalia.no", toAddressesToNotifyIssues, null, null, $"Critical: {envName} :: {tenant.Domain} - Rental Issue", $"Error: {ex.ToString()}", null);
            }
        }

        private void doTheInvoicedFlagSettingForRentalProducts(IGrouping<int, RentalApprovalAndRentalEquipmentWithOrderId> rentalApprovalGroupedByOrder,
                                                               List<int?> invoicableEquipmentProductIds,
                                                               List<OrderRentalEquipmentProduct> allEquipmentRentalProducts,
                                                               DBRepository<OrderRentalApproval> orderRentalApprovalRepository,
                                                               DBRepository<OrderRentalEquipment> orderRentalEquipmentRepository, 
                                                               DBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepository)
        {

            foreach (var item in rentalApprovalGroupedByOrder)
            {
                var rentalApproval = item.OrderRentalApproval;
                // Set Invoiced to rental approval!
                rentalApproval.IsInvoiced = true;
                orderRentalApprovalRepository.Update(rentalApproval);

                var equipmentRental = item.OrderRentalEquipment;
                //set equipment rental as invoiced
                equipmentRental.IsInvoiced = true;
                orderRentalEquipmentRepository.Update(equipmentRental);

                // Set Invoiced to order rental products!
                if (invoicableEquipmentProductIds != null)
                {
                    foreach (var equipmentProductId in invoicableEquipmentProductIds)
                    {
                        var rentalProduct = allEquipmentRentalProducts.Find(x => x.Id == equipmentProductId);
                        if (rentalProduct != null)
                        {
                            rentalProduct.IsInvoiced = true;
                            rentalProduct.InvoicedDate = DateTime.Now;
                            orderRentalEquipmentProductRepository.Update(rentalProduct);
                        }
                    }
                }
            }
        }

        private string constructSendManualInvoiceNotificationMailSubejct(User user, Order order, InvoiceResponseModel invoice)
        {
            string webUrl = _configuration["WebUrl"];
            string orderUrl = $"{webUrl}orders/{order.Id}/detail";
            string orderLink = $"<a href='{orderUrl}'> {order.Number} </a>";

            string invoiceUrl = $"{webUrl}orders/{order.Id}/invoice/actions/{invoice.Id}";
            string invoiceLink = $"<a href='{invoiceUrl}'> {invoice.Number} </a>";

            string content = @"<!DOCTYPE html>
                        <html>
                            <head>
                                <style>
                                    td, th {
                                      border: 1px solid #dddddd;
                                      padding: 8px;
                                    }
                                    table {
                                      width: 100%;
                                    }
                                </style>
                            </head>
                        <body>
                            <p>"
                                + $"Hei {user.Name}, <br> <br>"
                                + $"Faktura {invoiceLink} for ordre {orderLink} var opprettet, <br>"
                                + @"men ikke sent på epost og må sendes manuelt.
                            </p>
                        </body>
                    </html>";

            return content;
        }

        public void CalculateRentalPercentageForEquipment(Tenant tenant)
        {
            Log.Info($"Tenant: {tenant.Domain}, Doing CalculateRentalPercentageForEquipment()");
            //string dbName = tenant.DBName;
            DBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(_configuration, tenant);
            DBRepository<OrderRentalEquipment> orderRentalEquipmentRepository = new DBRepository<OrderRentalEquipment>(_configuration, tenant);
            var allEquipments = equipmentRepository.GetMultiple(x => x.AvailableForRental);
            var equipmentIds = allEquipments.Select(x => x.Id).ToList();
            if (equipmentIds != null && equipmentIds.Any())
            {
                var rentalEquipments = orderRentalEquipmentRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId));
                if (rentalEquipments != null && rentalEquipments.Any())
                {
                    var groupByEquipment = rentalEquipments.GroupBy(x => x.EquipmentId);

                    foreach (var orderEqupObj in groupByEquipment)
                    {
                        int rentedDaysInLast365 = 0;
                        foreach (var item in orderEqupObj)
                        {
                            if (item.RentStart != null)
                            {
                                rentedDaysInLast365 += calculateRentedDaysInLast365((DateTime)item.RentStart, item.RentEnd);
                            }
                        }

                        var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == orderEqupObj.Key);
                        if (equipmentObj != null)
                        {
                            int rentalPercentage = (rentedDaysInLast365 / 365) * 100;
                            equipmentObj.RentalPercentage = rentalPercentage;
                            equipmentRepository.Update(equipmentObj);
                        }
                    }
                }
            }
        }

        private static int calculateRentedDaysInLast365(DateTime rentStart, DateTime? rentEnd)
        {
            if (rentEnd == null) rentEnd = DateTime.Today;

            DateTime endDate = DateTime.Today; // Today's date
            DateTime startDate = endDate.AddDays(-365); // Start date 365 days ago, including today

            // Adjust the start and end dates if necessary to account for rentStart and rentEnd
            DateTime rentStartPeriod = (rentStart > startDate) ? rentStart : startDate;
            DateTime rentEndPeriod = ((DateTime)rentEnd < endDate) ? (DateTime)rentEnd : endDate;

            // If no rent found, return 0
            if (rentStartPeriod > rentEndPeriod)
            {
                return 0;
            }

            // Group rented days within the last 365 days
            Dictionary<DateTime, int> rentedDaysByDate = new Dictionary<DateTime, int>();
            for (DateTime date = rentStartPeriod; date <= rentEndPeriod; date = date.AddDays(1))
            {
                rentedDaysByDate[date] = 1;
            }

            // Calculate the total rented days
            return rentedDaysByDate.Count;
        }

        private string GETRequestAndResponse(string _baseAddress, string _serviceUrl, string _authToken)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_authToken}");
            var response = client.GetAsync(_serviceUrl).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                return responseData;
            }
            return string.Empty;
        }

        private string POSTRequestAndResponse(string _baseAddress, string _serviceUrl, string _authToken, object body)
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(_baseAddress);
            if (!string.IsNullOrEmpty(_authToken))
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_authToken}");
            var jsonData = JsonConvert.SerializeObject(body);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            var response = client.PostAsync(_serviceUrl, content).Result;
            if (response.IsSuccessStatusCode)
            {
                var responseData = response.Content.ReadAsStringAsync().Result;
                return responseData;
            }
            else
            {
                var errorData = response.Content.ReadAsStringAsync().Result;
                throw new Exception(errorData);
            }
        }
    }
}


