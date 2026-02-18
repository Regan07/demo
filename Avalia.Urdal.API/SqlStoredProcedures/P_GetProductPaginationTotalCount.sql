CREATE OR ALTER PROCEDURE [dbo].[P_GetProductPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@groupId int,
	@whatToShow int,
	@supplierId int,
	@isMainSupplier int,
	@status int,
	@search varchar(255),
	@offset int,
	@limit int,
	@sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@isfavorite int,
	@isStockItem int,
	@isForRent int,
	@type nvarchar(255),
	@userid int,
	@hasReplacement int = 0,
	@isReplacement int = 0,
	@hasAlternatives int = 0,
	@categoryId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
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

	-- CTEs for ProductAlternative filtering (only if feature is enabled)
	;WITH CTE_HasReplacement AS (
		-- Products that have replacement entries (scrap or use_up_stock)
		SELECT DISTINCT ProductId
		FROM ProductAlternative
		WHERE @AlternativeNumbersEnabled = 1
			AND RelationType IN ('replaced_by_scrap', 'replaced_by_stock')
	),
	CTE_IsReplacement AS (
		-- Products that are used as replacements for other products
		SELECT DISTINCT AlternativeProductId AS ProductId
		FROM ProductAlternative
		WHERE @AlternativeNumbersEnabled = 1
			AND AlternativeProductId IS NOT NULL AND RelationType IN ('replaced_by_scrap', 'replaced_by_stock')
	),
	CTE_HasAlternatives AS (
		-- Products that have alternative entries
		SELECT DISTINCT ProductId
		FROM ProductAlternative
		WHERE @AlternativeNumbersEnabled = 1
			AND RelationType = 'alternative'
	),
	CTE_AlternativeNumbersSearch AS (
		-- Products that have alternatives matching the search term
		SELECT DISTINCT PA.ProductId
		FROM ProductAlternative PA
		LEFT JOIN Product Alt ON PA.AlternativeProductId = Alt.Id
		WHERE @AlternativeNumbersEnabled = 1
			AND (
				(PA.AlternativeProductId IS NOT NULL AND Alt.Number LIKE '%'+@search+'%')
				OR (PA.Number IS NOT NULL AND PA.Number LIKE '%'+@search+'%')
			)
	)
	SELECT Count(*) FROM (
		Select ProductPaginationView.ProductId
		FROM ProductPaginationView
		LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = ProductPaginationView.ProductId AND ProductFavorite.UserId = @userid
		LEFT JOIN CTE_HasReplacement ON CTE_HasReplacement.ProductId = ProductPaginationView.ProductId
		LEFT JOIN CTE_IsReplacement ON CTE_IsReplacement.ProductId = ProductPaginationView.ProductId
		LEFT JOIN CTE_HasAlternatives ON CTE_HasAlternatives.ProductId = ProductPaginationView.ProductId
		LEFT JOIN CTE_AlternativeNumbersSearch ON CTE_AlternativeNumbersSearch.ProductId = ProductPaginationView.ProductId
		WHERE
		(@status = 0 OR (@status = 1 AND IsActive = 1) OR (@status = 2 AND IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Group_Id))
		AND (@categoryId = 0 OR (@categoryId = CategoryId))
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = ProductPaginationView.ProductId AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND IsPackage = 1) OR (@whatToShow = 2 AND IsPackage != 1))
		AND (@isStockItem = 0 OR (@isStockItem = 1 AND StockItem = 1))
		AND (@isForRent = 0 OR (@isForRent = 1 AND IsForRent = 1))
		AND (@type IS NULL OR @type = '' OR Type = @type)
		AND (@isfavorite = 0 OR (@isfavorite = 1 AND ProductFavorite.ProductId > 0))
		AND (@hasReplacement = 0 OR (@hasReplacement = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_HasReplacement.ProductId IS NOT NULL))
		AND (@isReplacement = 0 OR (@isReplacement = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_IsReplacement.ProductId IS NOT NULL))
		AND (@hasAlternatives = 0 OR (@hasAlternatives = 1 AND @AlternativeNumbersEnabled = 1 AND CTE_HasAlternatives.ProductId IS NOT NULL))
		AND (
			Number LIKE '%'+@search+'%'
			OR Name LIKE '%'+@search+'%'
			OR ShortName LIKE '%'+@search+'%'
			OR ProductGroupName LIKE '%'+@search+'%'
			OR ProductGroupNumber LIKE '%'+@search+'%'
			OR ProductCategoryName LIKE '%'+@search+'%'
			OR Type LIKE '%'+@search+'%'
			OR CostPrice LIKE '%'+@search+'%'
			OR SalesPrice LIKE '%'+@search+'%'
			OR GrosMargin LIKE '%'+@search+'%'
			OR Barcode LIKE '%'+@search+'%'
			OR CONVERT(VARCHAR(25), PriceValidFrom, 126) LIKE '%'+@search+'%'
			OR SupplierArticleNumber LIKE '%'+@search+'%'
			OR AlternativeProductNumber_1 LIKE '%'+@search+'%'
			OR AlternativeProductNumber_2 LIKE '%'+@search+'%'
			OR SupplierName LIKE '%'+@search+'%'
			OR SupplierPrice LIKE '%'+@search+'%'
			OR (@AlternativeNumbersEnabled = 1 AND CTE_AlternativeNumbersSearch.ProductId IS NOT NULL)
			)) As Records 
		
	EXEC sp_recompile P_GetProductPaginationTotalCount

END