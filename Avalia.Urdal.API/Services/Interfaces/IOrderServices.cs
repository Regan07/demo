using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOrderServices
    {
        decimal GetExchangeRate(int invoiceCurrencyId, IEnumerable<Currency> allCurrencies);
        Task<List<OrderReportResult>> GetReportResult(OrderReportRequestModel request);
        Task<List<OrderReportResult>> GetProjectReportResult(OrderReportRequestModel request);
        Task<string> GenerateReportExcel(string reportName, List<OrderReportResult> records, List<string> columns);
        Task<string> GenerateProjectReportExcel(string reportName, List<OrderReportResult> records, List<string> columns);
        Task<string> ExportOrdersAsXlsx(IEnumerable<OrderPaginationModel> orders, string lang);
        Task ImportOrders(string filePath, int userId);
        Task<ProductWrapper> GetProductDetails(string barCode);
        Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid);
        Task SendOrderNotificationFromSmsSetting(Order order, string action, Order oldOrder = null);
        Task<Order> CreateOrder(CreateOrderModel obj, int equipment_id, int building_id, string from_module, bool isfromequipmentrental, bool isfrompartialcredit = false, int clonedorder = 0, string selectedequipments = "", bool includeEquipmentProducts = true, bool isRestOrder = false);
        Task<Order> CreateOrderFromProject(Project project);

        Task CreateDefaultChecklistsForOrders(List<Order> orders);
        Task SendOrderStatusToProjectLeader(Order oldOrderObj, Order newOrderObj);
        Task SendOrderNotificationToResponsibleOrParticipant(Order oldOrderObj, Order newOrderObj);
        Task AddHistory(Order obj, string comments = null, string recipients = null, string mailId = null);

        Task CloneEarningAndDiscountsFromProject(int orderId, int projectId);
        Task CloneFixedPricingFromProjectIntoOrder(int orderId, int? projectId);
        Task CloneFixedPricingFromAnotherOrder(int targetOrderId, int? sourceOrderId);
        Task CloneEarningAndDiscountsFromAnotherOrder(int targetOrderId, int sourceOrderId);
        Task<bool> UpdatePriceFromSource(int orderId, string source);
        Task CloneEarningAndDiscountsFromCustomer(int orderId, int customerId, bool canOverwrite = false);
        Task CloneFixedPricingFromCustomerIntoOrder(int orderId, int? customerId, bool canOverwrite = false);
        Task<List<int>> CreateOrderFromEquipments(CreateOrderFromEquipmentsModel model);
        Task<Order> CreateSingleOrderFromEquipments(CreateOrderFromEquipmentsModel model);

        Task<string> GetOrderEquipmentDescriptionContent(int order_id, int equipmentId);

        bool CheckIsResponsibleOrParticipantModified(Order oldOrder, Order newObj);
        bool IsParticipantStatusModified(string oldStatus, string newStatus);
        bool IsResponsibleStatusModified(string oldStatus, string newStatus);

        Order validateOrderParticipantAndResponsible(Order order);

        Task ManageParticipantStates(Order order);
        Task SyncOrderResourcePlannings(Order order);
        Task CopyOrder(CopyOrderModel model, Order destOrder = null);
        Task<OrderOverviewModel> GetPickedAndToPickProducts(int orderId);
        Task<List<OrderOverviewWithPackedModel>> MaterialsForOrderIncludesPackedQty(int orderId);
        Task<Order> CreateStoreSaleOrder(Order order);
        Task<ProductsViewWithStock> GetProductView(string productCode);
        Task CreateRestOrderFromUninvoicedItems(int originalOrderId);
        Task<Order> CreateOrderFromServiceContract(ServiceContract obj, int orderTypeId);
        Task<OrderComparisonResult> CheckOrderCustomerAndRelatedChanges(OrderComparisonRequestModel request);
    }
}
