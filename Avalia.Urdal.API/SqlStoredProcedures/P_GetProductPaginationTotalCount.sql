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
	@isfavorite int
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
		  LEFT JOIN ProductFavorite ON ProductFavorite.ProductId = Product.Id
		WHERE
		(@status = 0 OR (@status = 1 AND Product.IsActive = 1) OR (@status = 2 AND Product.IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Product.Group_Id))
		AND (@supplierId = 0 OR (@supplierId = (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND Product.IsPackage = 1) OR (@whatToShow = 2 AND Product.IsPackage != 1))
		AND (@isfavorite = 0 OR (@isfavorite = 1 AND ProductFavorite.ProductId > 0))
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