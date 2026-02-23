CREATE OR ALTER PROCEDURE [dbo].[P_PaginateProductsSimplified]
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
		AND (@isForRent = 0 OR (@isForRent = 1 AND Product.InventoryItem = 1))
		AND (@type IS NULL OR @type = '''' OR Product.Type = @type)
		AND 
			(
			[Product].Number LIKE ''%''+@search+''%''
			OR [Product].Name LIKE ''%''+@search+''%''
			)
    '

	-- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
		SELECT *
			FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
			Select [Product].Id
      ,[Product].Number
      ,[Product].Name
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
	  ProductFavorite.ProductId as IsFavorite,
	  '''' as AlternativeProductNumber_1,
	  '''' as AlternativeProductNumber_2,
	  '''' as SupplierName,
	  '''' as SupplierArticleNumber,
	  0 as SupplierPrice,
	  0 as ProductSupplierId,
	  0 as SalesAccountNumber,
	  '''' as SalesAccountName,
	  0 as CostAccountId,
	  0 as CostAccountNumber,
	  '''' as CostAccountName
	  FROM Product
	  LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = Product.Id  AND ProductFavorite.UserId = @userid
	  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id AND ProductGroup.IsActive = 1
	  LEFT JOIN ProductCategory on ProductCategory.Id = Product.CategoryId
			' + @CommonSearchQuery + '
			   -- Add additional fields as needed
		) AS ProductsWithRowNumbers) AS ProductsWithRowNumbers_2
		WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	'

    SET @SqlQuery = @SqlQuery + '; '
	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @groupId INT, @whatToShow INT, @supplierId INT, @isMainSupplier INT, @status INT, @isfavorite INT, @userid INT, @isStockItem INT, @isForRent INT, @type NVARCHAR(255), @categoryId INT',
									@offset, @limit, @search, @SortColumn, @sortOrder, @groupId, @whatToShow, @supplierId, @isMainSupplier, @status, @isfavorite, @userid, @isStockItem, @isForRent, @type, @categoryId

	EXEC sp_recompile P_PaginateProducts
END