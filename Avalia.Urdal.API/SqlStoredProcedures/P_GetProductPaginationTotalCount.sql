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
		Select ProductPaginationView.ProductId
		FROM ProductPaginationView
		WHERE
		(@status = 0 OR (@status = 1 AND IsActive = 1) OR (@status = 2 AND IsActive != 1))
		AND (@groupId = 0 OR (@groupId = Group_Id))
		AND (@supplierId = 0 OR (@supplierId = Supplier_Id))
		AND (@whatToShow = 0 OR (@whatToShow = 1 AND IsPackage = 1) OR (@whatToShow = 2 AND IsPackage != 1))
		AND 
			(
			Number LIKE '%'+@search+'%'
			OR [Name] LIKE '%'+@search+'%'
			OR ProductGroupName LIKE '%'+@search+'%'
			OR ProductGroupNumber LIKE '%'+@search+'%'
			OR CostPrice LIKE '%'+@search+'%'
			OR SalesPrice LIKE '%'+@search+'%'
			OR GrosMargin LIKE '%'+@search+'%'
			OR Barcode LIKE '%'+@search+'%'
			OR SupplierArticleNumber LIKE '%'+@search+'%'
			OR AlternativeProductNumber_1 LIKE '%'+@search+'%'
			OR AlternativeProductNumber_2 LIKE '%'+@search+'%'
			)) As Records 
		
	EXEC sp_recompile P_GetProductPaginationTotalCount

END