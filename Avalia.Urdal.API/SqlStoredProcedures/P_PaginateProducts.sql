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
		(@status = 0 OR (@status = 1 AND IsActive = 1) OR (@status = 2 AND IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Group_Id))
		AND (@supplierId = 0 OR (@supplierId = Supplier_Id))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND IsPackage = 1) OR (@whatToShow = 2 AND IsPackage != 1))
		AND 
			(
			Number LIKE ''%''+@search+''%''
			OR [Name] LIKE ''%''+@search+''%''
			OR ProductGroupName LIKE ''%''+@search+''%''
			OR ProductGroupNumber LIKE ''%''+@search+''%''
			OR CostPrice LIKE ''%''+@search+''%''
			OR SalesPrice LIKE ''%''+@search+''%''
			OR GrosMargin LIKE ''%''+@search+''%''
			OR Barcode LIKE ''%''+@search+''%''
			OR SupplierArticleNumber LIKE ''%''+@search+''%''
			OR AlternativeProductNumber_1 LIKE ''%''+@search+''%''
			OR AlternativeProductNumber_2 LIKE ''%''+@search+''%''
			)
    '

	-- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
		SELECT *
			FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
			Select [ProductId] as Id
      ,Number
      ,[Name]
      ,[Type]
      ,[CostPrice]
      ,[SalesPrice]
      ,[Group_Id]
      ,[UnitId]
	  ,[TypeId]
	  ,[Supplier_Id]
      ,[Barcode]
      ,[IsActive]
      ,[VATId]
      ,[SalesAccountId]
      ,[GrosMargin]
      ,[PriceValidFrom]
      ,[IsPackage]
	  ,SalesPriceIncVat,
	  ProductGroupName,
	  ProductGroupNumber,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  SupplierName,
	  SupplierArticleNumber,
	  SupplierPrice,
	  ProductSupplierId,
	  SalesAccountNumber,
	  SalesAccountName,
	  CostAccountId,
	  CostAccountNumber,
	  CostAccountName
	  FROM ProductPaginationView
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