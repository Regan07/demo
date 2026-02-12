using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    /// <summary>
    /// Service for handling product alternatives and replacements logic
    /// </summary>
    public interface IProductAlternativeServices
    {
        /// <summary>
        /// Checks product alternatives/replacements and returns appropriate action based on priority:
        /// 1. Scrap (blocks sale)
        /// 2. UseUpStock (conditional based on stock level)
        /// 3. Alternative (suggestions only)
        /// </summary>
        /// <param name="productId">The product ID to check</param>
        /// <returns>Response with action type, stock info, and alternative products</returns>
        Task<ProductAlternativeCheckResponse> CheckProductAlternatives(int productId);

        /// <summary>
        /// Gets all alternatives for a product with enriched product details
        /// </summary>
        /// <param name="productId">The product ID</param>
        /// <returns>List of alternatives with product number, name, and relation type</returns>
        Task<IEnumerable<ProductAlternativeDetailDto>> GetProductAlternativesWithDetails(int productId);

        /// <summary>
        /// Checks if a product is replaced (has replaced_by_stock relation type and zero stock)
        /// </summary>
        /// <param name="productId">The product ID to check</param>
        /// <returns>True if replaced, false otherwise</returns>
        Task<bool> CheckIfProductIsReplaced(int productId);

        /// <summary>
        /// Checks if a product is scrapped (has replaced_by_scrap relation type)
        /// </summary>
        /// <param name="productId">The product ID to check</param>
        /// <returns>True if scrapped, false otherwise</returns>
        Task<bool> CheckIfProductIsScrapped(int productId);
    }
}
