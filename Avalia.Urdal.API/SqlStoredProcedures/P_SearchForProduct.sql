CREATE OR ALTER PROCEDURE [dbo].[P_SearchForProduct]
    @id INT,
    @orderId INT = NULL,
    @offerId INT = NULL,
    @limit INT,
    @excludeProductId INT,
    @term VARCHAR(255),
	@includeShortName BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @InvoiceCurrencyId INT;
    DECLARE @ExchangeRate DECIMAL(18, 4) = 1;
    DECLARE @Today DATE = GETDATE();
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

    -- Determine the CurrencyId from either Order or Offer
    IF @orderId IS NOT NULL AND @orderId > 0
    BEGIN
        SELECT @InvoiceCurrencyId = ORD.InvoiceCurrencyId
        FROM [Order] AS ORD
        WHERE ORD.Id = @orderId;
    END
    ELSE IF @offerId IS NOT NULL AND @offerId > 0
    BEGIN
        SELECT @InvoiceCurrencyId = OFR.InvoiceCurrencyId
        FROM [Offer] AS OFR
        WHERE OFR.Id = @offerId;
    END

    -- If @InvoiceCurrencyId is found, calculate the ExchangeRate
    IF @InvoiceCurrencyId IS NOT NULL
    BEGIN
        ;WITH OrderedCurrencies AS (
            SELECT 
                CurrencyId,
                ExchangeRate,
                ValidFrom,
                ROW_NUMBER() OVER (PARTITION BY CurrencyId ORDER BY ValidFrom DESC) AS RowNum
            FROM 
                Currency
            WHERE 
                CurrencyId = @InvoiceCurrencyId
        )
        SELECT TOP 1 @ExchangeRate = ExchangeRate
        FROM OrderedCurrencies
        WHERE ValidFrom <= @Today
        ORDER BY ValidFrom DESC;
    END

    -- Main query with the exchange rate applied
    ;WITH RankedSuppliers AS (
        SELECT
            ProductId,
            ProductSupplier.Id AS ProductSupplierId,
			ProductSupplier.SupplierId as ActualSupplierId,
            AlternativeProductNumber_1,
            AlternativeProductNumber_2,
            ArticleNumber AS SupplierArticleNumber,
            ArticleName AS SupplierArticleName,
            IsMain,
            ROW_NUMBER() OVER(PARTITION BY ProductId ORDER BY IsMain DESC) AS Rank
        FROM ProductSupplier
    )
	,CTE_UnitMatrix AS (
		SELECT UN_M.UnitId, UN_M.ProductId,
			   ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY ProductId) AS unit_rn
		FROM UnitMatrix AS UN_M
		WHERE IsSaleUnit = 1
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
	-- Get all alternative numbers as comma-separated string
	-- Includes both linked product numbers and free-text entries
	,CTE_AlternativeNumbers AS (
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
    SELECT TOP (@limit)
        Product.Id,
        Product.Number,
        PAP.SalePrice AS ForeignSalePrice,
        Product.Name,
		Product.ShortName,
        Product.BatchRequired,
        Product.UnitId,
        P_Unit.Name AS UnitName,
        Product.IsActive,
        Product.CostPrice,
        IIF(PAP.SalePrice IS NOT NULL AND PAP.SalePrice > 0, PAP.SalePrice * @ExchangeRate, Product.SalesPrice) AS SalesPrice,
        Product.EarningGroupId,
        Product.OpenStructure,
        Product.Type,
        Product.Operation_Type,
        Product.Workflow_Id,
        Product.IsPackage,
        P_Workflow.Is_Generate_WIN AS ProductWorkFlow_Is_Generate_Win,
        P_Workflow.States AS Workflow_States,
        Product.Group_Id,
        Product.Equipment,
        Product.SetNoDiscountAndEarning,
        Product.StockItem,
        Product.VATId,
        RS.ProductSupplierId,
        RS.AlternativeProductNumber_1,
        RS.AlternativeProductNumber_2,
        RS.SupplierArticleNumber,
        RS.SupplierArticleName,
        RS.IsMain,
		Supplier.Name as SupplierName,
		-- HasAlternatives flag (only when AlternativeNumbers feature is enabled)
		CASE 
			WHEN @AlternativeNumbersEnabled = 1 AND HasAlts.HasAlts = 1 THEN 1
			ELSE 0
		END AS HasAlternatives,
		-- AlternativeNumbers as comma-separated string
		AltNums.AlternativeNumbers
    FROM Product
    LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	LEFT JOIN CTE_UnitMatrix ON CTE_UnitMatrix.ProductId = Product.Id AND CTE_UnitMatrix.unit_rn = 1
    LEFT JOIN ProductWorkFlow AS P_Workflow ON Product.Workflow_Id = P_Workflow.Id
    LEFT JOIN [Order] AS ORD ON @orderId IS NOT NULL AND ORD.Id = @orderId
    LEFT JOIN [Offer] AS OFR ON @offerId IS NOT NULL AND OFR.Id = @offerId
    LEFT JOIN [ProductAdditionalPrice] AS PAP ON (ORD.Id IS NOT NULL OR OFR.Id IS NOT NULL) AND PAP.ProductId = Product.Id
        AND PAP.CurrencyId = IIF(@InvoiceCurrencyId > 0, @InvoiceCurrencyId, 0)
    LEFT JOIN RankedSuppliers RS ON Product.Id = RS.ProductId AND RS.Rank = 1
	LEFT JOIN [Customer] Supplier ON Supplier.Id = RS.ActualSupplierId AND Supplier.IsSupplier = 1
	LEFT JOIN CTE_HasAlternatives HasAlts ON HasAlts.ProductId = Product.Id
	LEFT JOIN CTE_AlternativeNumbers AltNums ON AltNums.ProductId = Product.Id
    WHERE Product.IsActive = 1 
        AND Product.Is_Rate = 0 
        AND (Product.NotASaleProduct is NULL OR Product.NotASaleProduct = 0)
        AND (@id = 0 OR Product.Id = @id)
		AND CTE_UnitMatrix.ProductId is not null
        AND (@excludeProductId = 0 OR Product.Id != @excludeProductId)
        AND (Product.Number LIKE '%' + @term + '%'
            OR Product.Name LIKE '%' + @term + '%'
            OR (@includeShortName = 1 AND Product.ShortName LIKE '%'+@term+'%')
            OR Product.Barcode LIKE '%' + @term + '%'
            OR RS.SupplierArticleNumber LIKE '%' + @term + '%'
            OR RS.SupplierArticleName LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_1 LIKE '%' + @term + '%'
            OR RS.AlternativeProductNumber_2 LIKE '%' + @term + '%'
            OR (@AlternativeNumbersEnabled = 1 AND AltNums.AlternativeNumbers LIKE '%' + @term + '%'))
    ORDER BY Product.Number, Product.Name;

    EXEC sp_recompile N'[dbo].[P_SearchForProduct]';

END