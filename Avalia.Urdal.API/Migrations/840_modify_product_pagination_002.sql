ALTER PROCEDURE [dbo].[P_PaginateProducts]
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
    @sortOrder NVARCHAR(MAX)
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
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND Product.IsPackage = 1) OR (@whatToShow = 2 AND Product.IsPackage != 1))
		AND 
			(
			[Product].Number LIKE ''%''+@search+''%''
			OR [Product].Name LIKE ''%''+@search+''%''
			OR ShortName LIKE ''%''+@search+''%''
			OR ProductGroup.Name LIKE ''%''+@search+''%''
			OR ProductGroup.Number LIKE ''%''+@search+''%''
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
      ,[ShortName]
      ,[Type]
      ,[Group_Id]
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
      ,[VATId]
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
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  Supplier.Name as SupplierName,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.SupplierPrice,
	  ProductSupplier.Id as ProductSupplierId
	  FROM Product
	  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id AND ProductGroup.IsActive = 1
	  LEFT JOIN ProductSupplier ON ProductSupplier.Id = ((Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc))
	  LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
			' + @CommonSearchQuery + '
			   -- Add additional fields as needed
		) AS ProductsWithRowNumbers) AS ProductsWithRowNumbers_2
		WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	'

    SET @SqlQuery = @SqlQuery + '; '
	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @groupId INT, @whatToShow INT, @supplierId INT, @isMainSupplier INT, @status INT',
									@offset, @limit, @search, @SortColumn, @sortOrder, @groupId, @whatToShow, @supplierId, @isMainSupplier, @status

	EXEC sp_recompile P_PaginateProducts
END


GO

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
    @sortOrder NVARCHAR(MAX)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT Count(*) FROM (
		Select [Product].Id
		FROM Product
		  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id
		  LEFT JOIN ProductSupplier ON ProductSupplier.Id = ((Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc))
		  LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
		WHERE
		(@groupId = 0 OR (@groupId = Group_Id))
		AND (@status = 0 OR (@status = 1 AND [Product].IsActive = 1) OR (@status = 2 AND [Product].IsActive != 1))
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND IsPackage = 1) OR (@whatToShow = 2 AND IsPackage != 1))
		AND (
			[Product].Number LIKE '%'+@search+'%'
			OR [Product].Name LIKE '%'+@search+'%'
			OR ShortName LIKE '%'+@search+'%'
			OR ProductGroup.Name LIKE '%'+@search+'%'
			OR ProductGroup.Number LIKE '%'+@search+'%'
			OR Type LIKE '%'+@search+'%'
			OR CostPrice LIKE '%'+@search+'%'
			OR SalesPrice LIKE '%'+@search+'%'
			OR GrosMargin LIKE '%'+@search+'%'
			OR Barcode LIKE '%'+@search+'%'
			OR CONVERT(VARCHAR(25), [Product].PriceValidFrom, 126) LIKE '%'+@search+'%'
			OR ArticleNumber LIKE '%'+@search+'%'
			OR AlternativeProductNumber_1 LIKE '%'+@search+'%'
			OR AlternativeProductNumber_2 LIKE '%'+@search+'%'
			OR [Product].Name LIKE '%'+@search+'%'
			OR SupplierPrice LIKE '%'+@search+'%'
			)) As Records 
		
	EXEC sp_recompile P_GetProductPaginationTotalCount

END
GO