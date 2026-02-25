CREATE OR ALTER PROCEDURE [dbo].[P_PaginateCCSheetItems]
	-- Add the parameters for the stored procedure here
	@ccsheet_id int,
	@location_id int,
	@get_only_mismatching bit,
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	CCSheetItem.Id,
	CCSheetItem.BatchNumber,
	CCSheetItem.CCSheetId,
	CCSheetItem.Counted,
	CCSheetItem.LocationId,
	CCSheetItem.OnStock,
	CCSheetItem.ProductId,
	CCSheetItem.SalesPrice,
	CCSheetItem.CostPrice,
	CCSheetItem.Updated_On,
	Product.Number as ProductNumber,
	Product.Name as ProductName,
	Product.BatchRequired as ProductHasBatch,
	ProductUnit.Name as ProductUnit,
	WarehouseLocation.Name as LocationName,
	CASE 
        WHEN EXISTS (
            SELECT 1 
            FROM ProductWarehouseLocation 
            WHERE 
                ProductId = CCSheetItem.ProductId AND 
                WarehouseId = CCSheet.WarehouseId AND 
                LocationId = CCSheetItem.LocationId
        ) THEN CAST(1 AS BIT)
        ELSE CAST(0 AS BIT)
    END AS IsSameAsDefaultLocation,
	CASE 
		WHEN EXISTS (
			SELECT 1 
			FROM Stock 
			WHERE 
				Stock.OnStock > 0 AND
				Stock.ProductId = CCSheetItem.ProductId AND 
				Stock.WarehouseId = CCSheet.WarehouseId AND 
				Stock.LocationId <> CCSheetItem.LocationId
		) THEN CAST(1 AS BIT)
		ELSE CAST(0 AS BIT)
	END AS IsStockExistsInOtherLocation,
	DefaultPWL.DefaultLocationName as ProductDefaultLocation,
	(Select TOP(1) ProductSupplier.Id FROM ProductSupplier WHERE ProductSupplier.ProductId = CCSheetItem.ProductId Order By ProductSupplier.IsMain desc) as ProductSupplierId,
	IIF(@get_only_mismatching = 1, IIF(CCSheetItem.OnStock - CCSheetItem.Counted = 0, 0, 1), 0) AS CountedFilter
	FROM CCSheetItem
	LEFT JOIN Product ON CCSheetItem.ProductId = Product.Id
	LEFT JOIN CCSheet ON CCSheet.Id = CCSheetItem.CCSheetId
	LEFT JOIN ProductUnit On ProductUnit.Id = Product.UnitId
	LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = CCSheetItem.LocationId
	OUTER APPLY (
		SELECT TOP 1 DefaultLocation.Name as DefaultLocationName
			FROM ProductWarehouseLocation 
			LEFT JOIN WarehouseLocation DefaultLocation ON DefaultLocation.Id = ProductWarehouseLocation.LocationId
			WHERE 
				ProductWarehouseLocation.ProductId = CCSheetItem.ProductId AND
				ProductWarehouseLocation.WarehouseId = CCSheet.WarehouseId
		) AS DefaultPWL
	WHERE CCSheetItem.CCSheetId = @ccsheet_id 
	AND ( @location_id = 0 or CCSheetItem.LocationId = @location_id) 
	)

	SELECT *,
	(OnStock 
		- 
		COALESCE((SELECT SUM(OrderOverview.Qty)
	FROM OrderOverview 
	WHERE	OrderOverview.Product_Id = FinalRecords.ProductId AND OrderOverview.LocationId = FinalRecords.LocationId AND
				(OrderOverview.BatchNumber IS NULL OR CHARINDEX('"' + FinalRecords.BatchNumber + '"', OrderOverview.BatchNumber) > 0)
				AND
				(
					(OrderOverview.Invoice_Id IS NULL OR OrderOverview.Invoice_Id = 0) OR
					(OrderOverview.Invoice_Id IS NOT NULL AND OrderOverview.Invoice_Id IN (Select Invoice.Id FROM Invoice where Invoice.Type = 1 -- 1 => invoice type
																														AND Invoice.Status = 'draft'))
				)
				AND
				(
					(OrderOverview.IsPackedAndStockAdjusted IS NULL OR OrderOverview.IsPackedAndStockAdjusted = 0)
				)
			AND (
					OrderOverview.Order_Id IN (Select [Order].Id FROM [Order] WHERE [Order].Status NOT IN (Select OrderStatusList.Id FROM OrderStatusList Where OrderStatusList.IsClosed = 1 OR OrderStatusList.Release_Reserved_Stock = 1))
				)), 0
		)) as Available
	FROM (
		SELECT 
		Records.Id,
		Records.BatchNumber,
		Records.CCSheetId,
		Records.Counted,
		Records.LocationId,
		Records.OnStock,
		Records.ProductId,
		Records.SalesPrice,
		Records.CostPrice,
		Records.ProductNumber,
		Records.ProductName,
		Records.ProductHasBatch,
		Records.ProductUnit,
		Records.LocationName,
		Records.IsSameAsDefaultLocation,
		Records.IsStockExistsInOtherLocation,
		Records.ProductDefaultLocation,
		Records.Updated_On,
		ProductSupplier.AlternativeProductNumber_1,
		ProductSupplier.AlternativeProductNumber_2,
		ProductSupplier.ArticleNumber as SupplierArticleNumber,
		count(Records.Id) over() as Total
		FROM Records
		LEFT JOIN ProductSupplier ON ProductSupplier.Id = Records.ProductSupplierId
		WHERE
		@get_only_mismatching = Records.CountedFilter
		AND
		(
			BatchNumber LIKE '%'+@search+'%'
			OR LocationName LIKE '%'+@search+'%'
			OR Counted LIKE '%'+@search+'%'
			OR OnStock LIKE '%'+@search+'%'
			OR SalesPrice LIKE '%'+@search+'%'
			OR CostPrice LIKE '%'+@search+'%'
			OR ProductNumber LIKE '%'+@search+'%'
			OR ArticleNumber LIKE '%'+@search+'%'
			OR AlternativeProductNumber_1 LIKE '%'+@search+'%'
			OR AlternativeProductNumber_2 LIKE '%'+@search+'%'
			OR ProductName LIKE '%'+@search+'%'
			OR ProductUnit LIKE '%'+@search+'%'
		)
		ORDER BY
		CASE WHEN @sortcolumn = 'productname' AND @order = 0 THEN ProductName END ASC,
		CASE WHEN @sortcolumn = 'productname' AND @order = 1 THEN ProductName END DESC,
		CASE WHEN @sortcolumn = 'batchnumber' AND @order = 0 THEN BatchNumber END ASC,
		CASE WHEN @sortcolumn = 'batchnumber' AND @order = 1 THEN BatchNumber END DESC,
		CASE WHEN @sortcolumn = 'counted' AND @order = 0 THEN Counted END ASC,
		CASE WHEN @sortcolumn = 'counted' AND @order = 1 THEN Counted END DESC,
		CASE WHEN @sortcolumn = 'onstock' AND @order = 0 THEN OnStock END ASC,
		CASE WHEN @sortcolumn = 'onstock' AND @order = 1 THEN OnStock END DESC,
		CASE WHEN @sortcolumn = 'costprice' AND @order = 0 THEN CostPrice END ASC,
		CASE WHEN @sortcolumn = 'costprice' AND @order = 1 THEN CostPrice END DESC,
		CASE WHEN @sortcolumn = 'productnumber' AND @order = 0 THEN ProductNumber END ASC,
		CASE WHEN @sortcolumn = 'productnumber' AND @order = 1 THEN ProductNumber END DESC,
		CASE WHEN @sortcolumn = 'productunit' AND @order = 0 THEN ProductUnit END ASC,
		CASE WHEN @sortcolumn = 'productunit' AND @order = 1 THEN ProductUnit END DESC,
		CASE WHEN @sortcolumn = 'locationname' AND @order = 0 THEN IIF(CASE When ISNUMERIC(LocationName) = 1 then 1 ELSE 2 END = 1, LocationName, LocationName) END ASC,
		CASE WHEN @sortcolumn = 'locationname' AND @order = 1 THEN IIF(CASE When ISNUMERIC(LocationName) = 1 then 1 ELSE 2 END = 1, LocationName, LocationName) END DESC,
		CASE WHEN @sortcolumn = 'updated_on' AND @order = 0 THEN Updated_On END ASC,
		CASE WHEN @sortcolumn = 'updated_on' AND @order = 1 THEN Updated_On END DESC,
		CASE WHEN @sortcolumn = 'alternativeproductnumber_1' AND @order = 0 THEN AlternativeProductNumber_1 END ASC,
		CASE WHEN @sortcolumn = 'alternativeproductnumber_1' AND @order = 1 THEN AlternativeProductNumber_1 END DESC,
		CASE WHEN @sortcolumn = 'alternativeproductnumber_2' AND @order = 0 THEN AlternativeProductNumber_2 END ASC,
		CASE WHEN @sortcolumn = 'alternativeproductnumber_2' AND @order = 1 THEN AlternativeProductNumber_2 END DESC,
		CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 0 THEN ArticleNumber END ASC, ProductNumber,
		CASE WHEN @sortcolumn = 'supplierarticlenumber' AND @order = 1 THEN ArticleNumber END DESC
		offset @offset rows
		FETCH NEXT @limit rows only
	) as FinalRecords
	order by IIF(@sortcolumn = 'updated_on', Updated_On, NULL) desc

EXEC sp_recompile P_PaginateCCSheetItems
END