ALTER TABLE Product
ALTER COLUMN ShortName varchar(255);

GO

ALTER TABLE Product
ALTER COLUMN Number varchar(255);

GO

ALTER TABLE [ProductSupplier]
ALTER COLUMN ArticleNumber varchar(255);

GO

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
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	WITH Records AS (
	Select [Product].Id
      ,[Product].Number
      ,[Product].Name
      ,[ShortName]
      ,[Type]
      ,[Group_Id]
      ,[UnitId]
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
      ,[SharePoint_Link]
      ,[SharePoint_Id]
      ,[BatchRequired],
      [Barcode],
	  ProductGroup.Name as ProductGroupName,
	  ProductGroup.Number as ProductGroupNumber,
	  (Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id Order By ProductSupplier.IsMain desc) as ProductSupplierId,
	  IIF(@status = 0, @status, IIF(Product.IsActive = 1, 1, 2)) AS StatusFilter,
	  IIF(@groupId = 0, @groupId, Product.Group_Id) AS ProductGroupFilter,
	  IIF(@whatToShow = 0, @whatToShow, 
		IIF(@whatToShow = 1, 
			IIF(Product.IsPackage = 1, @whatToShow, 0), 
				IIF(@whatToShow = 2, IIF(Product.IsPackage is null OR Product.IsPackage = 0, @whatToShow, 0), 0) 
				)
			) AS IsPackageFilter,
	  IIF(@supplierId = 0, @supplierId, (Select TOP(1) ProductSupplier.SupplierId FROM ProductSupplier WHERE ProductSupplier.ProductId = Product.Id AND ProductSupplier.SupplierId = @supplierId AND ProductSupplier.IsMain = @isMainSupplier)) AS SupplierFilter
	  FROM Product
	  LEFT JOIN ProductGroup on ProductGroup.Id = Product.Group_Id
	)

	Select 
	Records.Id
      ,Number
      ,Records.Name
      ,[ShortName]
      ,[Type]
      ,[Group_Id]
      ,Records.UnitId
      ,Records.IsActive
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
      ,Records.[SharePoint_Link]
      ,Records.[SharePoint_Id]
      ,[BatchRequired]
      ,[Barcode],
	  ProductGroupName,
	  ProductGroupNumber,
	  AlternativeProductNumber_1,
	  AlternativeProductNumber_2,
	  Supplier.Name as SupplierName,
	  ProductSupplier.ArticleNumber as SupplierArticleNumber,
	  ProductSupplier.SupplierPrice,
      count(Records.Id) over() as Total
	FROM Records
	LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
	LEFT JOIN Customer as Supplier ON ProductSupplier.SupplierId = Supplier.Id
	WHERE
	ProductGroupFilter = @groupId
	AND IsPackageFilter = @whatToShow
	AND SupplierFilter = @supplierId
	AND StatusFilter = @status
	AND 
		(
		Number LIKE '%'+@search+'%'
		OR Records.Name LIKE '%'+@search+'%'
		OR ShortName LIKE '%'+@search+'%'
		OR ProductGroupName LIKE '%'+@search+'%'
		OR ProductGroupNumber LIKE '%'+@search+'%'
		OR Type LIKE '%'+@search+'%'
		OR CostPrice LIKE '%'+@search+'%'
		OR SalesPrice LIKE '%'+@search+'%'
		OR GrosMargin LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Records.PriceValidFrom, 126) LIKE '%'+@search+'%'
		OR ProductSupplier.ArticleNumber LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_1 LIKE '%'+@search+'%'
		OR ProductSupplier.AlternativeProductNumber_2 LIKE '%'+@search+'%'
		OR Supplier.Name LIKE '%'+@search+'%'
		OR ProductSupplier.SupplierPrice LIKE '%'+@search+'%'
		)
	ORDER BY 
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Records.Name END ASC,
	CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Records.Name END DESC,
	CASE WHEN @sortcolumn = 'productgroupname' AND @order = 0 THEN ProductGroupName END ASC,
	CASE WHEN @sortcolumn = 'productgroupname' AND @order = 1 THEN ProductGroupName END DESC,  
	CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,    
	CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
	CASE WHEN @sortcolumn = 'costprice' AND @order = 0 THEN CostPrice END ASC,
	CASE WHEN @sortcolumn = 'costprice' AND @order = 1 THEN CostPrice END DESC,
	CASE WHEN @sortcolumn = 'grosmargin' AND @order = 0 THEN GrosMargin END ASC,
	CASE WHEN @sortcolumn = 'grosmargin' AND @order = 1 THEN GrosMargin END DESC,
	CASE WHEN @sortcolumn = 'salesprice' AND @order = 0 THEN SalesPrice END ASC,
	CASE WHEN @sortcolumn = 'salesprice' AND @order = 1 THEN SalesPrice END DESC,
	CASE WHEN @sortcolumn = 'pricevalidfrom' AND @order = 0 THEN PriceValidFrom END ASC,
	CASE WHEN @sortcolumn = 'pricevalidfrom' AND @order = 1 THEN PriceValidFrom END DESC,
	CASE WHEN @sortcolumn = 'vatid' AND @order = 0 THEN VATId END ASC,
	CASE WHEN @sortcolumn = 'vatid' AND @order = 1 THEN VATId END DESC,
	CASE WHEN @sortcolumn = 'salespriceincvat' AND @order = 0 THEN SalesPriceIncVat END ASC,
	CASE WHEN @sortcolumn = 'salespriceincvat' AND @order = 1 THEN SalesPriceIncVat END DESC,
	CASE WHEN @sortcolumn = 'suppliername' AND @order = 0 THEN Supplier.Name END ASC,
	CASE WHEN @sortcolumn = 'suppliername' AND @order = 1 THEN Supplier.Name END DESC,
	CASE WHEN @sortcolumn = 'alternativeproductnumber_1' AND @order = 0 THEN AlternativeProductNumber_1 END ASC,
	CASE WHEN @sortcolumn = 'alternativeproductnumber_1' AND @order = 1 THEN AlternativeProductNumber_1 END DESC,
	CASE WHEN @sortcolumn = 'alternativeproductnumber_2' AND @order = 0 THEN AlternativeProductNumber_2 END ASC,
	CASE WHEN @sortcolumn = 'alternativeproductnumber_2' AND @order = 1 THEN AlternativeProductNumber_2 END DESC,
	CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 0 THEN ProductSupplier.ArticleNumber END ASC,
	CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 1 THEN ProductSupplier.ArticleNumber END DESC,
	CASE WHEN @sortcolumn = 'supplierprice' AND @order = 0 THEN ProductSupplier.SupplierPrice END ASC,
	CASE WHEN @sortcolumn = 'supplierprice' AND @order = 1 THEN ProductSupplier.SupplierPrice END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END