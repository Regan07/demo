using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class TurnOverReportServices : ITurnOverReportServices
    {

        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<Customer> _companyRepository;
        private readonly IDBRepository<CustomerPriority> _companyPriorityRepository;
        private readonly IDBRepository<CustomerIndustry> _companyIndustryRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<InvoiceTurnoverSummary> _invoiceTurnoverSummaryRepository;
        private readonly IAuthServices _authServices;   

        public TurnOverReportServices(IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Customer> companyRepository,
            IDBRepository<CustomerPriority> companyPriorityRepository,
            IDBRepository<CustomerIndustry> companyIndustryRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<InvoiceTurnoverSummary> invoiceTurnoverSummaryRepository,
            IAuthServices authServices
           )
        {
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _companyRepository = companyRepository;
            _companyPriorityRepository = companyPriorityRepository;
            _companyIndustryRepository = companyIndustryRepository;
            _currencyListRepository = currencyListRepository;
            _invoiceTurnoverSummaryRepository = invoiceTurnoverSummaryRepository;
            _authServices = authServices;
        }

        public async Task<List<TurnOverReportPerYearForDashboard>> GetOverallTurnoverResult(bool forDashboard, TurnoverRequestModel model)
        {
            if (forDashboard)
            {
                return await GetOptimizedTurnoverResultForDashboard();
            }
            else
            {
                return await GetTurnoverResultForReports(model);
            }
        }

        private async Task<List<TurnOverReportPerYearForDashboard>> GetOptimizedTurnoverResultForDashboard()
        {
            var result = new List<TurnOverReportPerYearForDashboard>();
            var currentYear = DateTime.Now.Year;
            var years = new List<int>() { currentYear, currentYear - 1, currentYear - 2 };

            // Use the optimized query on InvoiceTurnoverSummary table instead of complex joins
            var summaryRecords = await _invoiceTurnoverSummaryRepository.GetMultiple(x => 
                x.IsCompleted && 
                x.InvoiceYear.HasValue && 
                years.Contains(x.InvoiceYear.Value));

            var yearlyGroupedSummaries = summaryRecords
                .Where(x => x.InvoiceYear.HasValue)
                .GroupBy(y => y.InvoiceYear.Value)
                .OrderBy(z => z.Key);

            var monthList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };

            foreach (var yearlySummaries in yearlyGroupedSummaries)
            {
                var yearTurnoverModel = new TurnOverReportPerYearForDashboard
                {
                    Year = yearlySummaries.Key,
                    ResultsPerMonth = new List<decimal>()
                };

                var yearSummaries = yearlySummaries.ToList();

                // Calculate yearly totals from pre-calculated summary data
                yearTurnoverModel.TotalCost = yearSummaries.Sum(x => x.TotalCostNOK ?? 0);
                
                var basicTurnover = yearSummaries.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK ?? 0);
                var basicTurnoverWithoutVat = yearSummaries.Where(x => (x.Vat ?? 0) == 0).Sum(x => x.SumExVatNOK ?? 0);
                yearTurnoverModel.TurnOver = basicTurnover + basicTurnoverWithoutVat;

                var totalDBNOK = yearSummaries.Sum(x => x.TotalDBNOK ?? 0);
                var totalSumExVatNOK = yearSummaries.Sum(x => x.SumExVatNOK ?? 0);
                if (totalSumExVatNOK > 0)
                {
                    yearTurnoverModel.AverageDG = (totalDBNOK * 100) / totalSumExVatNOK;
                }
                else
                {
                    yearTurnoverModel.AverageDG = totalDBNOK * 100;
                }

                // Calculate monthly totals
                var monthlyGroupedSummaries = yearSummaries
                    .Where(x => x.InvoiceMonth.HasValue)
                    .GroupBy(y => y.InvoiceMonth.Value);

                foreach (var month in monthList)
                {
                    decimal totalMonthTurnOver = 0;
                    var monthSummaries = monthlyGroupedSummaries.FirstOrDefault(x => x.Key == month)?.ToList();
                    
                    if (monthSummaries != null && monthSummaries.Any())
                    {
                        var monthBasicTurnover = monthSummaries.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK ?? 0);
                        var monthBasicTurnoverWithoutVat = monthSummaries.Where(x => (x.Vat ?? 0) == 0).Sum(x => x.SumExVatNOK ?? 0);
                        totalMonthTurnOver = monthBasicTurnover + monthBasicTurnoverWithoutVat;
                    }
                    
                    yearTurnoverModel.ResultsPerMonth.Add(totalMonthTurnOver);
                }

                result.Add(yearTurnoverModel);
            }

            return result;
        }

        private async Task<List<TurnOverReportPerYearForDashboard>> GetTurnoverResultForReports(TurnoverRequestModel model)
        {
            // For non-dashboard reports, we can still use the optimized approach but with filters
            var result = new List<TurnOverReportPerYearForDashboard>();

            // Build the query based on the model filters
            var summaryRecords = await _invoiceTurnoverSummaryRepository.GetMultiple(x => 
                x.IsCompleted && 
                x.InvoiceDate.HasValue && 
                x.InvoiceDate >= model.Start && 
                x.InvoiceDate <= model.End);

            var summariesList = summaryRecords.ToList();

            // Apply filters
            if (model.CustomerId != null && model.CustomerId > 0)
            {
                summariesList = summariesList.Where(x => x.CustomerId == model.CustomerId).ToList();
            }
            if (model.CustomerGroupId != null && model.CustomerGroupId > 0)
            {
                summariesList = summariesList.Where(x => x.CustomerGroupId == model.CustomerGroupId).ToList();
            }
            if (model.Industry != null && model.Industry > 0)
            {
                summariesList = summariesList.Where(x => x.CustomerIndustryId == model.Industry).ToList();
            }

            var yearlyGroupedSummaries = summariesList
                .Where(x => x.InvoiceYear.HasValue)
                .GroupBy(y => y.InvoiceYear.Value)
                .OrderBy(z => z.Key);

            var monthList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };

            foreach (var yearlySummaries in yearlyGroupedSummaries)
            {
                var yearTurnoverModel = new TurnOverReportPerYearForDashboard
                {
                    Year = yearlySummaries.Key,
                    ResultsPerMonth = new List<decimal>()
                };

                var yearSummaries = yearlySummaries.ToList();

                // Calculate yearly totals from pre-calculated summary data
                yearTurnoverModel.TotalCost = yearSummaries.Sum(x => x.TotalCostNOK ?? 0);
                
                var basicTurnover = yearSummaries.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK ?? 0);
                var basicTurnoverWithoutVat = yearSummaries.Where(x => (x.Vat ?? 0) == 0).Sum(x => x.SumExVatNOK ?? 0);
                yearTurnoverModel.TurnOver = basicTurnover + basicTurnoverWithoutVat;

                var totalDBNOK = yearSummaries.Sum(x => x.TotalDBNOK ?? 0);
                var totalSumExVatNOK = yearSummaries.Sum(x => x.SumExVatNOK ?? 0);
                if (totalSumExVatNOK > 0)
                {
                    yearTurnoverModel.AverageDG = (totalDBNOK * 100) / totalSumExVatNOK;
                }
                else
                {
                    yearTurnoverModel.AverageDG = totalDBNOK * 100;
                }

                // Calculate monthly totals
                var monthlyGroupedSummaries = yearSummaries
                    .Where(x => x.InvoiceMonth.HasValue)
                    .GroupBy(y => y.InvoiceMonth.Value);

                foreach (var month in monthList)
                {
                    decimal totalMonthTurnOver = 0;
                    var monthSummaries = monthlyGroupedSummaries.FirstOrDefault(x => x.Key == month)?.ToList();
                    
                    if (monthSummaries != null && monthSummaries.Any())
                    {
                        var monthBasicTurnover = monthSummaries.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK ?? 0);
                        var monthBasicTurnoverWithoutVat = monthSummaries.Where(x => (x.Vat ?? 0) == 0).Sum(x => x.SumExVatNOK ?? 0);
                        totalMonthTurnOver = monthBasicTurnover + monthBasicTurnoverWithoutVat;
                    }
                    
                    yearTurnoverModel.ResultsPerMonth.Add(totalMonthTurnOver);
                }

                result.Add(yearTurnoverModel);
            }

            return result;
        }

        public async Task<List<TurnOverReportPerYearForCustomerGrouping>> GetOverallTurnoverResultForCustomerGrouping(TurnoverRequestModel model)
        {
            var result = new List<TurnOverReportPerYearForCustomerGrouping>();
            var invoices = new List<Invoice>();

            var allCustomers = await _companyRepository.GetAll();
            var allPriorities = await _companyPriorityRepository.GetAll();
            var allIndustries = await _companyIndustryRepository.GetAll();
            var invoiceList = await _invoiceRepository.GetMultiple(x => x.Invoice_Date != null && x.Invoice_Date >= model.Start && x.Invoice_Date <= model.End && x.Status == Constants.INVOICE_STATUS_COMPLETED);
            invoices = invoiceList.ToList();
            if (model.CustomerId != null && model.CustomerId > 0)
            {
                invoices = invoices.Where(x => x.Customer_Id == model.CustomerId).ToList();
            }
            if (model.CustomerGroupId != null && model.CustomerGroupId > 0)
            {
                var getAllCustomerIds = allCustomers.Where(x => x.Priority == model.CustomerGroupId).Select(x => x.Id).ToList();
                invoices = invoices.Where(x => getAllCustomerIds.Contains(x.Customer_Id ?? 0)).ToList();
            }
            if (model.Industry != null && model.Industry > 0)
            {
                var getAllCustomerIds = allCustomers.Where(x => x.Customer_Industry == model.Industry).Select(x => x.Id).ToList();
                invoices = invoices.Where(x => getAllCustomerIds.Contains(x.Customer_Id ?? 0)).ToList();
            }

            var invoiceIds = invoices.Select(x => x.Id).ToList();
            var allInvoiceItems = new List<InvoiceItem>();
            if (invoiceIds != null)
            {
                var list = await _invoiceItemRepository.GetMultiple(x => invoiceIds.Contains(x.Invoice_Id));
                allInvoiceItems = list.ToList();
            }

            var monthList = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            var yearlyGroupedInvoices = invoices.OrderBy(x => x.Invoice_Date).GroupBy(y => y.Invoice_Date.Value.Year).OrderBy(z => z.Key);

            foreach (var yearlyInvoices in yearlyGroupedInvoices)
            {

                var yearTurnoverModel = new TurnOverReportPerYearForCustomerGrouping();
                yearTurnoverModel.Year = yearlyInvoices.Key;
                yearTurnoverModel.AverageDG = 0;
                var yearlyConstructedInvoices = await ConstructInvoiceModel(yearlyInvoices.ToList(), allInvoiceItems.ToList(), new List<CustomerIndustry>(), new List<CustomerPriority>());
                var yearReportModel = ConstructTurnOverReportModelForReports(yearlyConstructedInvoices);

                // Year calculations
                yearTurnoverModel.TotalCost = yearReportModel.TotalCost;
                yearTurnoverModel.TurnOver = yearReportModel.TotalTurnover;
                yearTurnoverModel.AverageDG = yearReportModel.AverageDG;

                yearTurnoverModel.ResultsPerCustomer = new List<TurnOverReportPerCustomer>();

                var groupedByCustomerList = yearlyConstructedInvoices.GroupBy(x => x.CustomerId);
                foreach (var customer in groupedByCustomerList)
                {
                    TurnOverReportPerCustomer turnOverReportPerCustomer = new TurnOverReportPerCustomer();
                    turnOverReportPerCustomer.CustomerName = customer.FirstOrDefault().CustomerName;
                    turnOverReportPerCustomer.CustomerId = customer.Key;
                    turnOverReportPerCustomer.ResultsPerMonth = new List<decimal>();

                    var monthgrouped = customer.GroupBy(y => y.InvoiceDate.Value.Month);
                    foreach (var item in monthList)
                    {
                        decimal totalMonthTurnOver = 0;
                        var monthInvoices = monthgrouped.FirstOrDefault(x => x.Key == item)?.ToList();
                        if (monthInvoices != null)
                        {
                            var BasicTurnover = monthInvoices.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK);
                            var BasicTurnoverWithoutVat = monthInvoices.Where(x => x.Vat == 0).Sum(x => x.SumExVatNOK);
                            var TotalTurnover = BasicTurnover + BasicTurnoverWithoutVat;
                            totalMonthTurnOver = TotalTurnover;
                        }
                        turnOverReportPerCustomer.ResultsPerMonth.Add(totalMonthTurnOver);
                    }
                    turnOverReportPerCustomer.Total = turnOverReportPerCustomer.ResultsPerMonth.Sum(x => x);
                    yearTurnoverModel.ResultsPerCustomer.Add(turnOverReportPerCustomer);
                }

                result.Add(yearTurnoverModel);

            }

            return result;
        }

        public async Task<TurnoverResultModel> GetTurnoverData(TurnoverRequestModel model)
        {
            var turnoverResult = new TurnoverResultModel();
            var allCustomers = await _companyRepository.GetAll();
            var allPriorities = await _companyPriorityRepository.GetAll();
            var allIndustries = await _companyIndustryRepository.GetAll();
            var invoiceList = await _invoiceRepository.GetMultiple(x => x.Invoice_Date != null && x.Invoice_Date >= model.Start && x.Invoice_Date <= model.End && x.Status == Constants.INVOICE_STATUS_COMPLETED);
            var getInvoices = invoiceList.ToList();
            if (model.CustomerId != null && model.CustomerId > 0)
            {
                getInvoices = getInvoices.Where(x => x.Customer_Id == model.CustomerId).ToList();
            }
            if (model.CustomerGroupId != null && model.CustomerGroupId > 0)
            {
                var getAllCustomerIds = allCustomers.Where(x => x.Priority == model.CustomerGroupId).Select(x => x.Id).ToList();
                getInvoices = getInvoices.Where(x => getAllCustomerIds.Contains(x.Customer_Id ?? 0)).ToList();
            }
            if (model.Industry != null && model.Industry > 0)
            {
                var getAllCustomerIds = allCustomers.Where(x => x.Customer_Industry == model.Industry).Select(x => x.Id).ToList();
                getInvoices = getInvoices.Where(x => getAllCustomerIds.Contains(x.Customer_Id ?? 0)).ToList();
            }

            var invoiceIds = getInvoices.Select(x => x.Id).ToList();
            var allInvoiceItems = new List<InvoiceItem>();
            if (invoiceIds != null)
            {
                var list = await _invoiceItemRepository.GetMultiple(x => invoiceIds.Contains(x.Invoice_Id));
                allInvoiceItems = list.ToList();
            }

            turnoverResult.Start = model.Start;
            turnoverResult.End = model.End;
            if (getInvoices != null)
            {
                var listOfInvoices = await ConstructInvoiceModel(getInvoices, allInvoiceItems, allIndustries.ToList(), allPriorities.ToList());

                turnoverResult.BasicTurnover = listOfInvoices.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK);
                turnoverResult.BasicTurnoverWithoutVat = listOfInvoices.Where(x => x.Vat == 0).Sum(x => x.SumExVatNOK);
                turnoverResult.TotalTurnover = turnoverResult.BasicTurnover + turnoverResult.BasicTurnoverWithoutVat;
                turnoverResult.TotalVat = listOfInvoices.Sum(x => x.Vat);
                turnoverResult.TotalCost = listOfInvoices.Sum(x => x.TotalCostNOK);
                var totalDB = listOfInvoices.Sum(x => x.TotalDBNOK);
                var totalSumExVat = listOfInvoices.Sum(x => x.SumExVatNOK);
                if (totalSumExVat > 0) turnoverResult.AverageDG = ((totalDB * 100) / totalSumExVat);
                else turnoverResult.AverageDG = (totalDB * 100);

                turnoverResult.InvoiceRecords = listOfInvoices;
            }
            return turnoverResult;
        }

        public async Task<List<TurnOverReportPerCustomer>> GetTurnOverReportPerCustomers(TurnoverRequestModel model)
        {
            List<TurnOverReportPerCustomer> result = new List<TurnOverReportPerCustomer>();
            var reportResult = await GetTurnoverData(model);
            if (reportResult != null && reportResult.InvoiceRecords != null)
            {
                var groupedByCustomerList = reportResult.InvoiceRecords.GroupBy(x => x.CustomerId);
                foreach (var customer in groupedByCustomerList)
                {
                    TurnOverReportPerCustomer turnOverReportPerCustomer = new TurnOverReportPerCustomer();
                    turnOverReportPerCustomer.CustomerName = customer.FirstOrDefault().CustomerName;
                    turnOverReportPerCustomer.CustomerId = customer.Key;
                    var BasicTurnover = customer.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK);
                    var BasicTurnoverWithoutVat = customer.Where(x => x.Vat == 0).Sum(x => x.SumExVatNOK);
                    var TotalTurnover = BasicTurnover + BasicTurnoverWithoutVat;
                    turnOverReportPerCustomer.Total = TotalTurnover;
                    result.Add(turnOverReportPerCustomer);
                }
            }
            return result;
        }

        public async Task<List<InvoiceTurnoverModel>> ConstructInvoiceModel(List<Invoice> getInvoices, List<InvoiceItem> allInvoiceItems, List<CustomerIndustry> allIndustries, List<CustomerPriority> allPriorities)
        {
            var listOfInvoices = new List<InvoiceTurnoverModel>();
            foreach (var item in getInvoices)
            {
                InvoiceTurnoverModel turnoverModel = new InvoiceTurnoverModel();
                var getCustomer = item.CustomerData != null ? JsonConvert.DeserializeObject<Customer>(item.CustomerData) : null;
                turnoverModel.Number = item.Number;
                if (getCustomer != null)
                {
                    turnoverModel.CustomerId = getCustomer.Id;
                    turnoverModel.CustomerName = getCustomer.Name;
                    var getPriority = allPriorities.FirstOrDefault(x => x.Id == getCustomer.Priority);
                    if (getPriority != null)
                    {
                        turnoverModel.CustomerGroupName = getPriority.Name;
                    }
                    var getIndustry = allIndustries.FirstOrDefault(x => x.Id == getCustomer.Customer_Industry);
                    if (getIndustry != null)
                    {
                        turnoverModel.Industry = getIndustry.Name;
                    }
                }
                turnoverModel.InvoiceDate = item.Invoice_Date;

                var invoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == item.Id).ToList();
                if (invoiceItems == null)
                {
                    invoiceItems = new List<InvoiceItem>();
                }

                var getInvoiceValues = await getInvoiceValue(item, invoiceItems);
                turnoverModel.SumExVat = item.Total_Sum ?? 0;
                turnoverModel.SumExVatNOK = getInvoiceValues.Total_Sum;
                var getVatValue = getInvoiceValues.Grand_Total - getInvoiceValues.Total_Sum;
                turnoverModel.Currency = getInvoiceValues.Currency;
                turnoverModel.Vat = getVatValue;
                turnoverModel.VatRef = Math.Abs(getVatValue);
                turnoverModel.Total = Math.Floor(getInvoiceValues.Grand_Total);
                turnoverModel.DG = item.DG_Percentage ?? 0;
                turnoverModel.TotalCostNOK = getInvoiceValues.TotalCostNOK;
                turnoverModel.TotalDBNOK = getInvoiceValues.TotalDBNOK;
                turnoverModel.TotalDB = getInvoiceValues.TotalDB;

                var getRoundDownValue = getInvoiceValues.Total_Sum + getVatValue;
                var getRoundDown = getRoundDownValue.ToString("F");
                var getSplittedValue = getRoundDown.Split(Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                var getValue = "0.00";
                if (getSplittedValue.Count() >= 2)
                {
                    getValue = $"0.{getSplittedValue[1]}";
                }

                decimal parsedValue = 0;
                if (decimal.TryParse(getValue, NumberStyles.Any, CultureInfo.InvariantCulture, out parsedValue))
                {
                }
                else if (decimal.TryParse(getValue, NumberStyles.Any, CultureInfo.GetCultureInfo("nb-NO"), out parsedValue))
                { }

                turnoverModel.RoundDown = parsedValue;
                turnoverModel.InvoiceType = item.Type;
                listOfInvoices.Add(turnoverModel);
            }

            return listOfInvoices.OrderBy(x => x.CustomerName).ToList();

        }

        public TurnOverReportModelForReports ConstructTurnOverReportModelForReports(List<InvoiceTurnoverModel> listOfInvoices)
        {
            var turnoverResult = new TurnOverReportModelForReports();
            turnoverResult.BasicTurnover = listOfInvoices.Where(x => x.VatRef > 0).Sum(x => x.SumExVatNOK);
            turnoverResult.BasicTurnoverWithoutVat = listOfInvoices.Where(x => x.Vat == 0).Sum(x => x.SumExVatNOK);
            turnoverResult.TotalTurnover = turnoverResult.BasicTurnover + turnoverResult.BasicTurnoverWithoutVat;
            turnoverResult.TotalVat = listOfInvoices.Sum(x => x.Vat);
            turnoverResult.TotalCost = listOfInvoices.Sum(x => x.TotalCostNOK);
            var totalDB = listOfInvoices.Sum(x => x.TotalDBNOK);
            var totalSumExVat = listOfInvoices.Sum(x => x.SumExVatNOK);
            if (totalSumExVat > 0) turnoverResult.AverageDG = ((totalDB * 100) / totalSumExVat);
            else turnoverResult.AverageDG = (totalDB * 100);

            turnoverResult.InvoiceRecords = listOfInvoices;

            return turnoverResult;
        }


        public async Task<string> ExportTurnoverData(TurnoverRequestModel model)
        {
            if (model.GroupByCustomer && !model.GroupByYear && !model.GroupByMonth)
            {
                var data = await GetTurnOverReportPerCustomers(model);
                return prepareExcelForPerCustomerReport(data);
            }
            else if (model.GroupByCustomer && (model.GroupByYear || model.GroupByMonth))
            {
                var data = await GetOverallTurnoverResultForCustomerGrouping(model);
                return prepareExcelForPerCustomerWithPeriodReport(model, data);
            }
            else if (model.GroupByYear || model.GroupByMonth)
            {
                var data = await GetOverallTurnoverResult(false, model);
                return ConstructTurnoverDataXlsx(null, data, model);
            }
            else
            {
                var data = await GetTurnoverData(model);
                return ConstructTurnoverDataXlsx(data, null, null);
            }
        }

        private async Task<InvoiceConvertModel> getInvoiceValue(Invoice invoice, List<InvoiceItem> invoiceItems)
        {
            InvoiceConvertModel invoiceConvertModel = new InvoiceConvertModel();
            if (invoice != null)
            {
                var totalCostOfItems = invoiceItems.Any() ? invoiceItems.Sum(x => x.Cost) ?? 0 : 0;
                var totalDBOfItems = invoiceItems.Any() ? invoiceItems.Sum(x => x.DB) ?? 0 : 0;
                var currencyObj = await _currencyListRepository.GetSingle(x => x.Id == invoice.InvoiceCurrencyId);
                var currencyName = "NOK";
                if (currencyObj != null)
                {
                    currencyName = currencyObj.Name;
                }

                decimal? exchangeRate = 1;
                if (currencyName != "NOK")
                {
                    exchangeRate = invoice.CurrencyRate;
                }
                if (exchangeRate == null) exchangeRate = 1;
                var totalSum = invoice.Total_Sum ?? 0;
                decimal invoiceValue = totalSum * (decimal)exchangeRate;
                invoiceConvertModel.Total_Sum = invoiceValue;

                var totalCost = totalCostOfItems * (decimal)exchangeRate;
                invoiceConvertModel.TotalCostNOK = totalCost;

                var totalDB = totalDBOfItems * (decimal)exchangeRate;
                invoiceConvertModel.TotalDBNOK = totalDB;

                var grandTotal = invoice.Grand_Total ?? 0;
                decimal invoiceValueTotal = (grandTotal + invoice.Rounding_Value ?? 0) * (decimal)exchangeRate;
                invoiceConvertModel.Grand_Total = invoiceValueTotal;
                invoiceConvertModel.Currency = currencyName;
                invoiceConvertModel.TotalDB = totalDBOfItems;
                return invoiceConvertModel;
            }
            else return invoiceConvertModel; 
        }

        private string ConstructTurnoverDataXlsx(TurnoverResultModel turnoverResult,
                                                List<TurnOverReportPerYearForDashboard> overallTurnoverResult,
                                                TurnoverRequestModel model)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Omsetningsrapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Omsetningsrapport");
                int row = 0;
                //Headers
                row++;
                if (model != null && (model.GroupByYear || model.GroupByMonth))
                {
                    int index = 1;
                    foreach (var report in overallTurnoverResult)
                    {
                        worksheet.Cells[$"A{row}"].Value = "År";
                        worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"B{row}"].Value = "Omsetning";
                        worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"C{row}"].Value = "Kost";
                        worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"D{row}"].Value = "DG";
                        worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                        row++;
                        worksheet.Cells[$"A{row}"].Value = report.Year;
                        float totalTurnover = (float)Math.Round(report.TurnOver, 2, MidpointRounding.AwayFromZero);
                        var totalTunroverFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalTurnover, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"B{row}"].Value = totalTunroverFormat;
                        float totalcost = (float)Math.Round(report.TotalCost, 2, MidpointRounding.AwayFromZero);
                        var totalCostFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalcost, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"C{row}"].Value = totalCostFormat;
                        float totalDG = (float)Math.Round(report.AverageDG, 2, MidpointRounding.AwayFromZero);
                        var totalDgFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalDG, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"D{row}"].Value = totalDgFormat;

                        if (model.GroupByMonth)
                        {
                            row++;
                            var alphabets = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };
                            var monthsList = new List<string>() { "jan.", "feb.", "mars", "april", "mai", "juni", "juli", "aug.", "sep.", "okt.", "nov.", "des." };

                            var firstMonth = index == 1 ? model.Start.Month - 1 : 0;
                            var lastMonth = index == overallTurnoverResult.Count() ? model.End.Month - 1 : 11;
                            var months = new List<string>();
                            var resultsPerMonth = new List<decimal>();
                            for (int i = firstMonth; i <= lastMonth; i++)
                            {
                                months.Add(monthsList[i]);
                                resultsPerMonth.Add(report.ResultsPerMonth[i]);
                            }
                            monthsList = months;
                            report.ResultsPerMonth = resultsPerMonth;

                            int column = 0;
                            // month Headers
                            foreach (var month in monthsList)
                            {
                                worksheet.Cells[$"{alphabets[column]}{row}"].Value = monthsList[column];
                                worksheet.Cells[$"{alphabets[column]}{row}"].Style.Font.Bold = true;
                                column++;
                            }
                            column = 0;
                            row++;
                            // month values
                            foreach (var month in monthsList)
                            {
                                float value = (float)Math.Round(report.ResultsPerMonth[column], 2, MidpointRounding.AwayFromZero);
                                worksheet.Cells[$"{alphabets[column]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(value, 2, MidpointRounding.AwayFromZero));
                                column++;
                            }
                        }
                        row++;
                        index++;
                    }
                }
                else
                {
                    worksheet.Cells[$"B{row}"].Value = "Periode";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = turnoverResult.Start != null ? turnoverResult.Start.ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[$"D{row}"].Value = turnoverResult.End != null ? turnoverResult.End.ToString("dd.MM.yyyy") : string.Empty;
                    worksheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    row++;
                    worksheet.Cells[$"B{row}"].Value = "Grunnlag omsetning:";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    float basicTurnover = (float)Math.Round(turnoverResult.BasicTurnover, 2, MidpointRounding.AwayFromZero);
                    var basicTurnoverFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(basicTurnover, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"C{row}"].Value = basicTurnoverFormat;
                    worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[$"D{row}"].Value = "mva";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    float totalVat = (float)Math.Round(turnoverResult.TotalVat, 2, MidpointRounding.AwayFromZero);
                    var totalVatFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalVat, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"E{row}"].Value = totalVatFormat;
                    worksheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    row++;
                    worksheet.Cells[$"B{row}"].Value = "Grunnlag omsetning uten moms:";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    float basicTurnoverWithoutVat = (float)Math.Round(turnoverResult.BasicTurnoverWithoutVat, 2, MidpointRounding.AwayFromZero);
                    var basicTurnoverWithoutVatFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(basicTurnoverWithoutVat, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"C{row}"].Value = basicTurnoverWithoutVatFormat;
                    worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    worksheet.Cells[$"D{row}"].Value = "Sum kostnader:";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    float totalKost = (float)Math.Round(turnoverResult.TotalCost, 2, MidpointRounding.AwayFromZero);
                    var totalKostFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalKost, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"E{row}"].Value = totalKostFormat;
                    worksheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    row++;
                    worksheet.Cells[$"B{row}"].Value = "Sum omsetning netto:";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    float totalTurnover = (float)Math.Round(turnoverResult.TotalTurnover, 2, MidpointRounding.AwayFromZero);
                    var totalTurnoverFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalTurnover, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"C{row}"].Value = totalTurnoverFormat;
                    worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    worksheet.Cells[$"D{row}"].Value = "Gjennomsnitt DG:";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    float averageDG = (float)Math.Round(turnoverResult.AverageDG, 2, MidpointRounding.AwayFromZero);
                    var averageDGFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(averageDG, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"E{row}"].Value = averageDGFormat;
                    worksheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    row = row + 2;
                    worksheet.Cells[$"A{row}"].Value = "Nr.";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Kunde";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Kundegruppe";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Bransjer";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = "Fakturadato";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "Valuta";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "eks.mva";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"H{row}"].Value = "eks.mva NOK";
                    worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"I{row}"].Value = "mva";
                    worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"J{row}"].Value = "Totalt NOK";
                    worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"K{row}"].Value = "Avrund";
                    worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"L{row}"].Value = "Totalt kost NOK";
                    worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"M{row}"].Value = "DB (NOK)";
                    worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"N{row}"].Value = "DG";
                    worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                    foreach (var item in turnoverResult.InvoiceRecords)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = item.Number;
                        worksheet.Cells[$"B{row}"].Value = item.CustomerName;
                        worksheet.Cells[$"C{row}"].Value = item.CustomerGroupName;
                        worksheet.Cells[$"D{row}"].Value = item.Industry;
                        worksheet.Cells[$"E{row}"].Value = item.InvoiceDate != null ? item.InvoiceDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        worksheet.Cells[$"F{row}"].Value = item.Currency;
                        float sumExVat = (float)Math.Round(item.SumExVat, 2, MidpointRounding.AwayFromZero);
                        var sumExVatFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"G{row}"].Value = sumExVatFormat;
                        worksheet.Cells[$"G{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float sumExVatNOK = (float)Math.Round(item.SumExVatNOK, 2, MidpointRounding.AwayFromZero);
                        var sumExVatFormatNOK = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(sumExVatNOK, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"H{row}"].Value = sumExVatFormatNOK;
                        worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float vat = (float)Math.Round(item.Vat, 2, MidpointRounding.AwayFromZero);
                        var vatFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(vat, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"I{row}"].Value = string.IsNullOrEmpty(vatFormat) ? "0,00" : vatFormat;
                        worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float total = (float)Math.Round(item.Total, 2, MidpointRounding.AwayFromZero);
                        var totalFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(total, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"J{row}"].Value = totalFormat;
                        worksheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float roundDown = item.InvoiceType != 1 ? (float)Math.Round(item.RoundDown, 2, MidpointRounding.AwayFromZero) : (float)Math.Round(-item.RoundDown, 2, MidpointRounding.AwayFromZero);
                        var roundDownFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(roundDown, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"K{row}"].Value = roundDownFormat;
                        worksheet.Cells[$"K{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float totalCostNOK = (float)Math.Round(item.TotalCostNOK, 2, MidpointRounding.AwayFromZero);
                        var totalCostNOKFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalCostNOK, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"L{row}"].Value = string.IsNullOrEmpty(totalCostNOKFormat) ? "0,00" : totalCostNOKFormat;
                        worksheet.Cells[$"L{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float dbNOK = (float)Math.Round(item.TotalDBNOK, 2, MidpointRounding.AwayFromZero);
                        var dbNOKFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(dbNOK, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"M{row}"].Value = string.IsNullOrEmpty(dbNOKFormat) ? "0,00" : dbNOKFormat;
                        worksheet.Cells[$"M{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        float dg = (float)Math.Round(item.DG, 2, MidpointRounding.AwayFromZero);
                        var dgFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(dg, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"N{row}"].Value = string.IsNullOrEmpty(dgFormat) ? "0,00" : dgFormat;
                        worksheet.Cells[$"N{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    }
                }
                for (int i = 1; i <= 14; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private string prepareExcelForPerCustomerReport(List<TurnOverReportPerCustomer> turnOverReportPerCustomers)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Omsetningsrapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Omsetningsrapport");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Kunde";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Total";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                foreach (var item in turnOverReportPerCustomers)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = item.CustomerName;
                    worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((double)item.Total, 2, MidpointRounding.AwayFromZero));
                }

                for (int i = 1; i <= 14; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private string prepareExcelForPerCustomerWithPeriodReport(TurnoverRequestModel model, List<TurnOverReportPerYearForCustomerGrouping> turnOverReportPerYearForCustomerGroupings)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Omsetningsrapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Omsetningsrapport");
                int row = 0;

                var alphabets = new List<string>() { "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M" };
                var monthsList = new List<string>() { "jan.", "feb.", "mars", "april", "mai", "juni", "juli", "aug.", "sep.", "okt.", "nov.", "des." };

                foreach (var report in turnOverReportPerYearForCustomerGroupings)
                {
                    //Headers
                    row++;

                    worksheet.Cells[$"A{row}"].Value = "År";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Omsetning";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Kost";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "DG";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                    row++;
                    worksheet.Cells[$"A{row}"].Value = report.Year;
                    double totalTurnover = (double)Math.Round(report.TurnOver, 2, MidpointRounding.AwayFromZero);
                    var totalTunroverFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalTurnover, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"B{row}"].Value = totalTunroverFormat;
                    double totalcost = (double)Math.Round(report.TotalCost, 2, MidpointRounding.AwayFromZero);
                    var totalCostFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalcost, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"C{row}"].Value = totalCostFormat;
                    double totalDG = (double)Math.Round(report.AverageDG, 2, MidpointRounding.AwayFromZero);
                    var totalDgFormat = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalDG, 2, MidpointRounding.AwayFromZero));
                    worksheet.Cells[$"D{row}"].Value = totalDgFormat;

                    //set headers
                    row++;
                    worksheet.Cells[$"A{row}"].Value = "Kunde";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    if (model.GroupByMonth)
                    {

                        int column = 0;
                        // month Headers
                        foreach (var month in monthsList)
                        {
                            worksheet.Cells[$"{alphabets[column]}{row}"].Value = monthsList[column];
                            worksheet.Cells[$"{alphabets[column]}{row}"].Style.Font.Bold = true;
                            column++;
                        }

                        worksheet.Cells[$"N{row}"].Value = "Total";
                        worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                    }
                    else
                    {
                        worksheet.Cells[$"B{row}"].Value = "Total";
                        worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    }

                    Dictionary<string, decimal> totalPerMonths = new Dictionary<string, decimal>();
                    decimal grandTotal = 0;

                    foreach (var perCustomer in report.ResultsPerCustomer)
                    {
                        if (model.GroupByMonth)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = perCustomer.CustomerName;

                            int column = 0;
                            // month Headers
                            foreach (var month in monthsList)
                            {
                                var totalValuePerMonth = perCustomer.ResultsPerMonth[column];
                                worksheet.Cells[$"{alphabets[column]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((double)totalValuePerMonth, 2, MidpointRounding.AwayFromZero));

                                if (totalPerMonths.ContainsKey(month))
                                {
                                    var existingVal = totalPerMonths[month];
                                    existingVal = existingVal + totalValuePerMonth;
                                    totalPerMonths[month] = existingVal;
                                }
                                else
                                {
                                    totalPerMonths.Add(month, totalValuePerMonth);
                                }

                                column++;
                            }

                            double totalValuePerCustomer = (double)Math.Round(perCustomer.Total, 2, MidpointRounding.AwayFromZero);
                            grandTotal = grandTotal + perCustomer.Total;
                            worksheet.Cells[$"N{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalValuePerCustomer, 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                        }
                        else
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = perCustomer.CustomerName;
                            double totalValuePerCustomer = (double)Math.Round(perCustomer.Total, 2, MidpointRounding.AwayFromZero);
                            worksheet.Cells[$"B{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalValuePerCustomer, 2, MidpointRounding.AwayFromZero));
                        }

                    }

                    if (model.GroupByMonth)
                    {
                        //set the last total row
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Total";
                        worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                        int columnOfExcel = 0;
                        // month Headers
                        foreach (var month in monthsList)
                        {
                            decimal totalValuePerMonth = 0;
                            if (totalPerMonths.ContainsKey(month))
                            {
                                totalValuePerMonth = totalPerMonths[month];
                            }
                            worksheet.Cells[$"{alphabets[columnOfExcel]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((double)totalValuePerMonth, 2, MidpointRounding.AwayFromZero));
                            worksheet.Cells[$"{alphabets[columnOfExcel]}{row}"].Style.Font.Bold = true;
                            columnOfExcel++;
                        }

                        //set the grand total
                        worksheet.Cells[$"N{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round((double)grandTotal, 2, MidpointRounding.AwayFromZero));
                        worksheet.Cells[$"N{row}"].Style.Font.Bold = true;
                    }

                }

                for (int i = 1; i <= 14; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }

            return filePath;
        }
    }
}
