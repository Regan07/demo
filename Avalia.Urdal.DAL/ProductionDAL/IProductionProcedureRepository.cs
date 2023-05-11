using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.ProductionDAL
{
    public interface IProductionProcedureRepository
    {
        List<ProductListPageModel> GetProductListPageModels(string term, string operation_type, bool only_active, int? supplier_id);
        List<ProductSimplifiedModel> SearchProducts(string term, bool searchAll, bool isProduct, bool only_active);
        List<ProductSimplifiedModel> GetProductsInvolvedInProductionOrder(int orderId);
    }
}
