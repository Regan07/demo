using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IOfferOrderOverviewService
    {
        Task<List<OfferOverviewModel>> GetOverView(int offer_id, List<string> zones);
        //List<ProductViewModel> GetView(int order_id);
        Task AddOrUpdateFromProduct(List<OfferProduct> orderProducts, HoseModel hoseModel, bool fromVismaLakksSync = false);
        void AddOrUpdateFromDrainFill(DrainFill orderProduct, string userInitial, int sysNr, string equipmentNumber, int offer_id);
        void AdddOrUpdateFromHour(List<Hour> hours);
        void AddFromInvoiceItems(List<InvoiceItem> invoiceItems);
        Task ModifyOrderOverviewRowsFromChecklist(int offerId, int offerchecklist_id, List<ChecklistOrderOverviewModel> checklistOrderOverviews);
        //void SetOrderIndex(List<OrderOverview> orderOverviews);
        Task SetOrderIndexForNewRows(OfferOrderOverview orderOverview);
        bool ImportFromEHFXml(int offer_id, string filePath, int userId);
        Task AddProductsToOfferFromEquipment(int equipmentId, int offerId, int userId);
        OfferOrderOverview DoAllSummingForOrderOverview(OfferOrderOverview orderOverview, decimal previousCurrencyExchangeRate = 0, decimal activeCurrencyExchangeRate = 0);
        Task AddAllRowsToFixedPriceRow(List<OfferOrderOverview> allOfferOverviews);
        Task UpdateCalculationOnRelatedParentData(Offer offerObj, OfferOrderOverview offerOrderOverview);
        Task UpdateDataOnChildrenAndNestedChildren(Offer offerObj, OfferOrderOverview offerOrderOverview);
        Task CalculateTotalSalePriceForFixedPriceRow(List<OfferOrderOverview> allOrderOverviews, int fixedRowId);
        Task<bool> UpdateCommentFromPackageContents(int materialId, int count);
        Task<bool> DoBulkCostPriceToSalePriceUpdate(int offerId, List<int> ids);
        Task<bool> DoBulkEarningAndDiscountCalculation(int offerId, List<int> ids);
        Task<bool> DoVatReCalculation(int offerId, List<int> ids);
        Task<bool> DoBulkEarningAndDiscountUpdate(int offerId, List<int> ids, OrderOverviewEarningAndDiscountBulkUpdate model);
        Task<List<OrderMaterialParentRow>> GetOrderMaterialParentRows(int offerId);
        Task<bool> UpdateOrderOverviewPosition(int offerId, UpdateOrderOverviewPositionDto payload);
    }
}
