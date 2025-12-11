CREATE OR ALTER   PROCEDURE [dbo].[P_SearchForProductBySupplier]
	-- Add the parameters for the stored procedure here
	@supplierId int,
	@orderId INT = NULL,
    @offerId INT = NULL,
	@term varchar(255) = '',
	@productId int,
	@includeShortName BIT = 0
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Normalize NULL term to empty string
    SET @term = ISNULL(@term, '');

	DECLARE @InvoiceCurrencyId INT;
    DECLARE @ExchangeRate DECIMAL(18, 4) = 1;
    DECLARE @Today DATE = GETDATE();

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

    -- Insert statements for procedure here
	;WITH CTE_UnitMatrix AS (
		SELECT UN_M.ProductId,
			   ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY ProductId) AS unit_rn
		FROM UnitMatrix AS UN_M
		WHERE IsSaleUnit = 1
	),

	Records AS (
		SELECT Product.Id,
		Product.Number,
		Product.Name,
		Product.ShortName,
		UnitId,
		P_Unit.Name AS UnitName,
		Product.IsActive,
		Product.CostPrice,
		IIF(PAP.SalePrice IS NOT NULL AND PAP.SalePrice > 0, PAP.SalePrice * @ExchangeRate, Product.SalesPrice) AS SalesPrice,
		Product.OpenStructure,
		Product.Type,
		Product.BatchRequired,
		Product.EarningGroupId,
		Product.Group_Id,
		Product.Equipment,
		Product.SetNoDiscountAndEarning,
		Product.StockItem,
		(Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId) as ProductSupplierId
		From [dbo].Product
		LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
		LEFT JOIN CTE_UnitMatrix ON CTE_UnitMatrix.ProductId = Product.Id AND CTE_UnitMatrix.unit_rn = 1
		LEFT JOIN [Order] AS ORD ON @orderId IS NOT NULL AND ORD.Id = @orderId
		LEFT JOIN [Offer] AS OFR ON @offerId IS NOT NULL AND OFR.Id = @offerId
		LEFT JOIN [ProductAdditionalPrice] AS PAP ON (ORD.Id IS NOT NULL OR OFR.Id IS NOT NULL) AND PAP.ProductId = Product.Id AND PAP.CurrencyId = IIF(@InvoiceCurrencyId > 0, @InvoiceCurrencyId, 0)
		WHERE Product.Id IN (Select ProductSupplier.ProductId FROm ProductSupplier WHERE ProductSupplier.SupplierId = @supplierId AND ProductSupplier.Active = 1) 
		AND Product.IsActive = 1 AND Product.Is_Rate = 0
		AND CTE_UnitMatrix.ProductId is not null
		AND (@productId = 0 OR @productId = Product.Id)
	)

	Select TOP(50) 
	Records.Id,
      Number,
      Records.Name,
	  Records.ShortName,
	  Equipment,
	  UnitName,
	  Records.UnitId,
	  IsActive,
	  BatchRequired,
	  CostPrice,
	  SalesPrice,
	  EarningGroupId,
	  Type,
	  OpenStructure,
	  SetNoDiscountAndEarning,
	  StockItem,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.ArticleName as SupplierArticleName,
	  ProductSupplier.IsMain,
	  ProductSupplier.Active as ProductSupplierActive,
	  Group_Id
	FROM Records
	LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
	WHERE 
	(
		Records.Number LIKE '%'+@term+'%'
		OR CONCAT(Records.Number, ' ', Records.Name) LIKE '%'+@term+'%'
		OR Records.Name LIKE '%'+@term+'%'
		OR (@includeShortName = 1 AND Records.ShortName LIKE '%'+@term+'%')
		OR ProductSupplier.ArticleNumber LIKE '%'+@term+'%'
		OR ProductSupplier.ArticleName LIKE '%'+@term+'%'
		OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@term+'%'
		OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@term+'%'
	)
	ORDER BY Records.Number
END