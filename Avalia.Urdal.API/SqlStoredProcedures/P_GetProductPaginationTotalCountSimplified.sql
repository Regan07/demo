CREATE OR ALTER PROCEDURE [dbo].[P_GetProductPaginationTotalCountSimplified]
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

	SELECT Count(*) FROM (
		Select [Product].Id
		FROM Product
		  LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = Product.Id AND ProductFavorite.UserId = @userid
		  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id
		  LEFT JOIN ProductCategory on ProductCategory.Id = Product.CategoryId
		WHERE
		(@status = 0 OR (@status = 1 AND Product.IsActive = 1) OR (@status = 2 AND Product.IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Product.Group_Id))
		AND (@categoryId = 0 OR (@categoryId = Product.CategoryId))
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND Product.IsPackage = 1) OR (@whatToShow = 2 AND Product.IsPackage != 1))
		AND (@isStockItem = 0 OR (@isStockItem = 1 AND Product.StockItem = 1))
		AND (@isForRent = 0 OR (@isForRent = 1 AND Product.IsForRent = 1))
		AND (@type IS NULL OR @type = '' OR Product.Type = @type)
		AND (@isfavorite = 0 OR (@isfavorite = 1 AND ProductFavorite.ProductId > 0))
		AND (
			[Product].Number LIKE '%'+@search+'%'
			OR [Product].Name LIKE '%'+@search+'%'
			)) As Records 
		
	EXEC sp_recompile P_GetProductPaginationTotalCountSimplified

END