using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    /// <summary>
    /// Response model for product alternative check
    /// </summary>
    public class ProductAlternativeCheckResponse
    {
        /// <summary>
        /// The original product ID being checked
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product number
        /// </summary>
        public string ProductNumber { get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Action type: 'block' (scrap), 'warn' (use up stock with stock), 'suggest' (use up stock without stock), 'alternatives' (show alternatives), 'none' (no action)
        /// </summary>
        public string ActionType { get; set; }

        /// <summary>
        /// Current stock quantity across all warehouses
        /// </summary>
        public decimal? CurrentStock { get; set; }

        /// <summary>
        /// The primary replacement product (for scrap or use up stock)
        /// </summary>
        public AlternativeProductInfo ReplacementProduct { get; set; }

        /// <summary>
        /// List of alternative products
        /// </summary>
        public List<AlternativeProductInfo> AlternativeProducts { get; set; }

        /// <summary>
        /// Priority level: 1 = Scrap (highest), 2 = UseUpStock, 3 = Alternative (lowest)
        /// </summary>
        public int? Priority { get; set; }
    }

    /// <summary>
    /// Information about an alternative or replacement product
    /// </summary>
    public class AlternativeProductInfo
    {
        /// <summary>
        /// Product ID
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product number
        /// </summary>
        public string ProductNumber { get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Relation type: 'scrap', 'use_up_stock', 'alternative'
        /// </summary>
        public string RelationType { get; set; }

        /// <summary>
        /// Current stock available for this product
        /// </summary>
        public decimal? CurrentStock { get; set; }

        /// <summary>
        /// Whether this product is active
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Cost price
        /// </summary>
        public decimal? CostPrice { get; set; }

        /// <summary>
        /// Sale price
        /// </summary>
        public decimal? SalePrice { get; set; }
    }

    /// <summary>
    /// Request model for bulk checking products
    /// </summary>
    public class ProductAlternativeCheckRequest
    {
        /// <summary>
        /// List of product IDs to check
        /// </summary>
        public List<int> ProductIds { get; set; }
    }

    /// <summary>
    /// Product alternative with enriched product details
    /// </summary>
    public class ProductAlternativeDetailDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int? AlternativeProductId { get; set; }
        public string Number { get; set; }
        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string RelationType { get; set; }
    }

    /// <summary>
    /// Response model for checking if a product is replaced by stock
    /// </summary>
    public class ProductReplacementStatusResponse
    {
        /// <summary>
        /// The product ID being checked
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Product number
        /// </summary>
        public string ProductNumber { get; set; }

        /// <summary>
        /// Product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Indicates if the product is replaced (has replaced_by_stock relation type AND stock is 0)
        /// </summary>
        public bool IsReplaced { get; set; }

        /// <summary>
        /// Current stock quantity across all warehouses
        /// </summary>
        public decimal CurrentStock { get; set; }

        /// <summary>
        /// The replacement product information (if available)
        /// </summary>
        public AlternativeProductInfo ReplacementProduct { get; set; }
    }
}
