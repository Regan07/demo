CREATE OR ALTER PROCEDURE [dbo].[P_SearchForProductSimplified]
    @id INT,
    @orderId INT = NULL,
    @offerId INT = NULL,
    @limit INT,
    @excludeProductId INT,
    @term VARCHAR(255) = '',
	@includeShortName BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Optimized query using ProductPaginationView for improved performance
    SELECT TOP (@limit)
        PPV.ProductId AS Id,
        PPV.Number,
        PPV.Name,
		P.ShortName,
        PPV.BatchRequired,
        PPV.UnitId,
        PPV.SaleUnitName AS UnitName,
        PPV.IsActive,
        PPV.CostPrice,
        P.EarningGroupId,
        P.OpenStructure,
        PPV.Type,
        P.Operation_Type,
        P.Workflow_Id,
        PPV.IsPackage,
        PPV.Group_Id,
        P.Equipment,
        P.SetNoDiscountAndEarning,
        PPV.StockItem,
        PPV.VATId,
        PPV.ProductSupplierId,
        PPV.AlternativeProductNumber_1,
        PPV.AlternativeProductNumber_2,
        PPV.SupplierArticleNumber,
        PPV.SupplierArticleName,
        PPV.SupplierName
        -- Fields from Product table that exist in ProductSearchModel
        
    FROM ProductPaginationView PPV
    LEFT JOIN Product P ON PPV.ProductId = P.Id -- Only join for fields not in view
    WHERE PPV.IsActive = 1 
        AND ISNULL(P.Is_Rate, 0) = 0 
        AND (@id = 0 OR PPV.ProductId = @id)
        AND (@excludeProductId = 0 OR PPV.ProductId != @excludeProductId)
        AND (PPV.Number LIKE '%' + @term + '%'
            OR PPV.Name LIKE '%' + @term + '%'
            OR PPV.Barcode LIKE '%' + @term + '%'
            OR (@includeShortName = 1 AND P.ShortName LIKE '%'+@term+'%')
            OR PPV.SupplierArticleNumber LIKE '%' + @term + '%'
            OR PPV.SupplierArticleName LIKE '%' + @term + '%'
            OR PPV.AlternativeProductNumber_1 LIKE '%' + @term + '%'
            OR PPV.AlternativeProductNumber_2 LIKE '%' + @term + '%')
    ORDER BY PPV.Number, PPV.Name;

    EXEC sp_recompile P_SearchForProductSimplified;
END