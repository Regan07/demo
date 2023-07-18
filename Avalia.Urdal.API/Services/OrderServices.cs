using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Newtonsoft.Json;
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
    public class OrderServices : IOrderServices
    {
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoriesRepository;
        private readonly IDBRepository<OrderType> _orderTypesRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetpricessRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<OrderBalance> _orderBalanceRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepo;
        private readonly IDBRepository<Translation> _translationRepo;
        private readonly IDBRepository<TripletexSupplierInvoice> _tripletexSupplierInvoicesRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly ICurrencyServices _currencyServices;
        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };


        public OrderServices(IDBRepository<Order> ordersRepository,
            IDBRepository<OrderCategory> orderCategoriesRepository,
            IDBRepository<OrderType> orderTypesRepository,
            IDBRepository<Product> productsRepository,
            ILoggerManager logger,
            IAuthServices authServices,
            IDBRepository<User> usersRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<CustomerNetPrice> customerNetpricessRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderBalance> orderBalanceRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<OrderStatusList> orderStatusRepo,
            IDBRepository<Translation> translationRepo,
            IDBRepository<TripletexSupplierInvoice> tripletexSupplierInvoicesRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            ICurrencyServices currencyServices)
        {
            _usersRepository = usersRepository;
            _orderCategoriesRepository = orderCategoriesRepository;
            _orderTypesRepository = orderTypesRepository;
            _productsRepository = productsRepository;
            _logger = logger;
            _authServices = authServices;
            _ordersRepository = ordersRepository;
            _customerNetpricessRepository = customerNetpricessRepository;
            _contactRepository = contactRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _hoursRepository = hoursRepository;
            _workTypesRepository = workTypesRepository;
            _invoicesRepository = invoicesRepository;
            _orderStatusRepo = orderStatusRepo;
            _customersRepository = customersRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _orderBalanceRepository = orderBalanceRepository;
            _systemConfigRepository = systemConfigRepository;
            _projectsRepository = projectsRepository;
            _translationRepo = translationRepo;
            _tripletexSupplierInvoicesRepository = tripletexSupplierInvoicesRepository;
            _currencyListRepository = currencyListRepository;
            _currencyServices = currencyServices;
        }

        public async Task<List<OrderReportResult>> GetProjectReportResult(OrderReportRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            var allProjects = await _projectsRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithAllRequiredMinimumFields>();

            if (request != null)
            {
                if (request.Project_Id != null && request.Project_Id != 0)
                {
                    allProjects = allProjects.Where(x => x.Id == request.Project_Id);
                }
                if (request.Customers != null && request.Customers.Count > 0)
                {
                    allProjects = allProjects.Where(x => x.Customer_Id != null && request.Customers.Contains((int)x.Customer_Id)).ToList();
                }
                if (request.Status != null && request.Status.Count > 0)
                {
                    allProjects = allProjects.Where(x => x.Status != null && request.Status.Contains((int)x.Status)).ToList();
                }
                if (request.StartDate != null)
                {
                    allProjects = allProjects.Where(x => x.Created_On >= request.StartDate).ToList();
                }
                if (request.EndDate != null)
                {
                    allProjects = allProjects.Where(x => x.Created_On <= request.EndDate).ToList();
                }
                if (request.Category_Id != null && request.Category_Id != 0)
                {
                    allProjects = allProjects.Where(x => x.Category_Id == request.Category_Id).ToList();
                }
                if (request.CreatedBy != null && request.CreatedBy != 0)
                {
                    allProjects = allProjects.Where(x => x.Created_By == request.CreatedBy).ToList();
                }

                if (request.ProjectLeadId != null && request.ProjectLeadId != 0)
                {
                    allProjects = allProjects.Where(x => x.ProjectLead_Id == request.ProjectLeadId).ToList();
                }
            }
            if (allProjects != null && allProjects.Count() > 0)
            {
                var getAllHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
                var workTypes = await _workTypesRepository.GetAll();
                var allInvoices = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus>();
                var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var orderOverviewItems = await _orderOverviewRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelForOrderReport>();
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;
                var allSupplierInvoices = await _tripletexSupplierInvoicesRepository.GetAllWithProjection<DTO_TripletexSupplierInvoiceSimplifiedModel>();
                var allOrderBalances = await _orderBalanceRepository.GetAll();


                var projectIds = allProjects.Select(x => x.Id).ToList();
                var allOrders = await _ordersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelForOrderReport>(x => x.Project_Id != null && projectIds.Contains((int)x.Project_Id));

                foreach (var project in allProjects)
                {
                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = project.Id;

                    reportItem.CreatedBy = project.Created_By;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    reportItem.Name = project.Name;
                    reportItem.Number = project.Number.ToString();
                    reportItem.StartDate = project.StartDate;
                    reportItem.EndDate = project.EndDate;

                    reportItem.Status = project.Status ?? 0;
                    reportItem.Responsible_Id = project.Responsible_Id;
                    reportItem.SharePoint_Id = project.SharePoint_Id;
                    reportItem.ProjectLead_Id = project.ProjectLead_Id;
                    if (reportItem.ProjectLead_Id != null)
                    {
                        var leadUserObj = allUsers.FirstOrDefault(x => x.Id == reportItem.ProjectLead_Id);
                        if (leadUserObj != null)
                        {
                            reportItem.ProjectLeadName = leadUserObj.Name;
                        }
                    }

                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == project.Customer_Id);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                    }

                    var currentOrders = allOrders.Where(x => x.Project_Id != null && x.Project_Id == project.Id);

                    foreach (var order in currentOrders)
                    {
                        var orderCalculation = calculateReportForOrder(new OrderReportResult(), order, orderOverviewItems, getAllHours, getHourCostFromEmployee,
                                                                                            allUsers, workTypes, allSupplierInvoices, allInvoices, allOrderBalances, true, request);
                        reportItem.TotalHours = reportItem.TotalHours + orderCalculation.TotalHours;
                        reportItem.HoursCost = reportItem.HoursCost + orderCalculation.HoursCost;
                        reportItem.MaterialCost = reportItem.MaterialCost + orderCalculation.MaterialCost;
                        reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + orderCalculation.Invoiced_Excl_Vat;
                        reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + orderCalculation.Invoiced_Incl_Vat;
                        reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + orderCalculation.Total_Uninvoiced_Cost;
                        reportItem.Total_Cost = reportItem.Total_Cost + orderCalculation.Total_Cost;
                        reportItem.TotalCostOnlySupplierInvoiceAndHours = reportItem.TotalCostOnlySupplierInvoiceAndHours + orderCalculation.TotalCostOnlySupplierInvoiceAndHours;
                        reportItem.Total_Db = reportItem.Total_Db + orderCalculation.Total_Db;
                        reportItem.UnInvoiced_Excl_Vat = reportItem.UnInvoiced_Excl_Vat + orderCalculation.UnInvoiced_Excl_Vat;
                    }

                    var supplierInvoices = allSupplierInvoices.Where(x => x.ProjectId != null && x.ProjectId == project.Id);
                    if (supplierInvoices != null && supplierInvoices.Count() > 0)
                    {
                        var supplierInvoicesERPCalculatedSum = supplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (double)x.AmountExVatFromERP * -1);
                        reportItem.TotalCostOnlySupplierInvoiceAndHours = reportItem.TotalCostOnlySupplierInvoiceAndHours + (decimal)supplierInvoicesERPCalculatedSum;
                    }

                    results.Add(reportItem);
                }
            }

            return results;
        }

        public async Task<List<OrderReportResult>> GetReportResult(OrderReportRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            var getAllOrders = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelForOrderReport>();

            if (request != null)
            {

                if (request.Projects != null && request.Projects.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Project_Id != null && x.Project_Id > 0 && request.Projects.Contains((int)x.Project_Id)).ToList();
                }

                if (request.Order_Id != null && request.Order_Id > 0)
                {
                    if (request.Include_Sub_Project == true)
                    {
                        List<int> _ids = new List<int>();
                        _ids.Add((int)request.Order_Id);
                        var _subProjects = getAllOrders.Where(x => x.Main_Order_Id != null && x.Main_Order_Id == request.Order_Id);
                        foreach (var item in _subProjects)
                        {
                            _ids.Add(item.Id);
                        }
                        getAllOrders = getAllOrders.Where(x => _ids.Contains(x.Id));
                    }
                    else
                    {
                        getAllOrders = getAllOrders.Where(x => x.Id == request.Order_Id);
                    }
                }
                if (request.Customers != null && request.Customers.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => request.Customers.Contains(x.CustomerId));
                }

                if (request.ProjectLeadId != null && request.ProjectLeadId != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.ProjectLead_Id != null && x.ProjectLead_Id == request.ProjectLeadId);
                }

                if (request.Status != null && request.Status.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Status != null && request.Status.Contains((int)x.Status));
                }
                if (request.StartDate != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On >= request.StartDate);
                }
                if (request.EndDate != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On <= request.EndDate);
                }
                if (request.Category_Id != null && request.Category_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Category_Id != null && x.Category_Id == request.Category_Id);
                }
                if (request.Type_Id != null && request.Type_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Type_Id != null && x.Type_Id == request.Type_Id);
                }
                if (request.CreatedBy != null && request.CreatedBy != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_By != null && x.Created_By == request.CreatedBy);
                }
            }

            if (getAllOrders != null)
            {
                var getAllHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
                var workTypes = await _workTypesRepository.GetAll();
                var allInvoices = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus>();
                var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var orderOverviewItems = await _orderOverviewRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelForOrderReport>();
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                var allOrderBalances = await _orderBalanceRepository.GetAll();
                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool getHourCostFromEmployee = systemConfig != null && systemConfig.Get_Hour_Cost_From_Employee;
                var allSupplierInvoices = await _tripletexSupplierInvoicesRepository.GetAllWithProjection<DTO_TripletexSupplierInvoiceSimplifiedModel>();

                foreach (var order in getAllOrders)
                {
                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = order.Id;

                    reportItem.CreatedBy = order.Created_By ?? 0;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    reportItem.Name = order.Name;
                    reportItem.Number = order.Number.ToString();
                    reportItem.StartDate = order.StartDate;
                    reportItem.EndDate = order.EndDate;

                    reportItem.Status = order.Status ?? 0;
                    reportItem.Responsible_Id = order.Responsible_Id;
                    reportItem.SharePoint_Id = order.SharePoint_Id;
                    reportItem.ProjectLead_Id = order.ProjectLead_Id;
                    reportItem.Participant = order.Participant;

                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.CustomerId);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                    }

                    reportItem = calculateReportForOrder(reportItem, order, orderOverviewItems, getAllHours,
                                                            getHourCostFromEmployee, allUsers, workTypes,
                                                            allSupplierInvoices, allInvoices,
                                                            allOrderBalances, false, request);

                    results.Add(reportItem);
                }
            }
            return results;
        }

        private OrderReportResult calculateReportForOrder(OrderReportResult reportItem, DTO_OrderSimplifiedModelForOrderReport order, IEnumerable<DTO_OrderOverviewSimplifiedModelForOrderReport> orderOverviewItems,
                                                            IEnumerable<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId> getAllHours,
                                                            bool getHourCostFromEmployee, IEnumerable<DTO_UserSimplefiedModelWithCostPerHour> allUsers, IEnumerable<WorkType> workTypes,
                                                            IEnumerable<DTO_TripletexSupplierInvoiceSimplifiedModel> allSupplierInvoices, IEnumerable<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus> allInvoices,
                                                            IEnumerable<OrderBalance> allOrderBalances, bool isFromProjectAndDontCalculateSupplierInvCost, OrderReportRequestModel request)
        {
            decimal materialCost = 0;
            decimal unInvoicedExcludingVat = 0;
            var getOrderOverviews = orderOverviewItems.Where(x => x.Order_Id == order.Id
                                                                    && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                                                    && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);

            if (request.OrderItemCreatedFrom != null && request.OrderItemCreatedTo != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On >= request.OrderItemCreatedFrom && x.Created_On <= request.OrderItemCreatedTo);
            }
            else if (request.OrderItemCreatedFrom != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On >= request.OrderItemCreatedFrom);
            }
            else if (request.OrderItemCreatedTo != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On <= request.OrderItemCreatedTo);
            }

            if (getOrderOverviews != null)
            {
                foreach (var orderProduct in getOrderOverviews)
                {
                    if (orderProduct.Parent_Row == null)
                    {
                        materialCost = materialCost + (orderProduct.Cost ?? 0);
                    }

                    decimal uninvoicedCost = 0;
                    if (orderProduct.Invoice_Id == null && orderProduct.Invoice_Item_Id == null)
                    {
                        uninvoicedCost = orderProduct.Cost ?? 0;
                        unInvoicedExcludingVat = unInvoicedExcludingVat + orderProduct.Sum_Ex_Vat ?? 0;
                    }
                    reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }


            reportItem.MaterialCost = materialCost;
            // Get Total Hours Involved On An Order
            reportItem.TotalHours = 0;

            List<int> overviewHoursIds = new List<int>();
            var getOverviewOrderHours = orderOverviewItems.Where(x => x.Order_Id == order.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR).ToList();
            if (getOverviewOrderHours != null)
            {
                foreach (var hour in getOverviewOrderHours)
                {
                    overviewHoursIds.Add(hour.Entry_Id);
                    reportItem.TotalHours += hour.Qty ?? 0;
                    reportItem.HoursCost += hour.Cost ?? 0;
                    decimal uninvoicedCost = 0;
                    if (hour.Invoice_Id == null && hour.Invoice_Item_Id == null)
                    {
                        uninvoicedCost = hour.Cost ?? 0;
                        unInvoicedExcludingVat = unInvoicedExcludingVat + hour.Sum_Ex_Vat ?? 0;
                    }
                    reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }

            var getOrderHours = getAllHours.Where(x => x.Order_Id != null && x.Order_Id == order.Id && !overviewHoursIds.Contains(x.Id)).ToList();
            if (getOrderHours != null)
            {
                foreach (var hour in getOrderHours)
                {
                    var getHours = hour.To_Invoice ?? 0;
                    reportItem.TotalHours += getHours;

                    decimal workTypeCost = 0;
                    if (order.IsHourlyBased == true)
                    {
                        workTypeCost = order.HourCostPrice ?? 0;
                    }
                    else
                    {
                        if (getHourCostFromEmployee)
                        {
                            var hourUserObj = allUsers.FirstOrDefault(x => x.Id == (hour.User_Id ?? 0));
                            if (hourUserObj != null && hourUserObj.Cost_Per_Hour != null)
                            {
                                workTypeCost = hourUserObj.Cost_Per_Hour ?? 0;
                            }
                        }
                        else
                        {
                            var workTypeObj = workTypes.FirstOrDefault(x => x.Id == (hour.Work_Id ?? 0));
                            if (workTypeObj != null && workTypeObj.Price != null)
                            {
                                workTypeCost = workTypeObj.Price ?? 0;
                            }
                        }
                    }

                    reportItem.HoursCost += getHours * workTypeCost;

                    //decimal uninvoicedCost = getHours * workTypeCost;
                    //reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }

            //calcualte from supplier invoice
            decimal sumOfSupplierInvoices = 0;
            if (!isFromProjectAndDontCalculateSupplierInvCost)
            {
                var supplierInvoices = allSupplierInvoices.Where(x => x.OrderId != null && x.OrderId == order.Id);
                if (supplierInvoices != null && supplierInvoices.Any())
                {

                    if (request.StartDate != null || request.EndDate != null)
                    {
                        IEnumerable<DTO_TripletexSupplierInvoiceSimplifiedModel> filteredSupplierInvoices = Enumerable.Empty<DTO_TripletexSupplierInvoiceSimplifiedModel>();
                        foreach (var supplier in supplierInvoices)
                        {
                            if (!string.IsNullOrEmpty(supplier.InvoiceDate))
                            {
                                var supplierInvoiceDate = CommonHelper.ParseStringToDate(supplier.InvoiceDate, "yyyy-MM-dd");
                                if (supplierInvoiceDate != null)
                                {
                                    bool dateFilterSatisfied = false;
                                    if ((request.StartDate != null && request.EndDate != null && supplierInvoiceDate >= request.StartDate && supplierInvoiceDate <= request.EndDate)
                                           || (request.StartDate != null && supplierInvoiceDate >= request.StartDate)
                                           || (request.EndDate != null && supplierInvoiceDate <= request.EndDate))
                                    {
                                        dateFilterSatisfied = true;
                                    }
                                    if (dateFilterSatisfied)
                                    {
                                        filteredSupplierInvoices = filteredSupplierInvoices.Append(supplier);
                                    }
                                }
                            }
                        }

                        supplierInvoices = filteredSupplierInvoices;
                    }

                    // var supplierInvoiceIds = supplierInvoices.Select(x => x.SupplierInvoiceId).ToList();
                    sumOfSupplierInvoices = supplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (decimal)x.AmountExVatFromERP * -1);
                    // orderOverviewItems.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId != 0 && supplierInvoiceIds.Contains((int)x.Supplier_InvoiceId) && x.Cost != null).Sum(x => (decimal)x.Cost);
                }
            }


            decimal orderBalanceCost = 0;
            decimal orderBalanceSale = 0;

            var orderBalances = allOrderBalances.Where(x => x.OrderId == order.Id);
            if (request.StartDate != null && request.EndDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= request.StartDate && x.Date <= request.EndDate);
            }
            else if (request.StartDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= request.StartDate);
            }
            else if (request.EndDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date <= request.EndDate);
            }

            if (orderBalances != null && orderBalances.Any())
            {
                orderBalanceCost = orderBalances.Sum(x => x.Cost ?? 0);
                orderBalanceSale = orderBalances.Sum(x => x.Sale ?? 0);
            }

            reportItem.Total_Cost = materialCost + reportItem.HoursCost + orderBalanceCost;

            var actualCostFromSupplierInvoiceAndHours = sumOfSupplierInvoices + (decimal)reportItem.HoursCost;
            actualCostFromSupplierInvoiceAndHours = actualCostFromSupplierInvoiceAndHours + orderBalanceCost;
            reportItem.TotalCostOnlySupplierInvoiceAndHours = actualCostFromSupplierInvoiceAndHours;

            //total invoiced
            var invoices = allInvoices.Where(x => x.Order_Id == order.Id && x.Status == Constants.INVOICE_STATUS_COMPLETED);
            if (request.StartDate != null && request.EndDate != null)
            {
                invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= request.StartDate && x.Invoice_Date <= request.EndDate);
            }
            else if (request.StartDate != null)
            {
                invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date >= request.StartDate);
            }
            else if (request.EndDate != null)
            {
                invoices = invoices.Where(x => x.Invoice_Date != null && x.Invoice_Date <= request.EndDate);
            }

            foreach (var invoice in invoices)
            {
                reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + (invoice.Total_Sum.GetValueOrDefault());
                reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + (invoice.Grand_Total.GetValueOrDefault());
            }
            reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + orderBalanceSale;
            reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + orderBalanceSale;

            reportItem.Total_Db = reportItem.Invoiced_Excl_Vat - reportItem.Total_Cost;
            reportItem.UnInvoiced_Excl_Vat = unInvoicedExcludingVat;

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
                            case "totalhours":
                                title = "Timer logget";
                                break;
                            case "hourscost":
                                title = "Timekostnad";
                                break;
                            case "materialcost":
                                title = "Materialkostnad";
                                break;
                            case "invoiced_excl_vat":
                                title = "Faktura eks. MVA";
                                break;
                            case "invoiced_incl_vat":
                                title = "Faktura ink. MVA";
                                break;
                            case "total_uninvoiced_cost":
                                title = "Total ufakturert kostnad";
                                break;
                            case "uninvoiced_excl_vat":
                                title = "Total ufakturert pris";
                                break;
                            case "total_cost":
                                title = "Total kostnad";
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                title = "Faktisk kost (bare lev. faktura og timer)";
                                break;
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
                                    value = CommonHelper.GetOrderStatus(item.Status ?? 0);
                                    break;
                                case "totalhours":
                                    {
                                        var totalHours = Math.Round(item.TotalHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalHours != 0)
                                        {
                                            value = totalHours;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "hourscost":
                                    {
                                        var hourcost = Math.Round(item.HoursCost, 2, MidpointRounding.AwayFromZero);
                                        if (hourcost != 0)
                                        {
                                            value = hourcost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                                        }
                                    }
                                    break;
                                case "materialcost":
                                    {
                                        var materialcost = Math.Round(item.MaterialCost, 2, MidpointRounding.AwayFromZero);
                                        if (materialcost != 0)
                                        {
                                            value = materialcost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_excl_vat":
                                    {
                                        var exclVat = Math.Round(item.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (exclVat != 0)
                                        {
                                            value = exclVat;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "invoiced_incl_vat":
                                    {
                                        var inclVat = Math.Round(item.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (inclVat != 0)
                                        {
                                            value = inclVat;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_uninvoiced_cost":
                                    {
                                        var totalUninvoicedCost = Math.Round(item.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedCost != 0)
                                        {
                                            value = totalUninvoicedCost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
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
                                case "totalcostonlysupplierinvoiceandhours":
                                    {
                                        var totalcostonlysupplierinvoiceandhours = Math.Round(item.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalcostonlysupplierinvoiceandhours != 0)
                                        {
                                            value = totalcostonlysupplierinvoiceandhours;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "uninvoiced_excl_vat":
                                    {
                                        var totalUninvoicedPrice = Math.Round(item.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedPrice != 0)
                                        {
                                            value = totalUninvoicedPrice;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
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
                            case "totalhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "hourscost":
                                value = recordsList.Sum(x => Math.Round(x.HoursCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "materialcost":
                                value = recordsList.Sum(x => Math.Round(x.MaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_incl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_uninvoiced_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "uninvoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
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

        public string GenerateProjectReportExcel(string reportName, List<OrderReportResult> records, List<string> columns)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "number":
                                title = "Projectnr";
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
                            case "totalhours":
                                title = "Timer logget";
                                break;
                            case "hourscost":
                                title = "Timekostnad";
                                break;
                            case "materialcost":
                                title = "Materialkostnad";
                                break;
                            case "invoiced_excl_vat":
                                title = "Faktura eks. MVA";
                                break;
                            case "invoiced_incl_vat":
                                title = "Faktura ink. MVA";
                                break;
                            case "total_uninvoiced_cost":
                                title = "Total ufakturert kostnad";
                                break;
                            case "total_cost":
                                title = "Total kostnad";
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                title = "Faktisk kost (bare lev. faktura og timer)";
                                break;
                            case "uninvoiced_excl_vat":
                                title = "Total ufakturert pris";
                                break;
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
                                    value = CommonHelper.GetOrderStatus(item.Status ?? 0);
                                    break;
                                case "totalhours":
                                    {
                                        var totalHours = Math.Round(item.TotalHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalHours != 0)
                                        {
                                            value = totalHours;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "hourscost":
                                    {
                                        var hourcost = Math.Round(item.HoursCost, 2, MidpointRounding.AwayFromZero);
                                        if (hourcost != 0)
                                        {
                                            value = hourcost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                                        }
                                    }
                                    break;
                                case "materialcost":
                                    {
                                        var materialcost = Math.Round(item.MaterialCost, 2, MidpointRounding.AwayFromZero);
                                        if (materialcost != 0)
                                        {
                                            value = materialcost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_excl_vat":
                                    {
                                        var exclVat = Math.Round(item.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (exclVat != 0)
                                        {
                                            value = exclVat;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "invoiced_incl_vat":
                                    {
                                        var inclVat = Math.Round(item.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (inclVat != 0)
                                        {
                                            value = inclVat;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_uninvoiced_cost":
                                    {
                                        var totalUninvoicedCost = Math.Round(item.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedCost != 0)
                                        {
                                            value = totalUninvoicedCost;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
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
                                case "totalcostonlysupplierinvoiceandhours":
                                    {
                                        var totalcostonlysupplierinvoiceandhours = Math.Round(item.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalcostonlysupplierinvoiceandhours != 0)
                                        {
                                            value = totalcostonlysupplierinvoiceandhours;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "uninvoiced_excl_vat":
                                    {
                                        var totalUninvoicedPrice = Math.Round(item.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedPrice != 0)
                                        {
                                            value = totalUninvoicedPrice;
                                            worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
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
                            case "totalhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "hourscost":
                                value = recordsList.Sum(x => Math.Round(x.HoursCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "materialcost":
                                value = recordsList.Sum(x => Math.Round(x.MaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_incl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_uninvoiced_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "uninvoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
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

        public async Task<string> ExportOrdersAsXlsx(OrderExportFilter filter)
        {
            var orderIds = filter.OrderIds;
            var orders = await _ordersRepository.GetAll();
            var allOrderStaus = await _orderStatusRepo.GetAll();
            var statusTranslations = await _translationRepo.GetMultiple(x => x.SectionKey == "common" && Constants.DEFAULT_STATUS_TRANSLATION_KEYS.Contains(x.Key));
            if (filter.CustomerId != 0)
            {
                orders = orders.Where(x => x.CustomerId == filter.CustomerId).ToList();
            }

            if (filter.ProjectLeadId != 0)
            {
                orders = orders.Where(x => x.ProjectLead_Id == filter.ProjectLeadId).ToList();
            }

            if (filter.ResponsibleId != null && filter.ResponsibleId.Count > 0)
            {
                orders = orders.Where(x => filter.ResponsibleId.Contains(x.Responsible_Id ?? 0)).ToList();
            }

            if (filter.Status != null && filter.Status.Count > 0)
            {
                orders = orders.Where(x => filter.Status.Contains(x.Status ?? 0)).ToList();
            }

            if (filter.TypeId != null && filter.TypeId.Count > 0)
            {
                orders = orders.Where(x => filter.Status.Contains(x.Type_Id ?? 0)).ToList();
            }

            if (orderIds != null && orderIds.Count > 0)
            {
                orders = orders.Where(x => orderIds.Contains(x.Id)).ToList();
            }
            var _allUsers = await _contactRepository.GetAll();

            //defered Query Execution  
            var _allOrders1 = from order in orders
                              join user in _allUsers on order.Contact_Id equals user.Id
                              into developer_skill_joined
                              from dev_skill in developer_skill_joined.DefaultIfEmpty()
                              from skill in _allUsers.Where(var_skill => dev_skill == null ? false : var_skill.Id == dev_skill.Id).DefaultIfEmpty()
                              select new
                              {
                                  Order = order,
                                  ContactPerson = skill == null ? String.Empty : skill.FirstName + " " + skill.LastName
                              };

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Orders_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Orders");

                int row = 0;

                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = nameof(Order.Id);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = nameof(Order.CustomerId);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = nameof(Order.Number);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Project Name";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = nameof(Order.Description);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = nameof(Order.Tasks_Performed);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = nameof(Order.StartDate);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = nameof(Order.EndDate);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = nameof(Order.Status);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = nameof(Order.Category_Id);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"K{row}"].Value = nameof(Order.Type_Id);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"L{row}"].Value = nameof(Order.Responsible_Id);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"M{row}"].Value = nameof(Order.ProjectLead_Id);
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"N{row}"].Value = nameof(Order.Payment_Term);
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"O{row}"].Value = "Contact Person";
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;

                foreach (var order in _allOrders1)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = order.Order.Id;
                    worksheet.Cells[$"B{row}"].Value = order.Order.CustomerId;
                    worksheet.Cells[$"C{row}"].Value = order.Order.Number;
                    worksheet.Cells[$"D{row}"].Value = order.Order.Name;
                    worksheet.Cells[$"E{row}"].Value = order.Order.Description;
                    worksheet.Cells[$"F{row}"].Value = order.Order.Tasks_Performed;
                    if (order.Order.StartDate != null)
                    {
                        worksheet.Cells[$"G{row}"].Value = order.Order.StartDate.Value.ToString("dd.MM.yyyy");
                    }
                    else
                    {
                        worksheet.Cells[$"G{row}"].Value = "";
                    }
                    if (order.Order.EndDate != null)
                    {
                        worksheet.Cells[$"H{row}"].Value = order.Order.EndDate.Value.ToString("dd.MM.yyyy");
                    }
                    else
                    {
                        worksheet.Cells[$"H{row}"].Value = "";
                    }

                    var status = string.Empty;
                    if (order.Order.Status != null && order.Order.Status > 0)
                    {
                        if (order.Order.Status > 7)
                        {
                            var statusObj = allOrderStaus.FirstOrDefault(x => x.Status == order.Order.Status);
                            if (statusObj != null)
                            {
                                status = statusObj.Name;
                            }
                        }
                        else
                        {
                            switch (order.Order.Status)
                            {
                                case 1: // toBeAssigned
                                    status = "toBeAssigned";
                                    break;
                                case 2: // onGoing
                                    status = "onGoing";
                                    break;
                                case 3: // completed
                                    status = "completed";
                                    break;
                                case 4: // controlled
                                    status = "controlled";
                                    break;
                                case 5: // invoiced
                                    status = "invoiced";
                                    break;
                                case 6: // onService
                                    status = "onService";
                                    break;
                                case 7: // paused
                                    status = "paused";
                                    break;
                            }
                            var translationObj = statusTranslations.FirstOrDefault(x => x.Key == status);
                            if (translationObj != null)
                            {
                                status = translationObj.No_Value;
                            }
                        }
                    }

                    worksheet.Cells[$"I{row}"].Value = status;
                    worksheet.Cells[$"J{row}"].Value = order.Order.Category_Id;
                    worksheet.Cells[$"K{row}"].Value = order.Order.Type_Id;
                    worksheet.Cells[$"L{row}"].Value = order.Order.Responsible_Id;
                    worksheet.Cells[$"M{row}"].Value = order.Order.ProjectLead_Id;
                    worksheet.Cells[$"N{row}"].Value = order.Order.Payment_Term;
                    worksheet.Cells[$"O{row}"].Value = order.ContactPerson;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task ImportOrders(string filePath, int userId)
        {
            var orders = await extractValuesFromXlsx(filePath);
            if (orders != null && orders.Count > 0)
            {
                // Task.Run(() => importOrders(orders));
                await importOrders(orders, userId);
            }
        }

        public async Task importOrders(List<Order> orders, int userId)
        {
            var orderList = await _ordersRepository.GetAll();
            var allOrders = orderList.ToList();

            var allOrdersNumbers = _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>().Result.ToList();

            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);

            foreach (var order in orders)
            {
                var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.CustomerId);

                //TODO: This logic has been fixed on quick request, so we need to update this logic soon
                if (order.Number > 0)
                {
                    var orderObjOnOrderNumber = allOrders.FirstOrDefault(x => x.Number == order.Number);
                    if (orderObjOnOrderNumber != null)
                    {
                        if (orderObjOnOrderNumber.Id > 0)
                        {
                            order.Id = orderObjOnOrderNumber.Id;
                        }
                    }

                }

                if (order.Id == 0)
                {
                    if (order.Number == 0)
                    {
                        order.Number = OrderHelper.GetNextOrderNumber(allOrdersNumbers);
                    }
                }
                else
                {
                    var orderObj = allOrders.FirstOrDefault(x => x.Id == order.Id);
                    if (orderObj != null)
                    {
                        order.Number = orderObj.Number;
                    }
                }

                if (order.Status == null || order.Status == 0)
                {
                    order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                }

                if (defaultCategory != null && (order.Category_Id == null || order.Category_Id == 0))
                {
                    order.Category_Id = defaultCategory.Id;
                }

                if (defaultType != null && (order.Type_Id == null || order.Type_Id == 0))
                {
                    order.Type_Id = defaultType.Id;
                }

                if (order.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                {
                    if ((order.Responsible_Id != null && order.Responsible_Id != 0) || !string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }
                else if (order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                {
                    if ((order.Responsible_Id != null && order.Responsible_Id != 0) || !string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }
                else if (order.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || order.Status == null)
                {
                    if ((order.Responsible_Id == null || order.Responsible_Id == 0) && string.IsNullOrEmpty(order.Participant))
                    {
                        order.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                    }
                }

                else if (order.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING && order.Responsible_Id != null && order.Responsible_Id != 0)
                {
                    OrderStateModel orderStateModel = new OrderStateModel();
                    orderStateModel.userid = order.Responsible_Id ?? 0;
                    orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    order.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                }

                if (order.Id == 0)
                {
                    if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                    {
                        order.InvoiceCurrencyId = customerObj.CurrencyId;
                    }
                    else
                    {
                        var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                        var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                        if (nokCurrency == null) nokCurrency = new CurrencyList();
                        order.InvoiceCurrencyId = nokCurrency.Id;
                    }
                    order.Created_By = userId;
                    order.Created_On = DateTime.Now;
                    order.Updated_By = userId;
                    order.Updated_On = DateTime.Now;
                    var newOrder = await _ordersRepository.Add(order);

                    //must add it to allorders list
                    allOrders.Add(newOrder);

                    allOrdersNumbers.Add(new DTO_OrderSimplifiedModel() { Id = newOrder.Id, Number = newOrder.Number });
                }
                else
                {
                    order.Updated_By = userId;
                    order.Updated_On = DateTime.Now;
                    await _ordersRepository.Update(order);
                }
            }
        }

        public async Task<List<Order>> extractValuesFromXlsx(string filePath)
        {
            List<Order> orders = new List<Order>();
            FileInfo file = new FileInfo(filePath);

            // var rowsHavingWithoutNumber = new List<int>();

            using (ExcelPackage package = new ExcelPackage(file))
            {

                _logger.LogInfo("Sheets Count =" + package.Workbook.Worksheets.Count);
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                var allOrderStatuses = await _orderStatusRepo.GetAll();
                var statusTranslations = await _translationRepo.GetMultiple(x => x.SectionKey == "orderStatus" && Constants.DEFAULT_STATUS_TRANSLATION_KEYS.Contains(x.Key));

                int row = 1;//start from the 2nd row
                while (read)
                {
                    row++;
                    var Id = cells[$"A{row}"].Text;
                    var customerId = cells[$"B{row}"].Text;
                    var number = cells[$"C{row}"].Text;
                    var projectName = cells[$"D{row}"].Text;

                    var description = cells[$"E{row}"].Text;
                    if (!string.IsNullOrEmpty(number))
                    {
                        Order order = new Order();
                        {
                            //Id
                            var value = Id;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Id = parsedValue;
                            }
                        }

                        {
                            //customerid
                            var value = customerId;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.CustomerId = parsedValue;
                            }
                        }

                        {
                            //number
                            var value = number;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Number = parsedValue;
                            }
                        }
                        {
                            //projectName
                            order.Name = projectName;
                        }
                        {
                            //description
                            order.Description = description;
                        }

                        {
                            //Tasks_Performed
                            order.Tasks_Performed = cells[$"F{row}"].Text;
                        }

                        {
                            //StartDate
                            var value = cells[$"G{row}"].Text;
                            order.StartDate = CommonHelper.ParseStringToDate(value);
                        }

                        {
                            //EndDate
                            var value = cells[$"H{row}"].Text;
                            order.EndDate = CommonHelper.ParseStringToDate(value);
                        }

                        //Status
                        {

                            var statusText = cells[$"I{row}"].Text;
                            order.Status = 0;
                            if (!string.IsNullOrEmpty(statusText))
                            {
                                var translationObj = statusTranslations.FirstOrDefault(x => x.No_Value.ToLower() == statusText.ToLower());
                                if (translationObj != null)
                                {
                                    switch (translationObj.Key)
                                    {
                                        case "tobeassigned":  // toBeAssigned
                                            order.Status = 1;
                                            break;
                                        case "ongoing": // onGoing
                                            order.Status = 2;
                                            break;
                                        case "completed": // completed
                                            order.Status = 3;
                                            break;
                                        case "controlled": // controlled
                                            order.Status = 4;
                                            break;
                                        case "invoiced": // invoiced
                                            order.Status = 5;
                                            break;
                                        case "onService": // onService
                                            order.Status = 6;
                                            break;
                                        case "paused": // paused
                                            order.Status = 7;
                                            break;
                                    }
                                }

                                if (order.Status == 0)
                                {
                                    var statusObj = allOrderStatuses.FirstOrDefault(x => x.Name.ToLower() == statusText.ToLower());
                                    if (statusObj != null)
                                    {
                                        order.Status = statusObj.Status;
                                    }
                                }
                            }

                        }

                        {
                            //Category_Id
                            var value = cells[$"J{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Category_Id = parsedValue;
                            }
                        }

                        {
                            //Type_Id
                            var value = cells[$"K{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Type_Id = parsedValue;
                            }
                        }

                        {
                            //Responsible_Id
                            var value = cells[$"L{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Responsible_Id = parsedValue;
                            }
                        }

                        {
                            //ProjectLead_Id
                            var value = cells[$"M{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.ProjectLead_Id = parsedValue;
                            }
                        }

                        {
                            //Payment_Term
                            var value = cells[$"N{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Payment_Term = parsedValue;
                            }
                        }
                        {
                            //Contact Person name
                            var value = cells[$"O{row}"].Text;
                            int parsedValue = 0;
                            if (int.TryParse(value, out parsedValue))
                            {
                                order.Contact_Id = parsedValue;
                            }
                        }
                        orders.Add(order);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return orders;
        }


        public async Task<ProductWrapper> GetProductDetails(string barCode)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithBarcode>();
            if (!string.IsNullOrEmpty(barCode))
            {
                var getProduct = allProducts.FirstOrDefault(x => x.Barcode == barCode || x.Number == barCode);
                if (getProduct != null)
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@product_id", getProduct.Id);
                    return await _dBProcedureRepository.GetProductInformation(parameters);
                }
            }
            return null;
        }

        public async Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid)
        {
            var list = await _customerNetpricessRepository.GetMultiple(x => x.CustomerId == orderObj.CustomerId && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date);
            return list.OrderByDescending(x => x.ValidUntil).FirstOrDefault();
        }
    }
}
