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

    DECLARE @AlternativeNumbersEnabled BIT = 0;

    -- Check if AlternativeNumbers field is enabled in FieldCustomization
    IF EXISTS (
        SELECT 1 
        FROM FieldCustomization 
        WHERE FieldName = 'alternativenumbers' AND Module = 'product' AND IsVisible = 1
    )
    BEGIN
        SET @AlternativeNumbersEnabled = 1;
    END

    -- Optimized query using ProductPaginationView for improved performance
    -- Get all alternative numbers as comma-separated string
    -- Includes both linked product numbers and free-text entries
    ;WITH CTE_AlternativeNumbers AS (
        SELECT
            PA.ProductId,
            STRING_AGG(
                CASE 
                    WHEN PA.AlternativeProductId IS NOT NULL THEN Alt.Number
                    ELSE PA.Number
                END,
                ', '
            ) WITHIN GROUP (ORDER BY PA.Id) AS AlternativeNumbers
        FROM ProductAlternative PA
        LEFT JOIN Product Alt ON PA.AlternativeProductId = Alt.Id
        WHERE @AlternativeNumbersEnabled = 1
            AND (PA.AlternativeProductId IS NULL OR Alt.IsActive = 1)
        GROUP BY PA.ProductId
    )
    -- Check if product has alternatives (only 'alternative' relation type)
    -- Includes both linked products and free-text entries (AlternativeProductId IS NULL)
    -- Only runs if AlternativeNumbers feature is enabled
    ,CTE_HasAlternatives AS (
        SELECT DISTINCT
            PA.ProductId,
            1 AS HasAlts
        FROM ProductAlternative PA
        LEFT JOIN Product Alt ON PA.AlternativeProductId = Alt.Id
        WHERE @AlternativeNumbersEnabled = 1
            AND PA.RelationType = 'alternative'
            AND (PA.AlternativeProductId IS NULL OR Alt.IsActive = 1)
    )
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
        PPV.SupplierName,
        -- HasAlternatives flag (only when AlternativeNumbers feature is enabled)
        CASE 
            WHEN @AlternativeNumbersEnabled = 1 AND HasAlts.HasAlts = 1 THEN 1
            ELSE 0
        END AS HasAlternatives,
        -- AlternativeNumbers as comma-separated string
        CTE_Alt.AlternativeNumbers
        -- Fields from Product table that exist in ProductSearchModel
        
    FROM ProductPaginationView PPV
    LEFT JOIN Product P ON PPV.ProductId = P.Id -- Only join for fields not in view
    LEFT JOIN CTE_AlternativeNumbers CTE_Alt ON CTE_Alt.ProductId = PPV.ProductId
    LEFT JOIN CTE_HasAlternatives HasAlts ON HasAlts.ProductId = PPV.ProductId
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
            OR PPV.AlternativeProductNumber_2 LIKE '%' + @term + '%'
            OR (@AlternativeNumbersEnabled = 1 AND CTE_Alt.AlternativeNumbers LIKE '%' + @term + '%'))
    ORDER BY PPV.Number, PPV.Name;

    EXEC sp_recompile P_SearchForProductSimplified;
END