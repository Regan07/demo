using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface ITurnOverReportServices
    {
        Task<TurnoverResultModel> GetTurnoverData(TurnoverRequestModel model);
        Task<string> ExportTurnoverData(TurnoverRequestModel model);
        Task<List<InvoiceTurnoverModel>> ConstructInvoiceModel(List<Invoice> getInvoices, List<InvoiceItem> allInvoiceItems, List<CustomerIndustry> allIndustries, List<CustomerPriority> allPriorities);
        Task<List<TurnOverReportPerYearForDashboard>> GetOverallTurnoverResult(bool forDashboard, TurnoverRequestModel model);
        TurnOverReportModelForReports ConstructTurnOverReportModelForReports(List<InvoiceTurnoverModel> listOfInvoices);

        Task<List<TurnOverReportPerCustomer>> GetTurnOverReportPerCustomers(TurnoverRequestModel model);

        Task<List<TurnOverReportPerYearForCustomerGrouping>> GetOverallTurnoverResultForCustomerGrouping(TurnoverRequestModel model);
    }
}
