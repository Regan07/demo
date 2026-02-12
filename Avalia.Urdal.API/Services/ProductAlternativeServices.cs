using AutoMapper;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    /// <summary>
    /// Service for handling product alternatives and replacements business logic
    /// Implements priority-based checking: Scrap > UseUpStock > Alternative
    /// </summary>
    public class ProductAlternativeServices : IProductAlternativeServices
    {
        private readonly IDBRepository<ProductAlternative> _productAlternativeRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IStockServices _stockServices;
        private readonly IMapper _mapper;

        // Action type constants
        private const string ACTION_TYPE_BLOCK = "block";
        private const string ACTION_TYPE_WARN = "warn";
        private const string ACTION_TYPE_SUGGEST = "suggest";
        private const string ACTION_TYPE_ALTERNATIVES = "alternatives";
        private const string ACTION_TYPE_NONE = "none";

        public ProductAlternativeServices(
            IDBRepository<ProductAlternative> productAlternativeRepository,
            IDBRepository<Product> productRepository,
            IStockServices stockServices,
            IMapper mapper)
        {
            _productAlternativeRepository = productAlternativeRepository;
            _productRepository = productRepository;
            _stockServices = stockServices;
            _mapper = mapper;
        }

        /// <summary>
        /// Checks product alternatives/replacements and returns appropriate action
        /// Priority: Scrap (blocks) > UseUpStock (conditional) > Alternative (suggestions)
        /// </summary>
        public async Task<ProductAlternativeCheckResponse> CheckProductAlternatives(int productId)
        {
            // Get the product
            var product = await _productRepository.GetById(productId);
            if (product == null)
            {
                return null;
            }

            var response = new ProductAlternativeCheckResponse
            {
                ProductId = productId,
                ProductNumber = product.Number,
                ProductName = product.Name,
                ActionType = ACTION_TYPE_NONE,
                AlternativeProducts = new List<AlternativeProductInfo>()
            };

            // Get all alternatives for this product
            var alternatives = await _productAlternativeRepository.GetMultiple(x => x.ProductId == productId);
            if (alternatives == null || !alternatives.Any())
            {
                return response;
            }

            var alternativesList = alternatives.ToList();

            // Priority 1: Check for SCRAP replacements (blocks sale completely)
            // Includes both linked products (AlternativeProductId > 0) and free-text entries (Number field)
            var scrapReplacement = alternativesList.FirstOrDefault(x =>
                x.RelationType != null &&
                x.RelationType.ToLower() == Constants.RELATION_TYPE_SCRAP &&
                ((x.AlternativeProductId != null && x.AlternativeProductId > 0) || !string.IsNullOrEmpty(x.Number)));

            if (scrapReplacement != null)
            {
                var replacementInfo = await getAlternativeProductInfo(scrapReplacement);
                if (replacementInfo != null)
                {
                    response.ActionType = ACTION_TYPE_BLOCK;
                    response.ReplacementProduct = replacementInfo;
                    response.Priority = 1;
                    return response;
                }
            }

            // Priority 2: Check for USE_UP_STOCK replacements (conditional based on stock)
            // Includes both linked products (AlternativeProductId > 0) and free-text entries (Number field)
            var useUpStockReplacements = alternativesList
                .Where(x => x.RelationType != null &&
                           x.RelationType.ToLower() == Constants.RELATION_TYPE_USE_UP_STOCK &&
                           ((x.AlternativeProductId != null && x.AlternativeProductId > 0) || !string.IsNullOrEmpty(x.Number)))
                .ToList();

            if (useUpStockReplacements.Any())
            {
                // Get stock for the current product
                var stockData = await getStockForProduct(productId);
                response.CurrentStock = stockData;

                // Get the primary replacement (use_up_stock products go to ReplacementProduct only, NOT AlternativeProducts)
                var primaryReplacement = await getAlternativeProductInfo(useUpStockReplacements.First());
                if (primaryReplacement != null)
                {
                    response.ReplacementProduct = primaryReplacement;
                }

                if (stockData > 0)
                {
                    // Has stock - allow sale but warn user
                    response.ActionType = ACTION_TYPE_WARN;
                    response.Priority = 2;
                }
                else
                {
                    // No stock - suggest replacement
                    response.ActionType = ACTION_TYPE_SUGGEST;
                    response.Priority = 2;
                }
            }

            // Priority 3: Check for ALTERNATIVE products (suggestions only)
            // Includes both linked products (AlternativeProductId > 0) and free-text entries (Number field)
            var alternativeProducts = alternativesList
                .Where(x => x.RelationType != null &&
                           x.RelationType.ToLower() == Constants.RELATION_TYPE_ALTERNATIVE &&
                           ((x.AlternativeProductId != null && x.AlternativeProductId > 0) || !string.IsNullOrEmpty(x.Number)))
                .ToList();

            if (alternativeProducts.Any())
            {
                // Get stock for the current product
                var stockData = await getStockForProduct(productId);
                response.CurrentStock = stockData;
                // If we don't already have a higher priority action (warn/suggest), set to alternatives
                if (response.ActionType == ACTION_TYPE_NONE)
                {
                    response.ActionType = ACTION_TYPE_ALTERNATIVES;
                    response.Priority = 3;
                }

                // Add all alternative products to the list
                foreach (var alt in alternativeProducts)
                {
                    var altInfo = await getAlternativeProductInfo(alt);
                    if (altInfo != null && !response.AlternativeProducts.Any(a => a.ProductId == altInfo.ProductId))
                    {
                        response.AlternativeProducts.Add(altInfo);
                    }
                }
            }

            return response;
        }

        /// <summary>
        /// Gets detailed information about an alternative product including stock
        /// </summary>
        private async Task<AlternativeProductInfo> getAlternativeProductInfo(ProductAlternative alternative)
        {
            if (alternative == null)
            {
                return null;
            }

            Product alternativeProduct = null;

            // Check if it's a linked product or free-text entry
            if (alternative.AlternativeProductId.HasValue && alternative.AlternativeProductId.Value > 0)
            {
                alternativeProduct = await _productRepository.GetById(alternative.AlternativeProductId.Value);
            }

            // If it's a free-text entry (Number field only), return basic info
            if (alternativeProduct == null && !string.IsNullOrEmpty(alternative.Number))
            {
                return new AlternativeProductInfo
                {
                    ProductId = 0,
                    ProductNumber = alternative.Number,
                    ProductName = alternative.Number, // Free-text entries don't have names
                    RelationType = alternative.RelationType?.ToLower(),
                    CurrentStock = null,
                    IsActive = null
                };
            }

            if (alternativeProduct == null)
            {
                return null;
            }

            // Get stock for this alternative product
            decimal? stockQty = null;
            try
            {
                stockQty = await getStockForProduct(alternativeProduct.Id);
            }
            catch
            {
                // If stock fetch fails, continue without stock info
                stockQty = null;
            }

            return new AlternativeProductInfo
            {
                ProductId = alternativeProduct.Id,
                ProductNumber = alternativeProduct.Number,
                ProductName = alternativeProduct.Name,
                RelationType = alternative.RelationType?.ToLower(),
                CurrentStock = stockQty,
                IsActive = alternativeProduct.IsActive,
                CostPrice = alternativeProduct.CostPrice,
                SalePrice = alternativeProduct.SalesPrice
            };
        }

        /// <summary>
        /// Gets total stock across all warehouses for a product
        /// </summary>
        private async Task<decimal> getStockForProduct(int productId)
        {
            try
            {
                var stockFilter = new StockListFilter
                {
                    ProductIds = new List<int> { productId }
                };

                var stockData = await _stockServices.GetStockDataForProducts(stockFilter);

                if (stockData != null && stockData.Any())
                {
                    // Sum up stock across all locations
                    return stockData.Sum(s => s.OnStock);
                }

                return 0;
            }
            catch (Exception)
            {
                // If stock check fails, return 0
                // You may want to log this error
                return 0;
            }
        }

        /// <summary>
        /// Gets all alternatives for a product with enriched product details
        /// Includes both linked products and free-text alternatives
        /// </summary>
        public async Task<IEnumerable<ProductAlternativeDetailDto>> GetProductAlternativesWithDetails(int productId)
        {
            var alternatives = await _productAlternativeRepository.GetMultiple(x => x.ProductId == productId);
            var alternativeIds = alternatives
                .Where(x => x.AlternativeProductId.HasValue)
                .Select(x => x.AlternativeProductId.Value)
                .Distinct()
                .ToList();

            var products = alternativeIds.Any()
                ? await _productRepository.GetMultiple(x => alternativeIds.Contains(x.Id))
                : new List<Product>();

            var result = alternatives.Select(alt => new ProductAlternativeDetailDto
            {
                Id = alt.Id,
                ProductId = alt.ProductId,
                AlternativeProductId = alt.AlternativeProductId,
                Number = alt.Number,
                ProductNumber = products.FirstOrDefault(p => p.Id == alt.AlternativeProductId)?.Number,
                ProductName = products.FirstOrDefault(p => p.Id == alt.AlternativeProductId)?.Name,
                RelationType = alt.RelationType
            });

            return result;
        }

        /// <summary>
        /// Checks if a product is replaced (has replaced_by_stock relation type and zero stock)
        /// </summary>
        public async Task<bool> CheckIfProductIsReplaced(int productId)
        {
            // Check if product has replaced_by_stock relation type
            var hasReplacedByStockRelation = await _productAlternativeRepository
                .GetMultiple(x => x.ProductId == productId && 
                                 x.RelationType != null && 
                                 x.RelationType.ToLower() == Constants.RELATION_TYPE_USE_UP_STOCK);

            if (hasReplacedByStockRelation == null || !hasReplacedByStockRelation.Any())
            {
                return false;
            }

            // Check if stock is 0
            var stockData = await getStockForProduct(productId);
            return stockData == 0;
        }

        /// <summary>
        /// Checks if a product is scrapped (has replaced_by_scrap relation type)
        /// </summary>
        public async Task<bool> CheckIfProductIsScrapped(int productId)
        {
            // Check if product has replaced_by_scrap relation type
            var hasScrapRelation = await _productAlternativeRepository
                .GetMultiple(x => x.ProductId == productId && 
                                 x.RelationType != null && 
                                 x.RelationType.ToLower() == Constants.RELATION_TYPE_SCRAP);

            return hasScrapRelation != null && hasScrapRelation.Any();
        }
    }
}
