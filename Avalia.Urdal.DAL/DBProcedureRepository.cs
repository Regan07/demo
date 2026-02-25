using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.DashbaordCalender;
using Avalia.Urdal.DTO.Production;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL
{
    public class DBProcedureRepository : IDBProcedureRepository
    {
        private readonly string _connString;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        private readonly IConnectionStringProvider _connectionStringProvider;

        public DBProcedureRepository(IConfiguration configuration,
            ITenantProvider tenantProvider,
            IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            _connectionStringProvider = connectionStringProvider;

            string connectionStringId = _tenantProvider.GetConnectionStringId();

            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            string dbName = _tenantProvider.GetDBName();
            _connString = string.Format(connString, dbName);
        }

        public DBProcedureRepository(
           IConfiguration configuration,
           IConnectionStringProvider connectionStringProvider,
           Tenant tenant)
        {
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;
            string connString = _connectionStringProvider.GetConnectionString(tenant.ConnectionString);
            string dbName = tenant.DBName;
            _connString = string.Format(connString, dbName);
        }

        public async Task<IEnumerable<HourDetailModel>> GetHoursWithFilters(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<HourDetailModel>($"P_GetHoursWithFiltersInDetails", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ReportResultOffer>> GetOffersWithFilters(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ReportResultOffer>($"P_GetOffersWithFiltersForReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OfferPerProduct>> GetOfferReportPerProduct(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<OfferPerProduct>($"P_GetOfferReportPerProduct", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<IEnumerable<HourDetailModel>> GetHoursReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<HourDetailModel>($"P_GetHoursWithFiltersInDetails_Report", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderPaginationModel>> PaginateOrders(DynamicParameters parameters, bool forPWa = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string procedure = forPWa ? "P_PaginateOrdersForPWA" : "P_PaginateOrders";
                return await _con.QueryAsync<OrderPaginationModel>(procedure, parameters, commandType: CommandType.StoredProcedure);
            }
        }


        public async Task<int> GetPaginateOrdersCount(DynamicParameters parameters, bool forPWa = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string procedure = forPWa ? "P_GetOrderPaginationTotalCountForPWA" : "P_GetOrderPaginationTotalCount";
                var orderCountResult = await _con.QueryAsync<int>(procedure, parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }


        public async Task<IEnumerable<OrderPaginationModel>> PaginateOrdersForPWA(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderPaginationModel>("P_PaginateOrdersForPWA", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetPaginateOffersCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string procedure = "P_GetOfferPaginationTotalCount";
                var orderCountResult = await _con.QueryAsync<int>(procedure, parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }


        public async Task<IEnumerable<OfferPaginationModel>> PaginateOffers(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OfferPaginationModel>("P_PaginateOffers", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ExpensePaginationModel>> PaginateExpenses(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ExpensePaginationModel>("P_PaginateExpenses", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetProjectsPaginationCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>("P_GetProjectPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ChecklistPaginationModel>> PaginateChecklists(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ChecklistPaginationModel>("P_PaginateChecklist", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProjectPaginationModel>> PaginateProjects(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProjectPaginationModel>("P_PaginateProjects", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductPaginationModel>> PaginateProducts(DynamicParameters parameters, bool isSimplified = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                var procedureName = isSimplified ? "P_PaginateProductsSimplified" : "P_PaginateProductsWithView";
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductPaginationModel>(procedureName, parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<int> GetPaginateProductsCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetProductPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ProductPaginationModel>> PaginateProductsSimplified(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductPaginationModel>("P_PaginateProductsSimplified", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetPaginateProductsCountSimplified(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetProductPaginationTotalCountSimplified", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<HoursInDetail>> GetHoursWithFiltersInDetails(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<HoursInDetail>("P_GetHoursWithFiltersInDetails", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductUsageLocationWithNoStockResult>> GetLocationsWithNoStockForReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductUsageLocationWithNoStockResult>("P_GetLocationsWithNoStockForReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<HoursInDetail>> GetHoursWithFiltersForReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<HoursInDetail>("P_GetHoursWithFiltersForReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<decimal> GetTotalHoursBetweenDates(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<decimal>("P_GetTotalHoursBetweenDates", parameters, commandType: CommandType.StoredProcedure);
                var value = result?.FirstOrDefault();
                if (value == null)
                {
                    value = 0;
                }
                return (decimal)value;
            }
        }

        public async Task<IEnumerable<EquipmentDetailFilteredResponseModel>> GetFilteredEquipmentDetails(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentDetailFilteredResponseModel>("P_GetFilteredEquipmentDetails", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<EquipmentInspectionDetail>> GetFilteredEquipmentInspectionDetails(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentInspectionDetail>("P_GetFilteredEquipmentInspectionDetails", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<UniMicroReportViewModel>> GetExternalReportViewModels()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<UniMicroReportViewModel>("P_GetExternalReports", null, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<EventPaginationModel>> PaginateEvents(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var results = await _con.QueryAsync<EventPaginationModel>("P_PaginateEvents", parameters, commandType: CommandType.StoredProcedure);
                return results.ToList();
            }
        }

        public async Task<int> GetPaginateEventsCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetEventPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }
        public async Task<int> GetMaximumCustomerNumber()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT ISNULL(MAX(Custom_Number), 0) FROM Customer";
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<CustomerPaginationModel>> PaginateCustomers(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string procedureName = "P_PaginateCustomers";
                //if (forReports) procedureName = "P_PaginateCustomersForReport";

                var results = await _con.QueryAsync<CustomerPaginationModel>(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return results.ToList();
            }
        }

        public async Task<int> GetPaginateCustomersCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetCustomerPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<InvoicePaginationModel>> PaginateInvoices(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var results = await _con.QueryAsync<InvoicePaginationModel>("P_PaginateInvoice", parameters, commandType: CommandType.StoredProcedure);
                return results.ToList();
            }
        }

        public async Task<int> GetPaginateInvoicesCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetInvoicePaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ExpertisePaginationModel>> PaginateExpertise(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ExpertisePaginationModel>("P_PaginateExpertise", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<PagianteUserExpertiseResult>> PaginateExpertiseMatrixView(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<PagianteUserExpertiseResult>("P_PaginateExpertiseMatrixView", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<DeviationMeasurePaginationModel>> PaginateDeviationMeasure(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<DeviationMeasurePaginationModel>("P_PaginateDeviationMeasure", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ChemicalListPaginationModel>> PaginateChemicalList(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ChemicalListPaginationModel>("P_PaginateChemicalList", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ContactPaginationModel>> PaginateContacts(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ContactPaginationModel>("P_PaginateContacts", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<MailSentHistoryPaginationModel>> PaginateMailSentHistory(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<MailSentHistoryPaginationModel>("P_PaginateMailSentHistory", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<SmsSentTrackPaginationModel>> PaginateSmsSentTrack(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<SmsSentTrackPaginationModel>("P_PaginateSmsSentTrack", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<EquipmentPaginationModel>> PaginateEquipments(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentPaginationModel>("P_PaginateEquipments", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetPaginateEquipmentsCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetEquipmentPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }


        public async Task<IEnumerable<EquipmentSelectSearchResult>> SearchEquipments(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentSelectSearchResult>("P_SearchEquipments", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateEquipmentLastVisitFromInspection(int equipmentId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@EquipmentId", equipmentId);
                await _con.QueryAsync($"P_UpdateEquipmentLastVisit_FromInspection", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateEquipmentPaginationView()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateEquipmentPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateProductPaginationView()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateProductPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateOrderPaginationView()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateOrderPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateCustomerPaginationView()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                //trigger the procedure to update view table
                await _con.QueryAsync($"P_UpdateCustomerPaginationView", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task DeleteOrderFromPaginationView(int orderId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                // Delete the order from the pagination view table
                await _con.ExecuteAsync("DELETE FROM OrderPaginationView WHERE OrderId = @OrderId", new { OrderId = orderId });
            }
        }

        public async Task DeleteCustomerFromPaginationView(int customerId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                await _con.ExecuteAsync("DELETE FROM CustomerPaginationView WHERE Id = @CustomerId", new { CustomerId = customerId });
            }
        }

        public async Task DeleteProductFromPaginationView(int productId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                await _con.ExecuteAsync("DELETE FROM ProductPaginationView WHERE ProductId = @ProductId", new { ProductId = productId });
            }
        }

        public async Task DeleteEquipmentFromPaginationView(int equipmentId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                await _con.ExecuteAsync("DELETE FROM EquipmentPaginationView WHERE EquipmentId = @EquipmentId", new { EquipmentId = equipmentId });
            }
        }

        public async Task DeleteOfferFromPaginationView(int offerId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                await _con.ExecuteAsync("DELETE FROM OfferPaginationView WHERE OfferId = @OfferId", new { OfferId = offerId });
            }
        }

        public async Task<IEnumerable<InternalEquipmentViewModel>> PaginateInternalEquipments(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InternalEquipmentViewModel>("P_PaginateInternalEquipments", parameters, commandType: CommandType.StoredProcedure);
            }
        }


        public async Task<IEnumerable<EquipmentPaginationModel>> PaginateOrderEquipments(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentPaginationModel>("P_PaginateOrderEquipments", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<DrainFillReportsResult>> GetDrainFillReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<DrainFillReportsResult>("P_GetDrainFillReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<CustomerCallHistoryReportResult>> GetCallHistoryReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CustomerCallHistoryReportResult>("P_GetCallHistoryReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<EquipmentKickbackResult>> GetEquipmentKickbackReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentKickbackResult>("P_GetEquipmentKickbackReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<OrderOverviewSaleReportResult>> GetOrderOverviewSaleReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderOverviewSaleReportResult>("P_GetOrderOverviewSaleReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderRentalEquipmentReportResult>> GetOrderRentalEquipmentReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderRentalEquipmentReportResult>("P_GetOrderRentalEquipmentReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderOverviewProvisionReportResult>> GetProvisionReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderOverviewProvisionReportResult>("P_GetProvisionReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<InvoiceResultEHF> GetInvoiceEHFResult(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
               await _con.OpenAsync();
                using (var multi = await _con.QueryMultipleAsync($"P_GetInvoiceEHFResult", parameters, commandType: CommandType.StoredProcedure))
                {
                    var invoiceEHF = await multi.ReadAsync<InvoiceEHF>();
                    var invoiceItemEHF = await multi.ReadAsync<InvoiceItemEHF>();
                    var getInvoiceSumEx = await multi.ReadAsync<decimal?>();
                    var getInvoiceMVA = await multi.ReadAsync<decimal?>();
                    InvoiceResultEHF invoiceResultEHF = new InvoiceResultEHF();
                    invoiceResultEHF.InvoiceEHF = invoiceEHF.FirstOrDefault();
                    invoiceResultEHF.ListOfInvoiceItemEHF = invoiceItemEHF;
                    invoiceResultEHF.GetInvoiceSumExVat = getInvoiceSumEx.FirstOrDefault();
                    invoiceResultEHF.GetInvoiceMVA = getInvoiceMVA.FirstOrDefault();
                    return invoiceResultEHF;
                }
            }
        }

        public async Task<PcKasseDashboard> GetDashboardDataForPcKasse(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
               await _con.OpenAsync();
                using (var multi = await _con.QueryMultipleAsync($"P_GetDashboardDataForPcKasse", parameters, commandType: CommandType.StoredProcedure))
                {
                    var salesByEmployees = await multi.ReadAsync<PcKasseSalesDashboard>();
                    var salesByProducts = await multi.ReadAsync<PcKasseSalesDashboard>();
                    var salesByProductGroups = await multi.ReadAsync<PcKasseSalesDashboard>();

                    PcKasseDashboard pcKasseDashboard = new PcKasseDashboard();
                    pcKasseDashboard.SalesByEmployees = salesByEmployees;
                    pcKasseDashboard.SalesByProducts = salesByProducts;
                    pcKasseDashboard.SalesByProductGroup = salesByProductGroups;
                    return pcKasseDashboard;
                }
            }
        }

        public async Task<int> GetBuildingPaginationCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>("P_GetBuildingPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IReadOnlyList<BuildingPaginationModel>> PaginateBuildings(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
               await _con.OpenAsync();
                // Explicit buffered materialization (buffered=true by default) and timeout set; safe disposal of connection
                // Dapper buffered (default true) materialization with explicit timeout
                var rows = await _con.QueryAsync<BuildingPaginationModel>(
                    "P_PaginateBuildings",
                    parameters,
                    commandTimeout: 60,
                    commandType: CommandType.StoredProcedure);
                // rows is already a List<T> (buffered) from Dapper; returning directly avoids an extra copy
                return rows.AsList();
            }
        }

        public async Task<IEnumerable<OrderPaginationModel>> GetMyOrders(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderPaginationModel>("P_GetMyOrders", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<UserActiveOrderPaginationModel>> GetMyOrdersWithGlobalState(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<UserActiveOrderPaginationModel>("P_GetMyOrdersWithGlobalState", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderPaginationModel>> GetMyProjectsWithGlobalState(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderPaginationModel>("P_GetMyProjectsWithGlobalState", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        //public async Task<IEnumerable<OrderPaginationModel>> GetMyProjectsWithGlobalState(DynamicParameters parameters)
        //{
        //    using (var _con = new SqlConnection(_connString))
        //    {
        //       await _con.OpenAsync();
        //        return await _con.QueryAsync<OrderPaginationModel>("P_GetMyProjectsWithGlobalState", parameters, commandType: CommandType.StoredProcedure);
        //    }
        //}

        public async Task<IEnumerable<OrderPaginationModel>> GetOrders(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderPaginationModel>("P_GetOrders", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<OrderDetailViewModel> GetOrderDetailView(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<OrderDetailViewModel>("P_GetOrderDetailView", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<InspectionDetailViewModel> GetInspectionDetailView(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<InspectionDetailViewModel>("P_GetInspectionDetailView", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<EquipmentDetailViewModel>> GeEquipmentDetailView(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<EquipmentDetailViewModel>("P_GetEquipmentDetailView", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<IEnumerable<OrderOverviewViewModel>> GetOrderOverviewView(DynamicParameters parameters, bool include_package_content = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var records = await _con.QueryAsync<OrderOverviewViewModel>("P_GetOrderOverview", parameters, commandType: CommandType.StoredProcedure);

                if (!include_package_content)
                {
                    records = records.Where(x => (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0));
                }
                if (records.Any())
                {
                    foreach (var item in records)
                    {
                        if (!string.IsNullOrEmpty(item.PackingListData))
                        {
                            item.PackingListDataModel = JsonConvert.DeserializeObject<List<OrderOverviewWithPackModel>>(item.PackingListData);
                            item.TotalPackedQty = item.PackingListDataModel.Sum(x => x.PackedQty);
                        }
                    }
                }
                return records;
            }
        }

        public async Task<IEnumerable<CustomerOverviewModel>> GetCustomerOrderOverviewView(DynamicParameters parameters, bool include_package_content = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var records = await _con.QueryAsync<CustomerOverviewModel>("P_GetCustomerOrderOverview", parameters, commandType: CommandType.StoredProcedure);

                if (!include_package_content)
                {
                    records = records.Where(x => (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0));
                }
                //if (records.Any())
                //{
                //    foreach (var item in records)
                //    {
                //        if (!string.IsNullOrEmpty(item.PackingListData))
                //        {
                //            item.PackingListDataModel = JsonConvert.DeserializeObject<List<OrderOverviewWithPackModel>>(item.PackingListData);
                //            item.TotalPackedQty = item.PackingListDataModel.Sum(x => x.PackedQty);
                //        }
                //    }
                //}
                return records;
            }
        }


        public async Task<IEnumerable<OfferOrderOverviewViewModel>> GetOfferOverviewView(DynamicParameters parameters, bool include_package_content = false)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var records = await _con.QueryAsync<OfferOrderOverviewViewModel>("P_GetOfferOfferOrderOverview", parameters, commandType: CommandType.StoredProcedure);
                if (!include_package_content)
                {
                    records = records.Where(x => (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0));
                }
                return records;
            }
        }

        public async Task<IEnumerable<OrderPaginationModelWithCompleted>> GetMyOrdersIncludingCompleted(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderPaginationModelWithCompleted>("P_GetMyOrdersIncludingCompletedOrders", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<CustomerRelateBuildingModel>> GetCustomerRelateBuildings(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CustomerRelateBuildingModel>("P_GetBuildingsForCustomerRelation", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetLastEquipmentNumber()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                try
                {
                    var result = await _con.QueryAsync<int?>("P_GetLastEquipmentNumber", null, commandType: CommandType.StoredProcedure);
                    if (result != null && result.Any())
                    {
                        return (result.FirstOrDefault() ?? 0);
                    }
                    else
                    {
                        return 0;
                    }
                }
                catch (Exception)
                {
                    return 0;
                }
            }
        }

        public async Task<string> GetNextInspectionNumber(DateTime? inspectionDate = null)
        {
            using (var _con = new SqlConnection(_connString))
            {

                string currentDate = DateTime.Now.ToString("yyyyMMdd");

                if (inspectionDate != null)
                {
                    currentDate = inspectionDate.Value.ToString("yyyyMMdd");
                }

                int nextNumber = 1;
                await _con.OpenAsync();
                try
                {
                    string query = $"SELECT COALESCE(MAX(TRY_CONVERT(int, SUBSTRING(ControlNumber, CHARINDEX('-', ControlNumber) + 1, LEN(ControlNumber)))), 0) FROM Inspection WHERE ControlNumber LIKE '{currentDate}%'";

                    using (SqlCommand command = new SqlCommand(query, _con))
                    {
                        object result = await command.ExecuteScalarAsync();

                        if (result != DBNull.Value && result != null)
                        {
                            // var splitterNumber = result.ToString()
                            nextNumber = int.Parse(result.ToString()) + 1;
                        }
                    }
                    string formattedIncrement = nextNumber.ToString();
                    if (nextNumber <= 999)
                    {
                        formattedIncrement = nextNumber.ToString("D4");
                    }
                    return $"{currentDate}-{formattedIncrement}";
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        public async Task<IEnumerable<OpencartSaleOrderPaginationModel>> PaginateOpencartSalesOrder(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OpencartSaleOrderPaginationModel>("P_PaginateOpencart", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<ShopboxBasketsPaginationModel>> PaginateShopboxBaskets(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ShopboxBasketsPaginationModel>("P_PaginateShopboxBaskets", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<InvoiceItemsForERPSync>> GetInvoiceItemsForERPSync(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InvoiceItemsForERPSync>("P_GetInvoiceItemsForERPSync", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderOverviewForERPSync>> GetOrderOverviewForERPSync(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderOverviewForERPSync>("P_GetOrderOverviewForERPSync", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderOverviewSimplifiedModelForStockListPage>> GetOrderOverviewForStockListPage(List<int> productIds = null, List<int> warehouseIds = null, List<int> locationIds = null)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string warehouses = warehouseIds != null && warehouseIds.Count > 0 ? JsonConvert.SerializeObject(warehouseIds) : string.Empty;
                string locations = locationIds != null && locationIds.Count > 0 ? JsonConvert.SerializeObject(locationIds) : string.Empty;
                string products = productIds != null && productIds.Count > 0 ? JsonConvert.SerializeObject(productIds) : string.Empty;

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@productIds", products);
                parameters.Add("@warehouseIds", warehouses);
                parameters.Add("@locationIds", locations);
                return await _con.QueryAsync<OrderOverviewSimplifiedModelForStockListPage>("P_GetOrderOverviewsForStockListPage", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<InvoiceReserveModel>> GetOrderFinancialData(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InvoiceReserveModel>("P_GetOrderFinancialData", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<FGasReportModel>> GetFGasReportModel(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<FGasReportModel>("P_GetFGasReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<BookingPaginationModel>> PaginateBookings(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<BookingPaginationModel>("P_PaginateBookings", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<CertificateProductView>> GetOrderCertificateProducts(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CertificateProductView>("P_GetOrderCertificateProducts", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ServiceContractPaginationModel>> PaginateServiceContracts(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ServiceContractPaginationModel>("P_PaginateServiceContracts", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetPaginateServiceContractCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string procedure = "P_GetServiceContractPaginationTotalCount";
                var orderCountResult = await _con.QueryAsync<int>(procedure, parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        #region inspeciton
        public async Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@equipmentId", equipmentId);

            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentInspectionDetailViewModel>("P_ReadEquipmentInspectionDetails", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        //public async Task<IEnumerable<int>> FilterEquipmentInspectionDetails(DynamicParameters parameters)
        //{
        //    using (var _con = new SqlConnection(_connString))
        //    {
        //        await _con.OpenAsync();
        //        return await _con.QueryAsync<int>("P_FilterEquipmentInspectionDetails", parameters, commandType: CommandType.StoredProcedure);
        //    }
        //}

        #endregion

        #region orderimage
        public async Task<IEnumerable<OrderImageModel>> GetOrderImages(ModuleImageSearchFilter filter)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = @"select 
		                        Img.*,
		                        [User].Name 
		                    from OrderImage as Img
		                        left join [User] on [User].Id = Img.Created_By
                            Where Order_Id = @Order_Id";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@Order_Id", filter.Record_Id);

                if (!string.IsNullOrEmpty(filter.SearchText))
                {
                    _query = _query + " and Comment like '%'+@SearchText+'%'";
                    parameters.Add("@SearchText", filter.SearchText);
                }
                if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                {
                    _query = _query + " and Created_On  between @FromDate AND @ToDate ";
                    parameters.Add("@FromDate", filter.FromDate);
                    parameters.Add("@ToDate", filter.ToDate);
                }
                if (filter.Created_By > 0)
                {
                    _query = _query + " and Created_By = @Created_By ";
                    parameters.Add("@Created_By", filter.Created_By);
                }
                return await _con.QueryAsync<OrderImageModel>(_query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<IEnumerable<EquipmentImageModel>> GetEquipmentImages(ModuleImageSearchFilter filter)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = @"select 
		                        Img.*,
		                        [User].Name 
		                    from EquipmentImage as Img
		                        left join [User] on [User].Id = Img.Created_By
                            Where Equipment_Id = @Equipment_Id";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Equipment_Id", filter.Record_Id);

                if (!string.IsNullOrEmpty(filter.SearchText))
                {
                    _query = _query + " and Comment like '%'+@SearchText+'%'";
                    parameters.Add("@SearchText", filter.SearchText);
                }
                if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                {
                    _query = _query + " and Created_On  between @FromDate AND @ToDate ";
                    parameters.Add("@FromDate", filter.FromDate);
                    parameters.Add("@ToDate", filter.ToDate);
                }
                if (filter.Created_By > 0)
                {
                    _query = _query + " and Created_By=@Created_By ";
                    parameters.Add("@Created_By", filter.Created_By);
                }
                return await _con.QueryAsync<EquipmentImageModel>(_query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<IEnumerable<OfferImageModel>> GetOfferImages(ModuleImageSearchFilter filter)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = @"select 
		                        Img.*,
		                        [User].Name 
		                    from OfferImage as Img
		                        left join [User] on [User].Id = Img.Created_By
                            Where Offer_Id = @Offer_Id";


                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Offer_Id", filter.Record_Id);

                if (!string.IsNullOrEmpty(filter.SearchText))
                {
                    _query = _query + " and Comment like '%'+@SearchText+'%'";
                    parameters.Add("@SearchText", filter.SearchText);
                }
                if (!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
                {
                    _query = _query + " and Created_On between @FromDate AND @ToDate ";
                    parameters.Add("@FromDate", filter.FromDate);
                    parameters.Add("@ToDate", filter.ToDate);
                }

                if (filter.Created_By > 0)
                {
                    _query = _query + " and Created_By = @Created_By ";
                    parameters.Add("@Created_By", filter.Created_By);
                }
                return await _con.QueryAsync<OfferImageModel>(_query, parameters, commandType: CommandType.Text);
            }
        }


        #endregion

        #region UpSert


        public async Task<int> UpsertCustomerForTripletex(string tripletexId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Customer WHERE Tripletex_Id = @tripletexid) 
                                    BEGIN INSERT INTO Customer (Tripletex_Id) OUTPUT Inserted.Id VALUES (@tripletexid) END ELSE SELECT Customer.Id FROM Customer WHERE Tripletex_Id = @tripletexid END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@tripletexid", tripletexId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertOrderForShopify(long shopifyId, int orderNumber)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM [Order] WHERE ShopifyId = @shopifyId) 
                                BEGIN INSERT INTO [Order] (Number, ShopifyId, CustomerId) OUTPUT Inserted.Id VALUES (@orderNumber, @shopifyId, 0) END ELSE SELECT [Order].Id FROM [Order] WHERE ShopifyId = @shopifyId END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@shopifyId", shopifyId);
                parameters.Add("@orderNumber", orderNumber);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertCustomerForShopify(long shopifyId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Customer WHERE ShopifyId = @shopifyId) 
                                    BEGIN INSERT INTO Customer (ShopifyId) OUTPUT Inserted.Id VALUES (@shopifyId) END ELSE SELECT Customer.Id FROM Customer WHERE ShopifyId = @shopifyId END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@shopifyId", shopifyId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertProductForTripletex(string tripletexId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Product WHERE Tripletex_Id = @tripletexid) 
                                    BEGIN INSERT INTO Product (Is_Rate,Tripletex_Id,IsPackage,BatchRequired,UniMicro_Id) OUTPUT Inserted.Id 
                                        VALUES (@israte, @tripletexid, @ispackage, @batchRequired, @uniMicro_Id) END ELSE SELECT Product.Id FROM Product WHERE Tripletex_Id = @tripletexid END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@israte", false);
                parameters.Add("@tripletexid", tripletexId);
                parameters.Add("@ispackage", false);
                parameters.Add("@batchRequired", false);
                parameters.Add("@uniMicro_Id", 0);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertCustomerForUniMicro(int uniMicroId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Customer WHERE UniMicro_Id = @uniMicroId And (IsCustomer = 1 OR IsPrivateCustomer = 1)) 
                                    BEGIN INSERT INTO Customer (UniMicro_Id, CreatedAt) OUTPUT Inserted.Id VALUES (@uniMicroId, GETDATE()) END ELSE SELECT Customer.Id FROM Customer WHERE UniMicro_Id = @uniMicroId END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@uniMicroId", uniMicroId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertSupplierForUniMicro(int uniMicroId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Customer WHERE UniMicro_Id = @uniMicroId AND IsSupplier = 1) 
                                    BEGIN INSERT INTO Customer (UniMicro_Id, IsSupplier, CreatedAt) OUTPUT Inserted.Id VALUES (@uniMicroId, 1, GETDATE()) END ELSE SELECT Customer.Id FROM Customer WHERE UniMicro_Id = @uniMicroId AND IsSupplier = 1 END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@uniMicroId", uniMicroId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertProductForUniMicro(int uniMicroId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Product WHERE UniMicro_Id = @uniMicroId) 
                                    BEGIN INSERT INTO Product (Is_Rate, UniMicro_Id, IsPackage, BatchRequired, Tripletex_Id, CreatedAt) OUTPUT Inserted.Id 
                                        VALUES (@israte, @uniMicroId, @ispackage, @batchRequired, '', GETDATE()) END ELSE SELECT Product.Id FROM Product WHERE UniMicro_Id = @uniMicroId END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@israte", false);
                parameters.Add("@uniMicroId", uniMicroId);
                parameters.Add("@ispackage", false);
                parameters.Add("@batchRequired", false);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertServiceContractForUniMicro(int uniMicroId, string name)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM ServiceContract WHERE UniMicroId = @uniMicroId) 
                                    BEGIN INSERT INTO ServiceContract (UniMicroId, Name, CreatedOn) OUTPUT Inserted.Id 
                                        VALUES (@uniMicroId, @name, GETDATE()) END ELSE SELECT ServiceContract.Id FROM ServiceContract WHERE UniMicroId = @uniMicroId END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@uniMicroId", uniMicroId);
                parameters.Add("@name", name);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertProjectForUniMicro(int uniMicroId, int? number, string name)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Project WHERE UniMicro_Id = @uniMicroId) 
                                    BEGIN INSERT INTO Project (UniMicro_Id, Number, Name) OUTPUT Inserted.Id 
                                        VALUES (@uniMicroId, @number, @name) END 
                                    ELSE 
                                        BEGIN UPDATE Project SET Number = @number, Name = @name WHERE UniMicro_Id = @uniMicroId 
                                        SELECT Project.Id FROM Project WHERE UniMicro_Id = @uniMicroId END 
                                    END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@uniMicroId", uniMicroId);
                parameters.Add("@number", number);
                parameters.Add("@name", name);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertCustomerAddressForTripletex(int customerId, string tripletexId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM CustomerAddress WHERE Tripletex_Id = @tripletexid) 
                                    BEGIN INSERT INTO CustomerAddress (Tripletex_Id, Customer_Id) OUTPUT Inserted.Id VALUES (@tripletexid, @customerId) END ELSE SELECT CustomerAddress.Id FROM CustomerAddress WHERE Tripletex_Id = @tripletexid END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@tripletexid", tripletexId);
                parameters.Add("@customerId", customerId);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertOutlookEventReference(string outlookEventId, string iCalUid, int moduleId, int recordId,
                                                            string subject, string organizerEmailAddress, DateTime startDate, string startTime, string endTime)
        {
            if (!string.IsNullOrEmpty(subject))
            {
                subject = subject.Trim();
            }
            if (!string.IsNullOrEmpty(organizerEmailAddress))
            {
                organizerEmailAddress = organizerEmailAddress.Trim();
            }
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM OutlookEventReference 
                                                            WHERE (ICalUId = @iCalUid) 
                                                                    OR (OutlookEventReference.ModuleId = 19 AND OutlookEventReference.Organizer = @organizerEmailAddress
AND OutlookEventReference.RecordId = (SELECT TOP(1) Appointment.Id from Appointment WHERE LTRIM(RTRIM(Appointment.Name)) = @subject AND FORMAT(Appointment.StartDate, 'yyyy-MM-dd') = @startDate AND Appointment.StartAt = @startAt AND Appointment.EndAt = @endAt )
                                                                    )
                                                ) 
                                BEGIN 
                                    INSERT INTO OutlookEventReference (ModuleId, RecordId, OutlookEventId, ICalUId) 
                                    OUTPUT Inserted.Id VALUES (@moduleId, @recordId, @outlookEventId, @iCalUid) 
                                END ELSE 
                                    SELECT OutlookEventReference.Id FROM OutlookEventReference WHERE (ICalUId = @iCalUid) 
                                                                    OR (OutlookEventReference.ModuleId = 19 AND OutlookEventReference.Organizer = @organizerEmailAddress
AND OutlookEventReference.RecordId = (SELECT TOP(1) Appointment.Id from Appointment WHERE LTRIM(RTRIM(Appointment.Name)) = @subject AND FORMAT(Appointment.StartDate, 'yyyy-MM-dd') = @startDate AND Appointment.StartAt = @startAt AND Appointment.EndAt = @endAt )
                                                                    )
                                END";

                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@moduleId", moduleId);
                parameters.Add("@recordId", recordId);
                parameters.Add("@outlookEventId", outlookEventId);
                parameters.Add("@iCalUid", iCalUid);

                parameters.Add("@organizerEmailAddress", organizerEmailAddress);
                parameters.Add("@subject", subject);
                parameters.Add("@startDate", startDate.ToString("yyyy-MM-dd"));
                parameters.Add("@startAt", startTime);
                parameters.Add("@endAt", endTime);

                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> UpsertAppointment(string iCalUid, DateTime createdOn, int createdBy, DateTime updatedOn, int updatedBy, bool isReminderSent, bool addAsAttendee)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"BEGIN IF NOT EXISTS (SELECT * FROM Appointment WHERE ICalUId = @iCalUid) 
                                BEGIN 
                                    INSERT INTO Appointment (CreatedOn, CreatedBy, UpdatedOn, UpdatedBy, IsReminderSent, AddAsAttendee, ICalUId) 
                                    OUTPUT Inserted.Id VALUES (@createdOn, @createdBy, @updatedOn, @updatedBy, @isReminderSent, @addAsAttendee, @iCalUid) 
                                END ELSE 
                                    SELECT Appointment.Id FROM Appointment WHERE ICalUId = @iCalUid
                                END";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@createdOn", createdOn);
                parameters.Add("@createdBy", createdBy);
                parameters.Add("@updatedOn", updatedOn);
                parameters.Add("@updatedBy", updatedBy);
                parameters.Add("@isReminderSent", isReminderSent);
                parameters.Add("@addAsAttendee", addAsAttendee);
                parameters.Add("@iCalUid", iCalUid);
                var result = await _con.QueryAsync<int>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }


        #endregion

        #region Notifications
        public async Task<int> SetNotificationsInQueue()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<int>("P_SetNotificationsInQueueEmail", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }
        public async Task<IEnumerable<NotificationsQueueEmailModel>> GetNotificationsFromQueue()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string query = "select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='pending'";
                DynamicParameters parameters = new DynamicParameters();
                return await _con.QueryAsync<NotificationsQueueEmailModel>(query, parameters, commandType: CommandType.Text);
            }
        }
        #endregion
        #region Todo

        public async Task<IEnumerable<ToDoPaginationModel>> PaginateTasks(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ToDoPaginationModel>("P_PaginateTasks", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<InspectionPaginationModel>> PaginateInspections(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InspectionPaginationModel>("P_PaginateInspections", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<InspectionSimplifiedPaginationModel>> PaginateInspectionsAsSimplified(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InspectionSimplifiedPaginationModel>("P_PaginateInspectionsAsSimplified", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<OrderEquipmentRental>> PaginateOrderEquipmentRental(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<OrderEquipmentRental>("P_PaginateOrderRentalEquipment", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        #endregion
        #region Dashbaord
        public async Task<IEnumerable<ProjectResourceCalendar_dbresult>> ProjectResourceCalendarEvents(string startDate, string endDate)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                DynamicParameters parameters = new DynamicParameters();

                string query = @"DECLARE @MinYear INT;
                                SELECT @MinYear = YEAR(ISNULL(MIN(StartDate), GETDATE())) 
                                FROM [Order];

                                WITH RankedOrders AS (
                                    SELECT 
                                        ord.Id AS eventId,
                                        ord.Number,
                                        ord.Status,
                                        ord.Name,
                                        responsible.Id AS resourceId,
                                        responsible.Name AS Title,
                                        FORMAT(ord.StartDate, 'dd.MM.yyyy HH.mm.ss') AS StartDate,
                                        FORMAT(ISNULL(ord.EndDate, GETDATE()), 'dd.MM.yyyy HH.mm.ss') AS EndDate,
                                        ROW_NUMBER() OVER (PARTITION BY ord.Id, responsible.Id ORDER BY ord.StartDate) AS RowNum
                                    FROM [Order] ord
                                    INNER JOIN [User] AS responsible 
                                        ON responsible.Id = ord.Responsible_Id 
                                        AND ord.Responsible_Id <> 0 
                                        AND ord.StartDate IS NOT NULL
                                    {startDateQuery}

                                    UNION ALL

                                    SELECT 
                                        ord.Id AS eventId,
                                        ord.Number,
                                        ord.Status,
                                        ord.Name,
                                        participantUser.Id AS resourceId,
                                        participantUser.Name AS Title,
                                        FORMAT(ord.StartDate, 'dd.MM.yyyy HH.mm.ss') AS StartDate,
                                        FORMAT(ISNULL(ord.EndDate, GETDATE()), 'dd.MM.yyyy HH.mm.ss') AS EndDate,
                                        ROW_NUMBER() OVER (PARTITION BY ord.Id, participantUser.Id ORDER BY ord.StartDate) AS RowNum
                                    FROM [Order] ord
                                    INNER JOIN OrderParticipantStatus AS ordParticipant 
                                        ON ordParticipant.OrderId = ord.Id
                                    INNER JOIN [User] AS participantUser 
                                        ON participantUser.Id = ordParticipant.UserId
                                    WHERE ord.StartDate IS NOT NULL 
                                        {startDateQuery}
                                )

                                SELECT 
                                    eventId, 
                                    Number, 
                                    Status, 
                                    Name, 
                                    resourceId, 
                                    Title, 
                                    StartDate, 
                                    EndDate
                                FROM RankedOrders
                                WHERE RowNum = 1 ";
                if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                {
                    string _filter = " and (ord.StartDate >= CONVERT(DATE, @startDate, 120) and ord.StartDate <= CONVERT(DATE, @endDate, 120))  ";
                    query = query.Replace("{startDateQuery}", _filter);

                    parameters.Add("@startDate", startDate);
                    parameters.Add("@endDate", endDate);
                }
                else
                {
                    query.Replace("{startDateQuery}", " ");
                }
                query = query + " order by Name,StartDate asc";
                return await _con.QueryAsync<ProjectResourceCalendar_dbresult>(query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<IEnumerable<ProjectResourceCalendar_dbresult>> ProjectResourceCalendarEventsByUser(string startDate, string endDate, int userId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                if (userId == 0)
                {
                    return null;
                }
                DynamicParameters parameters = new DynamicParameters();

                string query = @"Declare @MinYear int
    select @MinYear=year(isnull(min(StartDate),getdate())) from [Order];
    select ord.Id as eventId,ord.Number,ord.Name, responsible.Id as resourceId,responsible.Name as Title, FORMAT(ord.StartDate,'dd.MM.yyyy HH.mm.ss') as StartDate,FORMAT(ISNULL(ord.EndDate,  getdate()),'dd.MM.yyyy HH.mm.ss') as EndDate from [Order]  ord
                        inner join
                        [User] as responsible on responsible.Id=ord.Responsible_Id  and ord.StartDate is not null  and ord.Responsible_Id=@UserId {startDateQuery} 
                            union all
                    select ord.Id as eventId,ord.Number,ord.Name, participantUser.Id as resourceId,participantUser.Name as Title,FORMAT(ord.StartDate,'dd.MM.yyyy HH.mm.ss') as StartDate,FORMAT(ISNULL(ord.EndDate,  getdate()),'dd.MM.yyyy HH.mm.ss') as EndDate from [Order]  ord
                                inner join
			                    OrderParticipantStatus as ordParticipant on ordParticipant.OrderId=ord.Id
			                    inner join
                                [User] as participantUser on participantUser.Id=ordParticipant.UserId 
			                    and  ord.StartDate is not null and ordParticipant.UserId=@UserId {startDateQuery} ";
                if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
                {
                    string _filter = " and (ord.StartDate >= CONVERT(DATE, @startDate, 120) and ord.StartDate <= CONVERT(DATE, @endDate, 120))  ";
                    query = query.Replace("{startDateQuery}", _filter);

                    parameters.Add("@startDate", startDate);
                    parameters.Add("@endDate", endDate);
                }
                else
                {
                    query.Replace("{startDateQuery}", " ");
                }
                parameters.Add("@UserId", userId);
                query = query + " order by responsible.Name,StartDate asc";
                return await _con.QueryAsync<ProjectResourceCalendar_dbresult>(query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<IEnumerable<LeaveList>> GetLeaveList()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string query = @"
                    select _hour.Id,_hour.State,isnull(_hour.Break_Hr,0.0) as Break_Hr,isnull(_hour.Amount,0.0) as Amount, _hour.Start_Date,_hour.End_Date,DATEDIFF( DAY,_hour.Start_Date, _hour.End_Date) AS total_days,responsible.Name as FullName,aType.Name as AbsenceType from [Hour] as _hour
                    inner join
                    [User] as responsible on responsible.Id=_hour.User_Id 
                    inner join
                    AbsenceType as aType on aType.Id=_hour.AbsenceType_Id
                    and AbsenceType_Id is not null and MONTH(_hour.Start_Date)=Month(getdate())
                    order by _hour.Start_Date desc";
                DynamicParameters parameters = new DynamicParameters();
                return await _con.QueryAsync<LeaveList>(query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<ProjectsBudgetDashboardOverviewModel> GetProjectsBudgetDashboardOverview(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                ProjectsBudgetDashboardOverviewModel projectsBudgetDashboardOverviewModel = new ProjectsBudgetDashboardOverviewModel();
                using (var multi = await _con.QueryMultipleAsync($"P_GetProjectsBudgetDashboardOverview", parameters, commandType: CommandType.StoredProcedure))
                {
                    var budgetResult = await multi.ReadAsync<ProjectsBudgetDashboardOverviewModel>();
                    var invoiceResult = await multi.ReadAsync<QuarterObject>();
                    var costResult = await multi.ReadAsync<QuarterObject>();
                    var hourCostResult = await multi.ReadAsync<QuarterObject>();

                    projectsBudgetDashboardOverviewModel = budgetResult.FirstOrDefault();
                    projectsBudgetDashboardOverviewModel.InvoiceResultByQuarter = new List<QuarterObject>();
                    projectsBudgetDashboardOverviewModel.CostResultByQuarter = new List<QuarterObject>();
                    projectsBudgetDashboardOverviewModel.HourCostResultByQuarter = new List<QuarterObject>();

                    projectsBudgetDashboardOverviewModel.InvoiceResultByQuarter = invoiceResult.ToList();
                    projectsBudgetDashboardOverviewModel.CostResultByQuarter = costResult.ToList();
                    projectsBudgetDashboardOverviewModel.HourCostResultByQuarter = hourCostResult.ToList();
                    return projectsBudgetDashboardOverviewModel;
                }
            }
        }

        public async Task<IEnumerable<CustomerCallHistoryReportResult>> GetLeadCallHistoryForChart(ViewTypeDatePeriodFilterModel filter)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string query = @"
                    Select CustomerCallHistory.Id
	                    ,CustomerCallHistory.UserId
                        ,CustomerCallHistory.[Date]
	                    ,CustomerCallHistory.StatusBefore
	                    ,CustomerCallHistory.StatusAfter As StatusAfterOriginal
	                    ,IIF(CustomerCallHistory.StatusAfter is not null AND CustomerCallHistory.StatusAfter != 0, CustomerCallHistory.StatusAfter, CustomerCallHistory.StatusBefore) as StatusAfter
	                    ,CustomerCallHistory.LeadId
	                    ,CustomerCallHistory.NoteId
	                    ,LeadStatus.Name as Lead_Status_After_Name
	                    ,LeadStatus.Color as Lead_Status_After_Color
                    from CustomerCallHistory 
                    Left join LeadStatus ON LeadStatus.Id = IIF(CustomerCallHistory.StatusAfter is not null AND CustomerCallHistory.StatusAfter != 0 , CustomerCallHistory.StatusAfter, CustomerCallHistory.StatusBefore)
                    LEFT JOIN [Lead] ON [Lead].Id = CustomerCallHistory.LeadId
                    Where (CustomerCallHistory.LeadId is not null AND CustomerCallHistory.LeadId != 0)
	                    AND (CAST(CustomerCallHistory.[Date] AS DATE) >= @dateFrom OR @dateFrom IS NULL)
	                    AND (CAST(CustomerCallHistory.[Date] AS DATE) <= @dateTill OR @dateTill IS NULL)
                        AND ((CustomerCallHistory.StatusBefore is not null AND CustomerCallHistory.StatusBefore != 0) OR (CustomerCallHistory.StatusAfter is not null AND CustomerCallHistory.StatusAfter != 0))
                    ";
                List<string> ResultGroupTypeList = new List<string>() { "calls_by_user", "calls_by_user_and_status" };
                if (ResultGroupTypeList.Contains(filter.ResultGroupType))
                {
                    query += "AND (@userIds = '' OR (CustomerCallHistory.UserId IN (SELECT value FROM OPENJSON(@userIds))))";
                }
                else
                {
                    query += @"
                            AND (@userIds = '' OR ([Lead].Responsible IN (SELECT value FROM OPENJSON(@userIds)) OR [Lead].SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@userIds))))
                            ";
                }
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@dateFrom", filter.StartDate);
                parameters.Add("@dateTill", filter.EndDate);
                string userIds = string.Empty;
                if (filter.UserIds != null && filter.UserIds.Count > 0)
                {
                    userIds = JsonConvert.SerializeObject(filter.UserIds);
                }
                parameters.Add("@userIds", userIds);
                return await _con.QueryAsync<CustomerCallHistoryReportResult>(query, parameters, commandType: CommandType.Text);
            }
        }

        public async Task<IEnumerable<MailHistoryByMailTemplatesReportResult>> GetMailHistoryForChart(ViewTypeDatePeriodFilterModel filter)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                string query = @"
                    Select MailSentHistory.*
	                    ,MailTemplate.Title as MailTemplateName
                    from MailSentHistory 
                    Left join MailTemplate ON MailTemplate.Id = MailSentHistory.TemplateId
                    Where (MailSentHistory.TemplateId is not null AND MailSentHistory.TemplateId != 0)
	                    AND (CAST(MailSentHistory.[SentOn] AS DATE) >= @dateFrom OR @dateFrom IS NULL)
	                    AND (CAST(MailSentHistory.[SentOn] AS DATE) <= @dateTill OR @dateTill IS NULL)
                        AND (@userIds = '' OR (MailSentHistory.SentBy IN (SELECT value FROM OPENJSON(@userIds))))";
                DynamicParameters parameters = new DynamicParameters();

                parameters.Add("@dateFrom", filter.StartDate);
                parameters.Add("@dateTill", filter.EndDate);
                string userIds = string.Empty;
                if (filter.UserIds != null && filter.UserIds.Count > 0)
                {
                    userIds = JsonConvert.SerializeObject(filter.UserIds);
                }
                parameters.Add("@userIds", userIds);
                return await _con.QueryAsync<MailHistoryByMailTemplatesReportResult>(query, parameters, commandType: CommandType.Text);
            }
        }

        #endregion


        #region WarehouseProcedures


        public async Task<IEnumerable<WarehouseOrderPaginationModel>> PaginateWarehouseOrders(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<WarehouseOrderPaginationModel>("P_PaginateWarehouseOrders", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetWarehouseOrdersPaginationCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetWarehouseOrdersPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }



        public async Task<IEnumerable<SupplierOrderModel>> GetSupplierOrderWithQty(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<SupplierOrderModel>($"P_GetSupplierOrdersWithQty", parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
        }

        public async Task<int> GetSupplierOrderCount()//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>($"P_GetSupplierOrdersWithQtyCount", null, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<int> GetTransferOrderCount()//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>($"P_GetTransferOrdersCountForPWA", null, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<AdjustmentOrderModel>> GetAdjustmentOrderForPWA(DynamicParameters parameters) //added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<AdjustmentOrderModel>($"P_GetAdjustmentOrdersForPWA", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetAdjustmentOrderCount()//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>($"P_GetAdjustmentOrdersCountForPWA", null, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<TransferOrderModel>> GetTransferOrderForPWA(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<TransferOrderModel>($"P_GetTransferOrdersForPWA", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductByOrder>> GetProductByOrderWithQty(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductByOrder>($"P_GetProductByOrdersWithQty", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<StockPaginationResult>> GetStocksPagination(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<StockPaginationResult>("P_GetStocksPagination", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetPaginateStocksCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetStocksPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ProductSearchModel>> SearchForProduct(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductSearchModel>("P_SearchForProduct", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductSearchModel>> SearchForProductSimplified(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductSearchModel>("P_SearchForProductSimplified", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductWithSupplierModel>> SearchProductWithSupplier(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductWithSupplierModel>("P_SearchProductWithSupplier", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<ProductSearchModel>> SearchForProductBySupplier(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductSearchModel>("P_SearchForProductBySupplier", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<ProductWrapper> GetProductInformation(DynamicParameters parameters)//added
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                using (var multi = await _con.QueryMultipleAsync($"P_GetProductStockRecords", parameters, commandType: CommandType.StoredProcedure))
                {
                    var productInfo = await multi.ReadAsync<ProductStockInfo>();
                    var customerOrders = await multi.ReadAsync<ProductCustomerOrder>();
                    var supplierOrders = await multi.ReadAsync<ProductSupplierOrder>();
                    ProductWrapper productWrapper = new ProductWrapper();
                    productWrapper.ProuductInfo = productInfo;
                    productWrapper.CustomerOrders = customerOrders;
                    productWrapper.SupplierOrders = supplierOrders;
                    return productWrapper;
                }
            }
        }

        public async Task<IEnumerable<CCSheetItemPaginationModel>> PaginateCCSheetItem(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CCSheetItemPaginationModel>("P_PaginateCCSheetItems", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<CCSheetPaginationModel>> PaginateCCSheetList(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CCSheetPaginationModel>("P_PaginateCCSheetList", parameters, commandType: CommandType.StoredProcedure);
            }
        }


        public async Task<IEnumerable<CCSheetAddNewSearchResult>> GetCCSheetAddNewSearchResult(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CCSheetAddNewSearchResult>($"P_SearchNewCCSheetProduct", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<int> GetProductBatchHistoryPaginationCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<int>("P_GetBatchHistoryPaginationCount", parameters, commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<ProductBatchHistoryPaginationModel>> PaginateProductBatchHistory(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductBatchHistoryPaginationModel>("P_PaginateProductBatchHistories", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<SupplierProductPackage>> GetSupplierProductpakage(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<SupplierProductPackage>("P_GetSupplierProductAndPackages", parameters, commandType: CommandType.StoredProcedure);
            }
        }



        public async Task<IEnumerable<string>> ReadCitiesFromAllLeads()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT 
                              [City]
	                        FROM [Lead]
	                        Where City is not null and City != '' 
                            Group by City";
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<string>(_query, parameters, commandType: CommandType.Text);
                return result;
            }
        }

        public async Task<IEnumerable<LeadIndustryCodesListModel>> ReadIndustryCodeFromAllLeads()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT 
                            [IndustryCode],
	                        IndustryText,
	                        CONCAT_WS(' - ', NULLIF([IndustryCode], ''), NULLIF(IndustryText, '')) AS IndustryCodeWithText
		                        FROM [Lead]
		                        Where (IndustryCode is not null and IndustryCode != '' ) OR (IndustryText is not null and IndustryText != '')
		                        Group by IndustryCode, IndustryText";
                DynamicParameters parameters = new DynamicParameters();
                var result = await _con.QueryAsync<LeadIndustryCodesListModel>(_query, parameters, commandType: CommandType.Text);
                return result;
            }
        }

        public async Task<IEnumerable<CustomerOpenOrderViewModel>> GetOpenOrdersForSpecificCustomer(int customerId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"Select 
					[Order].Id, 
					[Order].Number, 
					[Order].[Name], 
					[Order].CustomerId,
					[Order].Status
					from [Order]
						left join OrderStatusList ON [Order].Status = OrderStatusList.Status
					Where 
						(OrderStatusList.IsClosed is null or OrderStatusList.IsClosed = 0)
						AND [Order].CustomerId = @customerId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@customerId", customerId);
                var result = await _con.QueryAsync<CustomerOpenOrderViewModel>(_query, parameters, commandType: CommandType.Text);
                return result;
            }
        }


        public async Task<int> GetPaginateLeadsCount(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var orderCountResult = await _con.QueryAsync<int>("P_GetLeadPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure);
                return orderCountResult.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<LeadPaginationModel>> PaginateLeads(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<LeadPaginationModel>("P_PaginateLeads", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<LeadNotePaginationModel>> PaginateNotes(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<LeadNotePaginationModel>("P_PaginateNotes", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        #endregion WarehouseProcedures

        #region Production
        public async Task<IEnumerable<ProductStockModel>> GetProductStockModels()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<ProductStockModel>("P_GetRawMaterialStocksWithWarehouseAndLocation", null, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<List<string>> SearchForWINNumber(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var list = await _con.QueryAsync<string>("P_SearchForWINNumbers", parameters, commandType: CommandType.StoredProcedure);
                return list.ToList();
            }
        }
        public async Task<List<PackageProductWinNumberModel>> GetPackageProductWinNumbers(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<PackageProductWinNumberModel>("P_GetPackageWinNumbersFromProduct", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<ProductionWorkList>> P_PaginateProductionWorkList(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<ProductionWorkList>("P_PaginateProductionWorkList", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<BackgroundJobPaginationModel>> P_PaginateBackgroundJobs(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<BackgroundJobPaginationModel>("P_PaginateBackgroundJobs", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<List<AppointmentPaginationModel>> P_PaginateAppointments(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<AppointmentPaginationModel>("P_PaginateAppointments", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        public async Task<IEnumerable<AllModuleChecklistPagiantionModel>> PaginateModuleChecklists(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var result = await _con.QueryAsync<AllModuleChecklistPagiantionModel>("P_PaginateModuleChecklists", parameters, commandType: CommandType.StoredProcedure);
                return result.ToList();
            }
        }

        #endregion

        #region LowStockProposal
        public async Task<List<DTO_WarehouseOrderItemSimplifiedModel>> GetWarehouseOrderItems()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                DynamicParameters parameters = new DynamicParameters();
                string query = @"SELECT [WarehouseOrderItem].[Id]
                                  ,[OrderId]
                                  ,[ProductId]
                                  ,[ReceivedQty]
                                  ,[UnitQty]
                                  ,[Qty]
                              FROM [WarehouseOrderItem]
                              LEFT JOIN WarehouseOrder WO ON WO.Id = [WarehouseOrderItem].OrderId
                              WHERE WO.Type = 'supplier' AND (WO.Status = 'ordered' OR WO.Status = 'ready' OR WO.Status = 'inprogress' OR WO.Status = 'partiallyreceived')";

                var result = await _con.QueryAsync<DTO_WarehouseOrderItemSimplifiedModel>(query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }

        public async Task<List<DTO_ProductSupplierSimplifiedModelForLowStock>> GetAllMainProductSuppliers(int warehouseId = 0)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                DynamicParameters parameters = new DynamicParameters();
                string query = @"SELECT [ProductSupplier].[Id]
                                  ,ProductSupplier.[ProductId]
                                  ,[SupplierId]
                                  ,[ArticleNumber]
								  ,CST.Name as SupplierName
                                  ,CST.Custom_Number as SupplierNumber
                                  ,WL.Name as DefaultLocation
                                  ,[IsMain]
                                  ,ProductSupplier.[Discounted]
                                  ,ProductSupplier.[CurrencyId]
                                  ,ProductSupplier.RealCostNOK
								  ,CUR.Name as CurrencyName
                              FROM [ProductSupplier]
							  LEFT JOIN Customer CST ON CST.Id = [SupplierId]
                              LEFT JOIN [ProductWarehouseLocation] PWL ON PWL.[ProductId] = ProductSupplier.[ProductId] AND PWL.WarehouseId = @warehouseId
							  LEFT JOIN WarehouseLocation WL ON WL.Id = PWL.LocationId
							  LEFT JOIN CurrencyList CUR ON CUR.Id = ProductSupplier.[CurrencyId]
                              WHERE IsMain = 1";

                parameters.Add("@warehouseId", warehouseId);
                var result = await _con.QueryAsync<DTO_ProductSupplierSimplifiedModelForLowStock>(query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }

        public async Task<List<DTO_OrderOverviewSimplifiedModelForLowStock>> GetMaterialsForLowStockProposal()
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                DynamicParameters parameters = new DynamicParameters();
                string query = @"SELECT oo.[Id]
                                  ,oo.[Order_Id]
                                  ,oo.[Product_Id]
                                  ,oo.[Invoice_Id]
                                  ,oo.[IsPackedAndStockAdjusted]
                                  ,oo.[Qty]
                              FROM [OrderOverview] oo
                              INNER JOIN [Order] o ON oo.[Order_Id] = o.[Id]
                              WHERE oo.Product_Id IS NOT NULL
                                AND oo.Product_Id != 0
                                AND oo.Invoice_Id IS NULL
                                AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted != 1)
                                AND NOT EXISTS (
                                    SELECT 1 FROM [OrderStatusList] osl
                                    WHERE osl.[Status] = o.[Status]
                                    AND (osl.[IsClosed] = 1 OR osl.[Release_Reserved_Stock] = 1)
                                )";

                var list = await _con.QueryAsync<DTO_OrderOverviewSimplifiedModelForLowStock>(query, parameters, commandType: CommandType.Text);
                return list.ToList();
            }
        }
        #endregion

        public async Task<IEnumerable<T>> ExecuteCustomScript<T>(string _query, DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                var result = await _con.QueryAsync<T>(_query, parameters, commandType: CommandType.Text);
                return result;
            }
        }

        public async Task<int> ExecuteCustomNonQuery(string _query, DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                var affectedRows = await _con.ExecuteAsync(_query, parameters, commandType: CommandType.Text);
                return affectedRows;
            }
        }

        public async Task<IEnumerable<CCSheetCountHistoryModel>> GetCCSheetCountHistory(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<CCSheetCountHistoryModel>("P_GetCCSheetCountHistories", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<WarehouseTransactionResponse>> GetWarehouseTransactionReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<WarehouseTransactionResponse>("P_GetWarehouseTransactionRecords", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<EquipmentWithLastInspectionReportResult>> GetEquipmentWithLastInspectionReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<EquipmentWithLastInspectionReportResult>("P_GetEquipmentWithLastInspectionReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<InspectionReportResult>> GetInspectionReport(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<InspectionReportResult>("P_GetInspectionReport", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        #region TabsCount
        public async Task<OrderTabsCountModel> GetOrderTabsCount(int orderId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT
                (SELECT COUNT(*) FROM Invoice WHERE Order_Id = @orderId) AS InvoicesCount,
				(SELECT COUNT(*) from (select DISTINCT Order_Id, Equipment_Id FROM OrderEquipment WHERE Order_Id = @orderId) as DT) AS EquipmentsCount,
				(SELECT COUNT(*) from (select DISTINCT Order_Id, Building_Id FROM OrderBuilding WHERE Order_Id = @orderId) as OB) AS BuildingsCount,
				(SELECT COUNT(*) FROM OrderImage WHERE Order_Id = @orderId) AS OrderImagesCount,
				(Select COUNT(*) from OrderRentalEquipment WHERE OrderId = @orderId) AS RentalCount,
				(Select COUNT(*) from Todo WHERE Todo.ProjectId = @orderId) AS TasksCount;";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@orderId", orderId);
                var result = await _con.QueryAsync<OrderTabsCountModel>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        #endregion

        #region PlaceHolder

        public async Task<Dictionary<string, string>> GetPlaceHolders(IEnumerable<Placeholder> placeholders, string paramName, int paramIdValue)
        {
            var values = new Dictionary<string, string>();
            using (var connection = new SqlConnection(_connString))
            {
                await connection.OpenAsync();
                foreach (var placeholder in placeholders)
                {
                    var command = new SqlCommand(placeholder.DataSource, connection);
                    if (!string.IsNullOrEmpty(paramName))
                    {
                        command.Parameters.AddWithValue(paramName, paramIdValue);
                    }

                    var value = (await command.ExecuteScalarAsync())?.ToString();
                    values.Add(placeholder.PlaceholderName, value);
                }
            }
            return values;
        }

        #endregion

        #region ShopifyVariants
        public async Task<List<ShopifyVariantModelWithSourceData>> GetShopifyVariantsForProduct(int productId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT [ShopifyProductVariant].[Id]
                              ,[SourceProductId]
	                          ,SourceProduct.ShopifyId as SourceProductShopifyId
                              ,[VariantLabel]
                              ,[ProductId]
	                          ,VariantProduct.SalesPrice as VariantSalesPrice
                              ,VariantProduct.ShopifyId as VariantProductShopifyId
                              ,[VariantId]
                              ,[ShopifyProductVariant].[CreatedOn]
                              ,[ShopifyProductVariant].[CreatedBy]
                              ,[ShopifyProductVariant].[UpdatedOn]
                              ,[ShopifyProductVariant].[UpdatedBy]
                          FROM [ShopifyProductVariant]
                          LEFT JOIN [Product] SourceProduct ON SourceProduct.Id = [ShopifyProductVariant].[SourceProductId]
                          LEFT JOIN [Product] VariantProduct ON VariantProduct.Id = [ShopifyProductVariant].[ProductId]
                          WHERE [ShopifyProductVariant].ProductId = @productId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@productId", productId);
                var result = await _con.QueryAsync<ShopifyVariantModelWithSourceData>(_query, parameters, commandType: CommandType.Text);
                return result.ToList();
            }
        }

        public async Task<ShopifyVariantModelWithSourceData> GetProductForVariant(long variantId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string _query = string.Empty;
                _query = @"SELECT TOP(1) [ShopifyProductVariant].[Id]
                              ,[SourceProductId]
	                          ,SourceProduct.ShopifyId as SourceProductShopifyId
                              ,[VariantLabel]
                              ,[ProductId]
	                          ,VariantProduct.SalesPrice as VariantSalesPrice
                              ,VariantProduct.ShopifyId as VariantProductShopifyId
                              ,[VariantId]
                              ,[ShopifyProductVariant].[CreatedOn]
                              ,[ShopifyProductVariant].[CreatedBy]
                              ,[ShopifyProductVariant].[UpdatedOn]
                              ,[ShopifyProductVariant].[UpdatedBy]
                          FROM [ShopifyProductVariant]
                          LEFT JOIN [Product] SourceProduct ON SourceProduct.Id = [ShopifyProductVariant].[SourceProductId]
                          LEFT JOIN [Product] VariantProduct ON VariantProduct.Id = [ShopifyProductVariant].[ProductId]
                          WHERE [ShopifyProductVariant].VariantId = @variantId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@variantId", variantId);
                var result = await _con.QueryAsync<ShopifyVariantModelWithSourceData>(_query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }

        public async Task<List<ProductStockSummary>> GetTotalStockByProduct(List<int> productIds)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string query = @"
                SELECT ProductId, SUM(OnStock) AS TotalStock
                FROM [Stock]
                WHERE ProductId IN @productIds
                GROUP BY ProductId";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@productIds", productIds); // productIds is List<int>

                var result = await _con.QueryAsync<ProductStockSummary>(query, parameters);
                return result.ToList();
            }
        }
        #endregion

        #region Sharepoint/Azure_Document_Name
        public async Task<string> GetFolderNameForDMSByModule(int moduleId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                const string query = @"SELECT [FolderName] FROM [ModuleFoldersForDMS] WHERE Module_Id = @moduleId";

                var parameters = new DynamicParameters();
                parameters.Add("@moduleId", moduleId);

                var result = await _con.QueryAsync<string>(query, parameters, commandType: CommandType.Text);
                return result.FirstOrDefault();
            }
        }
        #endregion

        #region Ticketing
        public async Task<IEnumerable<TicketModelForPagination>> PaginateTickets(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<TicketModelForPagination>("P_PaginateTickets", parameters, commandType: CommandType.StoredProcedure);
            }
        }
        #endregion Ticketing
        public async Task<List<RestOrderModel>> GetRestOrderDetails(int orderId)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();

                string query = @"
                    SELECT
                        RestOrder.Id,
                        RestOrder.Number,
                        RestOrder.Created_On,
                        RestOrder.Created_By,
                        CreatedByUser.Name as Created_By_Name
                    FROM [Order] OriginalOrder
                    LEFT JOIN [Order] RestOrder ON RestOrder.RestCreatedFrom = OriginalOrder.Id
                    LEFT JOIN [User] CreatedByUser ON CreatedByUser.Id = RestOrder.Created_By
                    WHERE OriginalOrder.Id = @orderId AND RestOrder.Id IS NOT NULL";

                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@orderId", orderId);

                var results = await _con.QueryAsync<RestOrderModel>(query, parameters, commandType: CommandType.Text);
                return results.ToList();
            }
        }

        public async Task<IEnumerable<SupplierInvoicePaginationModel>> PaginateSupplierInvoice(DynamicParameters parameters)
        {
            using (var _con = new SqlConnection(_connString))
            {
                await _con.OpenAsync();
                return await _con.QueryAsync<SupplierInvoicePaginationModel>("P_PaginateSupplierInvoice", parameters, commandType: CommandType.StoredProcedure);
            }
        }
    }
}
