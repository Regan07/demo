using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph.SecurityNamespace;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using OfficeOpenXml;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class CustomerHangfireServices : ICustomerHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IMapper _mapper;
        public CustomerHangfireServices(IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ISmtpConfiguration smtpConfiguration,
            IMapper mapper)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _smtpConfiguration = smtpConfiguration;
            _mapper = mapper;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public DynamicParameters ConstructPaginationParams(CustomerPaginationRequest paginationRequest, int userId)
        {
            // When ever add a new param here, Please add the param following procedures. 1. P_PaginateCustomers 2. P_GetCustomerPaginationTotalCount 2. P_PaginateCustomersForReport

            string searchTerm = !string.IsNullOrEmpty(paginationRequest.search) ? paginationRequest.search : string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            DynamicParameters parameters = new DynamicParameters();

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "name";

            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            var customerTypes = string.Empty;

            if (paginationRequest.ContactTypes != null && paginationRequest.ContactTypes.Any())
            {
                customerTypes = JsonConvert.SerializeObject(paginationRequest.ContactTypes);
            }
            parameters.Add("@customerTypes", customerTypes);

            parameters.Add("@customerpriority", paginationRequest.CustomerPriority);
            if (paginationRequest.Status == null) paginationRequest.Status = -1;
            parameters.Add("@status", paginationRequest.Status);

            parameters.Add("@meetingstatusid", paginationRequest.MeetingStatusId ?? 0);
            parameters.Add("@meetingtypeid", paginationRequest.MeetingTypeId ?? 0);
            parameters.Add("@havingWithPastIncompleteAppointment", paginationRequest.HavingWithPastIncompleteAppointment == true ? 1 : 0);

            parameters.Add("@nextVisitFrom", paginationRequest.NextVisitFrom);
            parameters.Add("@nextVisitTill", paginationRequest.NextVisitTill);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Any())
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            var ids = string.Empty;
            if (paginationRequest != null && paginationRequest.Ids != null && paginationRequest.Ids.Any())
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);

            var secondaryResponsibleIds = string.Empty;
            if (paginationRequest.SecondaryResponsibleIds != null && paginationRequest.SecondaryResponsibleIds.Count > 0)
            {
                secondaryResponsibleIds = JsonConvert.SerializeObject(paginationRequest.SecondaryResponsibleIds);
            }
            parameters.Add("@secondaryResponsibleIds", secondaryResponsibleIds);

            parameters.Add("@showAvailable", (bool)paginationRequest.ShowAvailable);
            parameters.Add("@showOnlyAvailable", (bool)paginationRequest.ShowOnlyAvailable);
            parameters.Add("@showRecordsByResponsibleFor", paginationRequest.ShowRecordsByResponsibleFor ?? 0);
            parameters.Add("@customerClub", paginationRequest.CustomerClub ?? -1);
            parameters.Add("@globalsearchcustomername", (bool)paginationRequest.GlobalSearchCustomerName);

            parameters.Add("@lastNoteAddedAtFrom", paginationRequest.LastNoteAddedAt_From);
            parameters.Add("@lastNoteAddedAtTill", paginationRequest.LastNoteAddedAt_To);

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            parameters.Add("@userId", userId);

            parameters.Add("@lastinvoicedatefrom", paginationRequest.LastInvoiceDateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastInvoiceDateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@lastinvoicedateto", paginationRequest.LastInvoiceDateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastInvoiceDateTo) : "9999-01-01 00:00:00");

            parameters.Add("@lastservicedatefrom", paginationRequest.LastServiceDateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastServiceDateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@lastservicedateto", paginationRequest.LastServiceDateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastServiceDateTo) : "9999-01-01 00:00:00");

            parameters.Add("@nextservicedatefrom", paginationRequest.NextServiceDateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.NextServiceDateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@nextservicedateto", paginationRequest.NextServiceDateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.NextServiceDateTo) : "9999-01-01 00:00:00");

            string latestBookingStatusIds = string.Empty;
            if (paginationRequest.LatestBookingStatus != null && paginationRequest.LatestBookingStatus.Count > 0)
            {
                latestBookingStatusIds = JsonConvert.SerializeObject(paginationRequest.LatestBookingStatus);
            }
            parameters.Add("@latestbookingstatus", latestBookingStatusIds);

            // Add cities filter using the same approach
            string citiesFilterIds = string.Empty;
            if (paginationRequest.CitiesFilter != null && paginationRequest.CitiesFilter.Any())
            {
                citiesFilterIds = JsonConvert.SerializeObject(paginationRequest.CitiesFilter);
            }
            parameters.Add("@citiesfilter", citiesFilterIds);

            return parameters;
        }


        public async Task UpdateDiscountAndEarningWithHangfire(string dbName, string moduleType)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            if (tenant == null)
            {
                return;
            }

            IDBRepository<DiscountGroup> discountGroupsRepository = new DBRepository<DiscountGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<HourWorktypeDiscountEarning> hourWorkTypeDiscountGroupsRepository = new DBRepository<HourWorktypeDiscountEarning>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository = new DBRepository<CustomerEearningAndDiscount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            List<ProdcutHourDiscountEarningCommonModel> listOfItems = new List<ProdcutHourDiscountEarningCommonModel>();
            if (moduleType == Constants.PRODUCT)
            {
                var productDiscountGroups = await discountGroupsRepository.GetAll();
                if (productDiscountGroups != null && productDiscountGroups.Any())
                {
                    listOfItems = _mapper.Map<List<ProdcutHourDiscountEarningCommonModel>>(productDiscountGroups);
                }
            }
            if (moduleType == Constants.HOUR)
            {
                var hourDiscountGroups = await hourWorkTypeDiscountGroupsRepository.GetAll();
                if (hourDiscountGroups != null && hourDiscountGroups.Any())
                {
                    listOfItems = _mapper.Map<List<ProdcutHourDiscountEarningCommonModel>>(hourDiscountGroups);
                }
            }
            var allCustomers = await customerRepository.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithPriority>(x => x.Priority > 0 && x.GlobalSettingForMarginAndDiscount == true);
            var allCustomerEarningAndDiscounts = await customerEarningAndDiscountRepository.GetAll();

            foreach (var item in listOfItems)
            {
                var currentCustomerGroupsCustomers = allCustomers.Where(x => x.Priority == item.CustomerPriority_Id);

                foreach (var customerObj in currentCustomerGroupsCustomers)
                {
                    var currentCustomerEarningAndDiscount = allCustomerEarningAndDiscounts.Where(x => x.CustomerId == customerObj.Id && x.ModuleType == moduleType);
                    if (currentCustomerEarningAndDiscount == null)
                    {
                        currentCustomerEarningAndDiscount = new List<CustomerEearningAndDiscount>();
                    }

                    if (item.Discount != null)
                    {
                        bool addNewRecord = false;
                        var earningAndDiscountObj = currentCustomerEarningAndDiscount.FirstOrDefault(x => x.EarningOrDiscountType == Constants.DISCOUNT
                                                                && !string.IsNullOrEmpty(x.GroupIds) && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(item.Group_Id));
                        if (earningAndDiscountObj != null)
                        {
                            //this condition should not be added to the above if
                            if (earningAndDiscountObj.PercentageValue != item.Discount)
                            {
                                earningAndDiscountObj.PercentageValue = item.Discount;
                                await customerEarningAndDiscountRepository.Update(earningAndDiscountObj);
                            }
                        }
                        else
                        {
                            //add this as a new record
                            addNewRecord = true;
                        }

                        if (addNewRecord)
                        {
                            CustomerEearningAndDiscount customerEearningAndDiscount = new CustomerEearningAndDiscount();
                            customerEearningAndDiscount.CustomerId = customerObj.Id;
                            customerEearningAndDiscount.ModuleType = moduleType;
                            customerEearningAndDiscount.PercentageValue = item.Discount;
                            customerEearningAndDiscount.GroupIds = JsonConvert.SerializeObject(new List<int> { item.Group_Id });
                            customerEearningAndDiscount.EarningOrDiscountType = Constants.DISCOUNT;
                            await customerEarningAndDiscountRepository.Add(customerEearningAndDiscount);
                        }
                    }

                    if (item.Margin != null)
                    {
                        bool addNewRecord = false;
                        var earningAndDiscountObj = currentCustomerEarningAndDiscount.FirstOrDefault(x => x.EarningOrDiscountType == Constants.PRICING_MARGIN
                                                                            && !string.IsNullOrEmpty(x.GroupIds) && JsonConvert.DeserializeObject<List<int>>(x.GroupIds).Contains(item.Group_Id));
                        if (earningAndDiscountObj != null)
                        { //this condition should not be added to the above if
                            if (earningAndDiscountObj.PercentageValue != item.Margin)
                            {
                                earningAndDiscountObj.PercentageValue = item.Margin;
                                await customerEarningAndDiscountRepository.Update(earningAndDiscountObj);
                            }
                        }
                        else
                        {
                            //add this a a new record
                            addNewRecord = true;
                        }
                        if (addNewRecord)
                        {
                            CustomerEearningAndDiscount customerEearningAndDiscount = new CustomerEearningAndDiscount();
                            customerEearningAndDiscount.CustomerId = customerObj.Id;
                            customerEearningAndDiscount.ModuleType = moduleType;
                            customerEearningAndDiscount.PercentageValue = item.Margin;
                            customerEearningAndDiscount.GroupIds = JsonConvert.SerializeObject(new List<int> { item.Group_Id });
                            customerEearningAndDiscount.EarningOrDiscountType = Constants.PRICING_MARGIN;
                            await customerEarningAndDiscountRepository.Add(customerEearningAndDiscount);
                        }
                    }
                }
            }
        }


        public async Task<List<CustomerPaginationModel>> ExtractDataFromXlsx(string dbName, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }
            
            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            DBRepository<Shipment> shipmentRepository = new DBRepository<Shipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerSaleType> customerSaleTypeRepository = new DBRepository<CustomerSaleType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerIndustry> customerIndustryRepository = new DBRepository<CustomerIndustry>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CurrencyList> currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<ListConfiguration> _listConfigurationRepository = new DBRepository<ListConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allCustomers = await _customerRepository.GetAll();
            var allUsers = await _usersRepository.GetAll();

            var allShipments = (await shipmentRepository.GetAll()).ToList();
            var allCustomerSaleTypes = (await customerSaleTypeRepository.GetAll()).ToList();
            var allPriorities = (await customerPriorityRepository.GetAll()).ToList();
            var allCustomerIndustries = (await customerIndustryRepository.GetAll()).ToList();
            var allCurrencies = (await currencyListRepository.GetAll()).ToList();

            List<CustomerPaginationModel> models = new List<CustomerPaginationModel>();
            FileInfo file = new FileInfo(filePath);

            var listConfigObj = await _listConfigurationRepository.GetSingle(x => x.Module == "crm_list_custom");
            if (listConfigObj == null)
            {
                listConfigObj = await _listConfigurationRepository.GetSingle(x => x.Module == "crm_list");
            }
            var listColumns = listConfigObj != null ? JsonConvert.DeserializeObject<List<string>>(listConfigObj.VisibleColumns) : null;

            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row


                while (read)
                {
                    row++;
                    string name = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        CustomerPaginationModel model = new CustomerPaginationModel();
                        int columnIndex = 0;

                        model.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Name = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.OrganizationNumber = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.Custom_Number = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Agreement_Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.Industry = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        var responsibleName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(responsibleName))
                        {
                            var responsibleObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == responsibleName);
                            model.ResponsibleId = responsibleObj?.Id ?? 0;
                        }
                        columnIndex++;

                        var secondaryResponsibleName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(secondaryResponsibleName))
                        {
                            var secondaryResponsibleObj = allUsers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == secondaryResponsibleName);
                            model.SecondaryResponsibleId = secondaryResponsibleObj?.Id ?? 0;
                        }
                        columnIndex++;

                        var priortyName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(priortyName))
                        {
                            var priorityObj = allPriorities.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == priortyName.ToLower());
                            if (priorityObj == null)
                            {
                                priorityObj = new CustomerPriority()
                                {
                                    Name = priortyName,
                                    IsActive = true,
                                };
                                priorityObj = await customerPriorityRepository.Add(priorityObj);
                                allPriorities.Add(priorityObj);
                            }
                            model.Priority = priorityObj.Id;
                        }
                        columnIndex++;

                        var phoneWithDialCode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        var phoneNumberModel = CommonHelper.SplitPhoneNumber(phoneWithDialCode);

                        if (phoneNumberModel != null)
                        {
                            model.Phone_Dialcode = phoneNumberModel.DialCode;
                            model.Phone = phoneNumberModel.PhoneNumber;

                        }
                        else
                        {
                            model.Phone = phoneWithDialCode;
                        }

                        model.Email = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.Website = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Customer
                        var companyName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                        if (!string.IsNullOrEmpty(companyName))
                        {
                            var companyObj = allCustomers.FirstOrDefault(x => x.Name == companyName);
                            model.Company_Id = companyObj != null ? companyObj.Id : 0;
                        }

                        model.Invoice_Email = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.PaymentMethod = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.PaymentTerm = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Description = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.Hours_Discount_Rate = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsSupplier = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsCustomer = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsPrivateCustomer = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Address = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.PostCode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.City = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.Country = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.CustomerClub = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsFavourite = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.IsBlacklisted = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        var currencyName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(currencyName))
                        {
                            var currencyObj = allCurrencies.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == currencyName);
                            if (currencyObj != null)
                            {
                                model.CurrencyId = currencyObj.Id;
                            }
                        }
                        columnIndex++;

                        model.Language = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        model.RentalInvoicePeriod = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        var saleTypeName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(saleTypeName))
                        {
                            var saleTypeObj = allCustomerSaleTypes.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == saleTypeName.ToLower());
                            if (saleTypeObj == null)
                            {
                                saleTypeObj = new CustomerSaleType()
                                {
                                    Name = saleTypeName,
                                    IsActive = true,
                                };
                                saleTypeObj = await customerSaleTypeRepository.Add(saleTypeObj);
                                allCustomerSaleTypes.Add(saleTypeObj);
                            } 
                            model.SaleTypeId = saleTypeObj.Id;
                        }
                        columnIndex++;

                        model.NoOfEmployees = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Location = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        var stateKey = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        var customerState = 0;
                        if (!string.IsNullOrEmpty(stateKey))
                        {
                            switch (stateKey)
                            {
                                case Constants.CUSTOMER_STATE_BUYING_CUSTOMER_TEXT_ID:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_BUYING_CUSTOMER;
                                        break;
                                    }
                                case Constants.CUSTOMER_STATE_POTENTIAL_CUSTOMER_TEXT_ID:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_POTENTIAL_CUSTOMER;
                                        break;
                                    }
                                case Constants.CUSTOMER_STATE_SUPPLIER_TEXT_ID:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_SUPPLIER;
                                        break;
                                    }
                            }
                        }
                        model.State = customerState;
                        columnIndex++;

                        var customerIndustryName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(customerIndustryName))
                        {
                            var customerIndustryObj = allCustomerIndustries.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == customerIndustryName);
                            if (customerIndustryObj == null)
                            {
                                customerIndustryObj = new CustomerIndustry()
                                {
                                    Name = saleTypeName,
                                    IsActive = true,
                                };
                                customerIndustryObj = await customerIndustryRepository.Add(customerIndustryObj);
                                allCustomerIndustries.Add(customerIndustryObj);
                            }
                            model.Customer_Industry = customerIndustryObj.Id;
                        }
                        columnIndex++;

                        var shipmentName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(shipmentName))
                        {
                            var shipmentObj = allShipments.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == shipmentName);
                            if (shipmentObj == null)
                            {
                                shipmentObj = new Shipment()
                                {
                                    Name = saleTypeName,
                                    IsActive = true,
                                };
                                shipmentObj = await shipmentRepository.Add(shipmentObj);
                                allShipments.Add(shipmentObj);
                            }
                            model.ShipmentId = shipmentObj.Id;
                        }
                        columnIndex++;

                        model.PaymentMethod1 = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        model.Leadtime = CommonHelper.ParseStringToLong(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        if (listColumns != null && listColumns.Contains("lastinvoicedate")) columnIndex++; // Last Invoice Date

                        if (listColumns != null && listColumns.Contains("lastservicedate"))
                        {
                            model.LastServiceDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            columnIndex++;
                        }

                        if (listColumns != null && listColumns.Contains("nextservicedate"))
                        {
                            model.NextServiceDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                            columnIndex++;
                        }

                        if (listColumns != null && listColumns.Contains("latestbookingstatus")) columnIndex++; // Booking Status

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }


        private async Task<IEnumerable<CustomerPaginationModel>> getCustomersForExport(Tenant tenant, CustomerPaginationRequest paginationRequest, int userId)
        {
            IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            // to get all the records
            paginationRequest.rowsPerPage = 0;
            paginationRequest.page = 1;
            //
            var parameters = ConstructPaginationParams(paginationRequest, userId);
            var list = await _dBProcedureRepository.PaginateCustomers(parameters);

            return list;
        }

        public async Task<ProductExportResultModel> ExportCustomersAsXlsx(string dbName, int userId, CustomerPaginationRequest paginationRequest, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            ProductExportResultModel resultModel = new ProductExportResultModel();

            var customers = await getCustomersForExport(tenant, paginationRequest, userId);

            if (paginationRequest != null && paginationRequest.Ids != null && paginationRequest.Ids.Any())
            {
                customers = customers.Where(x => paginationRequest.Ids.Contains(x.Id));
            }

            if (customers.Count() > 1000)
            {
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => ConstructExportFileAndSendInMail(tenant, paginationRequest, userObj.Email, userId, lang)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                string filePath = await ConstructXlsx(customers, lang, tenant);
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        public async Task ConstructExportFileAndSendInMail(Tenant tenant, CustomerPaginationRequest paginationRequest, string userEmailAddress, int userId, string lang)
        {
            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            try
            {
                //add notification
                await notificationSaverServices.AddNotification("Customer export request is initiated!", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                var customers = await getCustomersForExport(tenant, paginationRequest, userId);

                if (paginationRequest != null && paginationRequest.Ids != null && paginationRequest.Ids.Any())
                {
                    customers = customers.Where(x => paginationRequest.Ids.Contains(x.Id));
                }

                var filePath = await ConstructXlsx(customers, lang, tenant);
                string domain = tenant.Domain;
                //copy the file into temp storage
                string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                if (!Directory.Exists(tempFolderPath))
                {
                    Directory.CreateDirectory(tempFolderPath);
                }

                string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                //copy the file to temppath
                File.Copy(filePath, tempFilePath, true);

                string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + Path.GetFileName(filePath);
                string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";


                string body = constructMailBodyForFileShare(downloadUrl);
                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userEmailAddress }, null, null, "Generert vareliste", body, null);

                //add notification
                await notificationSaverServices.AddNotification("Customer export is ready for download", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
            }
            catch (Exception ex)
            {
                //add notification
                await notificationSaverServices.AddNotification("Customer export failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
        }

        private string constructMailBodyForFileShare(string downloadUrl)
        {


            string content = @"<!DOCTYPE html>
                                <html>
                                <head>
                                    <meta charset='UTF-8'>
                                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                                    <title>Download Your File</title>
                                    <style>
                                        body {
                                            font-family: Arial, sans-serif;
                                            margin: 0;
                                            padding: 0;
                                            background-color: #f4f4f4;
                                        }
                                        .email-container {
                                            max-width: 600px;
                                            margin: 20px auto;
                                            background-color: #ffffff;
                                            border-radius: 8px;
                                            overflow: hidden;
                                            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
                                        }
                                        .content {
                                            padding: 20px;
                                            line-height: 1.6;
                                        }
                                        .button {
                                            display: inline-block;
                                            background-color: #007bff;
                                            color: #ffffff;
                                            text-decoration: none;
                                            padding: 10px 20px;
                                            border-radius: 4px;
                                            margin-top: 20px;
                                        }
                                    </style>
                                </head>
                                <body>
                                    <div class='email-container'>
                                        <div class='content'>
                                            <p>Hi,</p>
                                            <p>Click the button below to download your file.</p>
                                            <a href='{download_link}' class='button'>Download File</a>
                                        </div>
                                    </div>
                                </body>
                                </html>";

            content = content.Replace("{download_link}", downloadUrl);

            return content;
        }


        public async Task<string> ConstructXlsx(IEnumerable<CustomerPaginationModel> customers, string lang, Tenant tenant)
        {
            string tempDir = CommonHelper.GetTempFolderPath(tenant.Domain);

            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CurrencyList> _currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ListConfiguration> _listConfigurationRepository = new DBRepository<ListConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Shipment> shipmentRepository = new DBRepository<Shipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerPriority> customerPriorityRepository = new DBRepository<CustomerPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerSaleType> customerSaleTypeRepository = new DBRepository<CustomerSaleType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerIndustry> customerIndustryRepository = new DBRepository<CustomerIndustry>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<DAL.Models.Translation> _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allCompanies = await _customerRepository.GetAll();
            var translations = await _translationRepository.GetAll();
            var allCurrencies = await _currencyListRepository.GetAll();

            var allCustomerIndutries = await customerIndustryRepository.GetAll();
            var allShipments = await shipmentRepository.GetAll();
            var allCustomerSaleTypes = await customerSaleTypeRepository.GetAll();

            var listConfigObj = await _listConfigurationRepository.GetSingle(x => x.Module == "crm_list_custom");
            if (listConfigObj == null)
            {
                listConfigObj = await _listConfigurationRepository.GetSingle(x => x.Module == "crm_list");
            }
            var listColumns = listConfigObj != null ? JsonConvert.DeserializeObject<List<string>>(listConfigObj.VisibleColumns) : null;

            string filePath = tempDir + "Kunder_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                int columnIndex = 0;
                //headers
                row++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.name", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.organizationNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.unimicro.customerNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.agreementNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.category", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.primaryResponsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.secondaryResponsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.website", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.invoiceTo", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoiceEmail", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.paymentMethod", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.paymentTerm", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.description", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Rabatt timer";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.isSupplier", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Er kunde";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Er Privatkunde";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.isActive", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.employee.address", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.zip", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.city", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.country", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerClub", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.isFavourite", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.blacklisted", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.currency", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.login.language", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.rentalInvoicePeriod", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.defaultSaleType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.lead.noOfEmp", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.deviations.location", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.state", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.industry", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.shipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.paymentmethod1", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.leadTime", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (listColumns != null && listColumns.Contains("lastinvoicedate"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.lastinvoicedate", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (listColumns != null && listColumns.Contains("lastservicedate"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.lastservicedate", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (listColumns != null && listColumns.Contains("nextservicedate"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.nextservicedate", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (listColumns != null && listColumns.Contains("latestbookingstatus"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.bookingstatus", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                foreach (var item in customers)
                {
                    var customerObj = allCompanies.FirstOrDefault(x => x.Id == item.Id);
                    if (customerObj == null) customerObj = new Customer();

                    row++;
                    columnIndex = 0;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Id;
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Name;
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.OrganizationNumber ?? string.Empty;
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Custom_Number;
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Agreement_Number ?? string.Empty;
                    columnIndex++;


                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Industry ?? string.Empty;
                    columnIndex++;


                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ResponsibleName ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SecondaryResponsibleName ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.PriorityName ?? string.Empty;
                    columnIndex++;


                    var phoneDialCode = !string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? customerObj.Phone_Dialcode : Constants.DEFAULT_PHONE_DIAL_CODE;
                    var phoneWithDialCode = string.Empty;
                    if (!string.IsNullOrEmpty(customerObj.Phone))
                    {
                        phoneWithDialCode = phoneDialCode + " " + customerObj.Phone;
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = phoneWithDialCode; // item.Phone;
                    columnIndex++;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Email ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Website ?? string.Empty;
                    columnIndex++;
                    
                    var companyObj = allCompanies.FirstOrDefault(x => x.Id == customerObj.Company_Id);
                    string companyName = string.Empty;
                    if (companyObj != null)
                    {
                        companyName = companyObj.Name;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = companyName; // need to set the invoice to
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Invoice_Email ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.PaymentMethod;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.PaymentTerm;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Description ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Hours_Discount_Rate;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsSupplier ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsCustomer ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsPrivateCustomer ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsActive ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Address ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.PostCode ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.City ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Country ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.CustomerClub ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsFavourite ?? false;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.IsBlacklisted ?? false;
                    columnIndex++;

                    

                    {
                        var currencyName = string.Empty;
                        if (customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                        {
                            var currencyObj = allCurrencies.FirstOrDefault(x => x.Id == customerObj.CurrencyId);
                            if (currencyObj != null)
                            {
                                currencyName = currencyObj.Name;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currencyName;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Language;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.RentalInvoicePeriod;
                        columnIndex++;
                    }

                    {
                        var saleTypeName = string.Empty;
                        if (customerObj.SaleTypeId != null && customerObj.SaleTypeId> 0)
                        {
                            var saleTypeObj = allCustomerSaleTypes.FirstOrDefault(x => x.Id == customerObj.SaleTypeId);
                            if (saleTypeObj != null)
                            {
                                saleTypeName = saleTypeObj.Name;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = saleTypeName;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.NoOfEmployees;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Location ?? string.Empty;
                        columnIndex++;
                    }

                    {
                        var customerState = string.Empty;
                        if (customerObj.State != null && customerObj.State > 0)
                        {
                            switch (customerObj.State)
                            {
                                case Constants.CUSTOMER_STATE_BUYING_CUSTOMER:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_BUYING_CUSTOMER_TEXT_ID;
                                        break;
                                    }
                                case Constants.CUSTOMER_STATE_POTENTIAL_CUSTOMER:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_POTENTIAL_CUSTOMER_TEXT_ID;
                                        break;
                                    }
                                case Constants.CUSTOMER_STATE_SUPPLIER:
                                    {
                                        customerState = Constants.CUSTOMER_STATE_SUPPLIER_TEXT_ID;
                                        break;
                                    }
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerState;
                        columnIndex++;
                    }

                    {
                        var customerIndustryName = string.Empty;
                        if (customerObj.Customer_Industry != null && customerObj.Customer_Industry > 0)
                        {
                            var customerIndustryObj = allCustomerIndutries.FirstOrDefault(x => x.Id == customerObj.Customer_Industry);
                            if (customerIndustryObj != null)
                            {
                                customerIndustryName = customerIndustryObj.Name;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerIndustryName;
                        columnIndex++;
                    }

                    {
                        var shipmentName = string.Empty;
                        if (customerObj.ShipmentId != null && customerObj.ShipmentId > 0)
                        {
                            var shipmentObj = allShipments.FirstOrDefault(x => x.Id == customerObj.ShipmentId);
                            if (shipmentObj != null)
                            {
                                shipmentName = shipmentObj.Name;
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = shipmentName;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.PaymentMethod1;
                        columnIndex++;
                    }

                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerObj.Leadtime;
                        columnIndex++;
                    }


                    if (listColumns.Contains("lastinvoicedate"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.LastInvoiceDate != null ? item.LastInvoiceDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                        columnIndex++;
                    }

                    if (listColumns.Contains("lastservicedate"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.LastServiceDate != null ? item.LastServiceDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                        columnIndex++;
                    }

                    if (listColumns.Contains("nextservicedate"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.NextServiceDate != null ? item.NextServiceDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                        columnIndex++;
                    }

                    if (listColumns.Contains("latestbookingstatus"))
                    {
                        string bookingStatus = string.Empty;
                        if (item.LatestBookingStatus == 0) bookingStatus = TranslationHelper.GetTextByTranslationKey("message.booking.moduleStatusEmpty", lang, translations);
                        if (item.LatestBookingStatus == 1) bookingStatus = TranslationHelper.GetTextByTranslationKey("message.booking.moduleStatusOpen", lang, translations);
                        if (item.LatestBookingStatus == 2) bookingStatus = TranslationHelper.GetTextByTranslationKey("message.booking.moduleStatusBooked", lang, translations);
                        if (item.LatestBookingStatus == 3) bookingStatus = TranslationHelper.GetTextByTranslationKey("message.booking.moduleStatusDeclined", lang, translations);
                        if (item.LatestBookingStatus == 4) bookingStatus = TranslationHelper.GetTextByTranslationKey("message.booking.moduleStatusCancelled", lang, translations);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = bookingStatus;
                        columnIndex++;
                    }
                        
                }

                for (int i = 1; i <= columnIndex; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
