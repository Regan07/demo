CREATE OR ALTER PROCEDURE [dbo].[P_PaginateProducts]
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
	@categoryId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @SqlQuery NVARCHAR(MAX);
    DECLARE @CountQuery NVARCHAR(MAX);
    DECLARE @CommonSearchQuery NVARCHAR(MAX);

	-- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    WHERE
		(@status = 0 OR (@status = 1 AND Product.IsActive = 1) OR (@status = 2 AND Product.IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Product.Group_Id))
		AND (@categoryId = 0 OR (@categoryId = Product.CategoryId))
		AND (@isfavorite = 0 OR (@isfavorite = 1 AND ProductFavorite.ProductId > 0))
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND Product.IsPackage = 1) OR (@whatToShow = 2 AND Product.IsPackage != 1))
		AND (@isStockItem = 0 OR (@isStockItem = 1 AND Product.StockItem = 1))
		AND (@isForRent = 0 OR (@isForRent = 1 AND Product.IsForRent = 1))
		AND (@type IS NULL OR @type = '''' OR Product.Type = @type)
		AND 
			(
			[Product].Number LIKE ''%''+@search+''%''
			OR [Product].Name LIKE ''%''+@search+''%''
			OR ShortName LIKE ''%''+@search+''%''
			OR ProductGroup.Name LIKE ''%''+@search+''%''
			OR ProductGroup.Number LIKE ''%''+@search+''%''
			OR ProductCategory.Name LIKE ''%''+@search+''%''
			OR Type LIKE ''%''+@search+''%''
			OR CostPrice LIKE ''%''+@search+''%''
			OR SalesPrice LIKE ''%''+@search+''%''
			OR GrosMargin LIKE ''%''+@search+''%''
			OR Barcode LIKE ''%''+@search+''%''
			OR CONVERT(VARCHAR(25), [Product].PriceValidFrom, 126) LIKE ''%''+@search+''%''
			OR ArticleNumber LIKE ''%''+@search+''%''
			OR AlternativeProductNumber_1 LIKE ''%''+@search+''%''
			OR AlternativeProductNumber_2 LIKE ''%''+@search+''%''
			OR [Product].Name LIKE ''%''+@search+''%''
			OR SupplierPrice LIKE ''%''+@search+''%''
			)
    '

	-- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
		SELECT *
			FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
			Select [Product].Id
      ,[Product].Number
      ,[Product].Name
	  ,[Product].Description
      ,[ShortName]
      ,[Type]
      ,[Group_Id]
      ,[CategoryId]
      ,[Product].[UnitId]
      ,[Product].IsActive
      ,[StockItem]
      ,[InventoryItem]
      ,[CertificateRequired]
      ,[HS]
      ,[COO]
      ,[CostPrice]
      ,[GrosMargin]
      ,[SalesPrice]
      ,[PriceValidFrom]
      ,[Product].VATId
      ,[SalesAccountId]
      ,[Available]
      ,[MinStock]
      ,[OrderQty]
      ,[Length]
      ,[Width]
      ,[Thickness]
      ,[Weight]
      ,[Radius]
      ,[Area]
      ,[MinLength]
      ,[MinWidth]
      ,[MinThickness]
      ,[MaxLength]
      ,[MaxWidth]
      ,[MaxThickness]
	  ,[SalesPriceIncVat]
      ,[IsPackage]
      ,[Image]
      ,[Product].[SharePoint_Link]
      ,[Product].[SharePoint_Id]
      ,[BatchRequired],
      [Barcode],
	  ProductGroup.Name as ProductGroupName,
	  ProductGroup.Number as ProductGroupNumber,
	  ProductCategory.Name as ProductCategoryName,
	  ProductUnit.Name as SaleUnitName,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  Supplier.Name as SupplierName,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.SupplierPrice,
	  ProductSupplier.Id as ProductSupplierId,
	  SalesAccount.AccountNumber as SalesAccountNumber,
	  SalesAccount.Name as SalesAccountName,
	  Product.CostAccountId,
	  CostAccount.AccountNumber as CostAccountNumber,
	  CostAccount.Name as CostAccountName,
	  ProductFavorite.ProductId as IsFavorite
	  FROM Product
	  LEFT JOIN SalesAccount on SalesAccount.Id = Product.SalesAccountId
	  LEFT JOIN CostAccount on CostAccount.Id = Product.CostAccountId
	  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id AND ProductGroup.IsActive = 1
	  LEFT JOIN ProductCategory on ProductCategory.Id = Product.CategoryId
	  LEFT JOIN ProductUnit ON ProductUnit.Id = ((Select TOP(1) UnitMatrix.UnitId FROM UnitMatrix WHERE UnitMatrix.ProductId = Product.Id AND UnitMatrix.IsSaleUnit = 1))
	  LEFT JOIN ProductSupplier ON ProductSupplier.Id = ((Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc))
	  LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
	  LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = Product.Id
			' + @CommonSearchQuery + '
			   -- Add additional fields as needed
		) AS ProductsWithRowNumbers) AS ProductsWithRowNumbers_2
		WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	'

    SET @SqlQuery = @SqlQuery + '; '
	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @groupId INT, @whatToShow INT, @supplierId INT, @isMainSupplier INT, @status INT, @isfavorite INT, @isStockItem INT, @isForRent INT, @type NVARCHAR(255), @categoryId INT',
									@offset, @limit, @search, @SortColumn, @sortOrder, @groupId, @whatToShow, @supplierId, @isMainSupplier, @status, @isfavorite, @isStockItem, @isForRent, @type, @categoryId

	EXEC sp_recompile P_PaginateProducts
END