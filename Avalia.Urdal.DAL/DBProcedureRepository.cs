using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.DashbaordCalender;
using Avalia.Urdal.DTO.Project;
using Avalia.Urdal.DTO.ToDo;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Avalia.Urdal.DAL
{
    public class DBProcedureRepository : IDBProcedureRepository
    {
        private readonly IDbConnection _con;
        private readonly IConfiguration _configuration;
        private readonly ITenantProvider _tenantProvider;
        public DBProcedureRepository(IConfiguration configuration,
            ITenantProvider tenantProvider)
        {
            _configuration = configuration;
            _tenantProvider = tenantProvider;
            string connString = _configuration.GetConnectionString("DatabaseConnString");
            string dbName = _tenantProvider.GetDBName();
            connString = string.Format(connString, dbName);
            _con = new SqlConnection(connString);
        }

        public List<HourDetailModel> GetHoursWithFilters(DynamicParameters parameters)
        {
            var result = _con.Query<HourDetailModel>($"P_GetHoursWithFiltersInDetails", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public List<HourDetailModel> GetHoursReport(DynamicParameters parameters)
        {
            var result = _con.Query<HourDetailModel>($"P_GetHoursWithFiltersInDetails_Report", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }
        public List<OrderPaginationModel> PaginateOrders(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_PaginateOrders", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        public int GetProjectsPaginationCount(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetProjectPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<ProjectPaginationModel> PaginateProjects(DynamicParameters parameters)
        {
            return _con.Query<ProjectPaginationModel>("P_PaginateProjects", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        public int GetOrdersPaginationCountForPwa(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetOrderPaginationTotalCountForPWA", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<OrderPaginationModel> PaginateOrdersForPwa(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_PaginateOrdersForPWA", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        public int GetProductsPaginationCount(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetProductPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<ProductPaginationModel> PaginateProducts(DynamicParameters parameters)
        {
            return _con.Query<ProductPaginationModel>("P_PaginateProducts", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<OrdersInEquipment> GetOrdersInEquipment(DynamicParameters parameters)
        {
            return _con.Query<OrdersInEquipment>("P_GetOrdersInEquipment", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<HoursInDetail> GetHoursWithFiltersInDetails(DynamicParameters parameters)
        {
            return _con.Query<HoursInDetail>("P_GetHoursWithFiltersInDetails", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<HoursInDetail> GetHoursWithFiltersForReport(DynamicParameters parameters)
        {
            return _con.Query<HoursInDetail>("P_GetHoursWithFiltersForReport", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public decimal GetTotalHoursBetweenDates(DynamicParameters parameters)
        {
            var value = _con.Query<decimal>("P_GetTotalHoursBetweenDates", parameters, commandType: CommandType.StoredProcedure)?.FirstOrDefault();
            if(value == null)
            {
                value = 0;
            }
            return (decimal)value;
        }

        public List<UniMicroReportViewModel> GetExternalReportViewModels()
        {
            return _con.Query<UniMicroReportViewModel>("P_GetExternalReports", null, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<CustomerPaginationModel> PaginateCustomers(DynamicParameters parameters)
        {
            return _con.Query<CustomerPaginationModel>("P_PaginateCustomers", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<EquipmentPaginationModel> PaginateEquipments(DynamicParameters parameters)
        {
            return _con.Query<EquipmentPaginationModel>("P_PaginateEquipments", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<InternalEquipmentPaginationModel> PaginateInternalEquipments(DynamicParameters parameters)
        {
            return _con.Query<InternalEquipmentPaginationModel>("P_PaginateInternalEquipments", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<EquipmentPaginationModel> PaginateCustomerEquipments(DynamicParameters parameters)
        {
            return _con.Query<EquipmentPaginationModel>("P_PaginateCustomerEquipments", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<EquipmentPaginationModel> PaginateOrderEquipments(DynamicParameters parameters)
        {
            return _con.Query<EquipmentPaginationModel>("P_PaginateOrderEquipments", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public InvoiceResultEHF GetInvoiceEHFResult(DynamicParameters parameters)
        {
            var result = _con.QueryMultiple($"P_GetInvoiceEHFResult", parameters, commandType: CommandType.StoredProcedure);
            var invoiceEHF = result.Read<InvoiceEHF>().ToList();
            var invoiceItemEHF = result.Read<InvoiceItemEHF>().ToList();
            var getInvoiceSumEx = result.Read<decimal?>().ToList();
            var getInvoiceMVA = result.Read<decimal?>().ToList();
            InvoiceResultEHF invoiceResultEHF = new InvoiceResultEHF();
            invoiceResultEHF.InvoiceEHF = invoiceEHF[0];
            invoiceResultEHF.ListOfInvoiceItemEHF = invoiceItemEHF;
            invoiceResultEHF.GetInvoiceSumExVat = getInvoiceSumEx[0];
            invoiceResultEHF.GetInvoiceMVA = getInvoiceMVA[0];
            return invoiceResultEHF;
        }

        public int GetBuildingPaginationCount(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetBuildingPaginationTotalCount", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<BuildingPaginationModel> PaginateBuildings(DynamicParameters parameters)
        {
            return _con.Query<BuildingPaginationModel>("P_PaginateBuildings", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<OrderPaginationModel> GetMyOrders(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_GetMyOrders", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<OrderPaginationModel> GetMyOrdersWithGlobalState(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_GetMyOrdersWithGlobalState", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        public List<OrderPaginationModel> GetMyProjectsWithGlobalState(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_GetMyProjectsWithGlobalState", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<OrderPaginationModel> GetOrders(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModel>("P_GetOrders", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public OrderDetailViewModel GetOrderDetailView(DynamicParameters parameters)
        {
            return _con.Query<OrderDetailViewModel>("P_GetOrderDetailView", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<OrderOverviewViewModel> GetOrderOverviewView(DynamicParameters parameters)
        {
            return _con.Query<OrderOverviewViewModel>("P_GetOrderOverview", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<OrderPaginationModelWithCompleted> GetMyOrdersIncludingCompleted(DynamicParameters parameters)
        {
            return _con.Query<OrderPaginationModelWithCompleted>("P_GetMyOrdersIncludingCompletedOrders", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<CustomerRelateBuildingModel> GetCustomerRelateBuildings(DynamicParameters parameters)
        {
            return _con.Query<CustomerRelateBuildingModel>("P_GetBuildingsForCustomerRelation", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        #region orderimage
        public List<OrderImageModel> GetOrderImages(OrderImageSearchFilter filter)
        {
            string _query = string.Empty;
            _query = @"select ordImage.*,usr.Name  from OrderImage(nolock) as ordImage
                inner join
                [User](nolock) as usr on usr.Id = ordImage.Created_By ";
            DynamicParameters parameters = new DynamicParameters();

            _query = _query + " and Order_Id=@Order_Id ";
            parameters.Add("@Order_Id", filter.Order_Id);

            if (!string.IsNullOrEmpty(filter.SearchText))
            {
                _query = _query + " and Comment like '%'+@SearchText+'%'";
                parameters.Add("@SearchText", filter.SearchText);
            }
            if(!string.IsNullOrEmpty(filter.FromDate) && !string.IsNullOrEmpty(filter.ToDate))
            {
                _query=_query+ " and Created_On  between @FromDate AND @ToDate ";
                parameters.Add("@FromDate", filter.FromDate);
                parameters.Add("@ToDate", filter.ToDate);
            }
            if (filter.Created_By > 0)
            {
                _query = _query + " and Created_By=@Created_By ";
                parameters.Add("@Created_By", filter.Created_By);
            }
            return _con.Query<OrderImageModel>(_query, parameters, commandType: CommandType.Text).ToList();
        }
        #endregion
        #region Notifications
        public int SetNotificationsInQueue()
        {
        
            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<int>("P_SetNotificationsInQueueEmail", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }
        public List<NotificationsQueueEmailModel> GetNotificationsFromQueue()
        {
            string query = "select Id,rel_id,notification_type from NotificationsQueueEmail where notification_status='pending'";
            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<NotificationsQueueEmailModel>(query, parameters, commandType: CommandType.Text).ToList();
        }
        #endregion
        #region Todo
        public ToDoResult GetToDoPaginationList(DynamicParameters parameters)
        {
            var results = _con.QueryMultiple("P_ToDoPaginate", parameters, commandType: CommandType.StoredProcedure);
            IEnumerable<ToDoModel> response = results.Read<ToDoModel>();
            int _totalRecord = results.Read<int>().FirstOrDefault();
            if (response.Count() == 0)
            {
                _totalRecord = 0;
            }
            return new ToDoResult { result = response, TotalRecords = _totalRecord };
        }

        #endregion
        #region Dashbaord
        public List<ProjectResourceCalendar_dbresult> ProjectResourceCalendarEvents(string startDate,string endDate)
        {
            DynamicParameters parameters = new DynamicParameters();
           
            string query = @"Declare @MinYear int
select @MinYear=year(isnull(min(StartDate),getdate())) from [Order];

select ord.Id as eventId,ord.Number,ord.Name, responsible.Id as resourceId,responsible.Name as Title,  FORMAT(ord.StartDate,'dd.MM.yyyy HH.mm.ss') as StartDate,FORMAT(ISNULL(ord.EndDate,  getdate()),'dd.MM.yyyy HH.mm.ss') as EndDate from [Order]  ord
            inner join
            [User] as responsible on responsible.Id=ord.Responsible_Id and ord.Responsible_Id<>0 and ord.StartDate is not null {startDateQuery} 
            union all
            select ord.Id as eventId,ord.Number,ord.Name, participantUser.Id as resourceId,participantUser.Name as Title,  FORMAT(ord.StartDate,'dd.MM.yyyy HH.mm.ss') as StartDate,FORMAT(ISNULL(ord.EndDate,  getdate()),'dd.MM.yyyy HH.mm.ss') as EndDate from [Order]  ord
            inner join
			OrderParticipantStatus as ordParticipant on ordParticipant.OrderId=ord.Id
			inner join
            [User] as participantUser on participantUser.Id=ordParticipant.UserId 
			and  ord.StartDate is not null  {startDateQuery}";
            if (!string.IsNullOrEmpty(startDate) && !string.IsNullOrEmpty(endDate))
            { 
                string _filter = " and  year(ord.StartDate) >= @MinYear  ";
                query = query.Replace("{startDateQuery}",_filter) ;

                parameters.Add("@startDate", startDate);
               // parameters.Add("@endDate", endDate);
            }
            else
            {
                query.Replace("{startDateQuery}", " ");
            }
            query = query + " order by responsible.Name,StartDate asc";
            return _con.Query<ProjectResourceCalendar_dbresult>(query, parameters, commandType: CommandType.Text).ToList();
        }
        public List<ProjectResourceCalendar_dbresult> ProjectResourceCalendarEventsByUser(string startDate, string endDate, int userId)
        {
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
                string _filter = " and  year(ord.StartDate) >= @MinYear    ";
                query = query.Replace("{startDateQuery}", _filter);

                parameters.Add("@startDate", startDate);
               // parameters.Add("@endDate", endDate);
            }
            else
            {
                query.Replace("{startDateQuery}", " ");
            }
            parameters.Add("@UserId", userId);
            query = query + " order by responsible.Name,StartDate asc";
            return _con.Query<ProjectResourceCalendar_dbresult>(query, parameters, commandType: CommandType.Text).ToList();
        }
        public List<LeaveList> GetLeaveList()
        {
            string query = @"
                select _hour.Id,_hour.State,isnull(_hour.Break_Hr,0.0) as Break_Hr,isnull(_hour.Amount,0.0) as Amount, _hour.Start_Date,_hour.End_Date,DATEDIFF( DAY,_hour.Start_Date, _hour.End_Date) AS total_days,responsible.Name as FullName,aType.Name as AbsenceType from [Hour] as _hour
                inner join
                [User] as responsible on responsible.Id=_hour.User_Id 
                inner join
                AbsenceType as aType on aType.Id=_hour.AbsenceType_Id
                and AbsenceType_Id is not null and MONTH(_hour.Start_Date)=Month(getdate())
                order by _hour.Start_Date desc";
            DynamicParameters parameters = new DynamicParameters();
            return _con.Query<LeaveList>(query, parameters, commandType: CommandType.Text).ToList();
        }
        #endregion


        #region WarehouseProcedures


        public List<WarehouseOrderPaginationModel> PaginateWarehouseOrders(DynamicParameters parameters)
        {
            return _con.Query<WarehouseOrderPaginationModel>("P_PaginateWarehouseOrders", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<SupplierOrderModel> GetSupplierOrderWithQty(DynamicParameters parameters)//added
        {
            var result = _con.Query<SupplierOrderModel>($"P_GetSupplierOrdersWithQty", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public int GetSupplierOrderCount()//added
        {
            return _con.Query<int>($"P_GetSupplierOrdersWithQtyCount", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public int GetTransferOrderCount()//added
        {
            return _con.Query<int>($"P_GetTransferOrdersCountForPWA", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<AdjustmentOrderModel> GetAdjustmentOrderForPWA(DynamicParameters parameters) //added
        {
            var result = _con.Query<AdjustmentOrderModel>($"P_GetAdjustmentOrdersForPWA", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public int GetAdjustmentOrderCount()//added
        {
            return _con.Query<int>($"P_GetAdjustmentOrdersCountForPWA", null, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<TransferOrderModel> GetTransferOrderForPWA(DynamicParameters parameters)//added
        {
            var result = _con.Query<TransferOrderModel>($"P_GetTransferOrdersForPWA", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public List<ProductByOrder> GetProductByOrderWithQty(DynamicParameters parameters)//added
        {
            var result = _con.Query<ProductByOrder>($"P_GetProductByOrdersWithQty", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public List<StockPaginationResult> GetStocksPagination(DynamicParameters parameters)//added
        {
            return _con.Query<StockPaginationResult>("P_GetStocksPagination", parameters, commandTimeout: 60, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ProductSearchModel> SearchForProduct(DynamicParameters parameters)//added
        {
            return _con.Query<ProductSearchModel>("P_SearchForProduct", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<ProductSearchModel> SearchForProductBySupplier(DynamicParameters parameters)//added
        {
            return _con.Query<ProductSearchModel>("P_SearchForProductBySupplier", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public ProductWrapper GetProductInformation(DynamicParameters parameters)//added
        {
            var result = _con.QueryMultiple($"P_GetProductStockRecords", parameters, commandType: CommandType.StoredProcedure);
            var productInfo = result.Read<ProductStockInfo>().ToList();
            var customerOrders = result.Read<ProductCustomerOrder>().ToList();
            var supplierOrders = result.Read<ProductSupplierOrder>().ToList();
            ProductWrapper productWrapper = new ProductWrapper();
            productWrapper.ProuductInfo = productInfo;
            productWrapper.CustomerOrders = customerOrders;
            productWrapper.SupplierOrders = supplierOrders;
            return productWrapper;
        }

        public List<CCSheetItemPaginationModel> PaginateCCSheetItem(DynamicParameters parameters)
        {
            return _con.Query<CCSheetItemPaginationModel>("P_PaginateCCSheetItems", parameters, commandType: CommandType.StoredProcedure).ToList();
        }
        public List<CCSheetAddNewSearchResult> GetCCSheetAddNewSearchResult(DynamicParameters parameters)
        {
            var result = _con.Query<CCSheetAddNewSearchResult>($"P_SearchNewCCSheetProduct", parameters, commandType: CommandType.StoredProcedure).ToList();
            return result;
        }

        public int GetProductBatchHistoryPaginationCount(DynamicParameters parameters)
        {
            return _con.Query<int>("P_GetBatchHistoryPaginationCount", parameters, commandType: CommandType.StoredProcedure).FirstOrDefault();
        }

        public List<ProductBatchHistoryPaginationModel> PaginateProductBatchHistory(DynamicParameters parameters)
        {
            return _con.Query<ProductBatchHistoryPaginationModel>("P_PaginateProductBatchHistories", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<SupplierProductPackage> GetSupplierProductpakage(DynamicParameters parameters)
        {
            return _con.Query<SupplierProductPackage>("P_GetSupplierProductAndPackages", parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        #endregion WarehouseProcedures
    }
}
