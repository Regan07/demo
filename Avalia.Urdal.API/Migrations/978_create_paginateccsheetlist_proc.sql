CREATE OR ALTER PROCEDURE [dbo].[P_PaginateCCSheetList]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@sortcolumn varchar(50),
	@order int,
	@search varchar(255),
	@statuses NVARCHAR(max),
	@warehouses NVARCHAR(max)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	CCSheet.Id,
	CCSheet.WarehouseId,
	CCSheet.Comments,
	CCSheet.[Status],
	CCSheet.HavingConflict,
	CCSheet.EditCount,
	CCSheet.CreatedOn,
	CCSheet.ModifiedOn,
	CCSheet.ModifiedBy,
	CCSheet.ProductGroupIds,
	CCSheet.IsQuickCount,
	CCSheet.LocationIds,
	CCSheet.GroupIds,
	CCSheet.IncludeReservedProducts,
	Warehouse.[Name] as WarehouseName,
	Modified.[Name] as ModifiedByName,
	(Select ROUND(SUM(IIF(CCSheetItem.CostPrice is null, 0, CCSheetItem.CostPrice) * CCSheetItem.OnStock), 2) from CCSheetItem Where CCSheetItem.CCSheetId = CCSheet.Id) as Total_Stock,
	(Select ROUND(SUM(IIF(CCSheetItem.CostPrice is null, 0, CCSheetItem.CostPrice) * IIF(CCSheetItem.Counted is null, 0, CCSheetItem.Counted)), 2) from CCSheetItem Where CCSheetItem.CCSheetId = CCSheet.Id) As Total_Counted,
	(
		CASE 
			WHEN CCSheet.IsQuickCount = 1 THEN 'quick'
			WHEN CCSheet.ProductGroupIds IS NOT NULL AND (SELECT COUNT(*) FROM OPENJSON(CCSheet.ProductGroupIds)) > 0 THEN 'per_product_group'
			WHEN ((CCSheet.LocationIds IS NOT NULL AND (SELECT COUNT(*) FROM OPENJSON(CCSheet.LocationIds)) > 0) OR (CCSheet.GroupIds IS NOT NULL AND (SELECT COUNT(*) FROM OPENJSON(CCSheet.GroupIds)) > 0)) THEN 'per_location'
			ELSE 'full'
		END
	) AS [Type]
	FROM CCSheet
	LEFT JOIN Warehouse ON Warehouse.Id =  CCSheet.WarehouseId
	LEFT JOIN [User] AS Modified On Modified.Id = CCSheet.ModifiedBy
	)

	SELECT 
		Records.Id,
		Records.WarehouseId,
		Records.Comments,
		Records.[Status],
		Records.HavingConflict,
		Records.EditCount,
		Records.CreatedOn,
		Records.ModifiedOn,
		Records.ModifiedBy,
		Records.ProductGroupIds,
		Records.IsQuickCount,
		Records.LocationIds,
		Records.GroupIds,
		Records.IncludeReservedProducts,
		Records.WarehouseName,
		Records.ModifiedByName,
		Records.Total_Stock,
		Records.Total_Counted,
		(Records.Total_Counted - Records.Total_Stock) As [Difference],
		Records.[Type],
		count(Records.Id) over() as Total
		FROM Records
		WHERE
		(@warehouses = '' OR (Records.WarehouseId IN (SELECT value FROM OPENJSON(@warehouses)))) -- warehouses filter
		AND
		(@statuses = '' OR (Records.Status IN (SELECT value FROM OPENJSON(@statuses)))) -- statuses filter
		AND
		(
			Comments LIKE '%'+@search+'%'
			OR [Status] LIKE '%'+@search+'%'
			OR (CreatedOn IS NOT NULL AND FORMAT(CreatedOn, 'dd.MM.yyyy') LIKE '%' + @search + '%')
			OR (ModifiedOn IS NOT NULL AND FORMAT(ModifiedOn, 'dd.MM.yyyy') LIKE '%' + @search + '%')
			OR ModifiedByName LIKE '%'+@search+'%'
			OR WarehouseName LIKE '%'+@search+'%'
			OR Total_Stock LIKE '%'+@search+'%'
			OR (Records.Total_Counted - Records.Total_Stock) LIKE '%'+@search+'%'
			OR Total_Counted LIKE '%'+@search+'%'
			OR [Type] LIKE '%'+@search+'%'
		)
		ORDER BY
		CASE WHEN @sortcolumn = 'comments' AND @order = 0 THEN Comments END ASC,
		CASE WHEN @sortcolumn = 'comments' AND @order = 1 THEN Comments END DESC,
		CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN [Status] END ASC,
		CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN [Status] END DESC,
		CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN [Type] END ASC,
		CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN [Type] END DESC,
		CASE WHEN @sortcolumn = 'editcount' AND @order = 0 THEN [EditCount] END ASC,
		CASE WHEN @sortcolumn = 'editcount' AND @order = 1 THEN [EditCount] END DESC,
		CASE WHEN @sortcolumn = 'warehousename' AND @order = 0 THEN [WarehouseName] END ASC,
		CASE WHEN @sortcolumn = 'warehousename' AND @order = 1 THEN [WarehouseName] END DESC,
		CASE WHEN @sortcolumn = 'modifiedbyName' AND @order = 0 THEN ModifiedByName END ASC,
		CASE WHEN @sortcolumn = 'modifiedbyName' AND @order = 1 THEN ModifiedByName END DESC,
		CASE WHEN @sortcolumn = 'total_stock' AND @order = 0 THEN Total_Stock END ASC,
		CASE WHEN @sortcolumn = 'total_stock' AND @order = 1 THEN Total_Stock END DESC,
		CASE WHEN @sortcolumn = 'total_counted' AND @order = 0 THEN Total_Counted END ASC,
		CASE WHEN @sortcolumn = 'total_counted' AND @order = 1 THEN Total_Counted END DESC,
		/* CASE WHEN @sortcolumn = 'difference' AND @order = 0 THEN [Difference] END ASC,
		CASE WHEN @sortcolumn = 'difference' AND @order = 1 THEN [Difference] END DESC, */
		CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
		CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC,
		CASE WHEN @sortcolumn = 'modifiedon' AND @order = 0 THEN ModifiedOn END ASC,  
		CASE WHEN @sortcolumn = 'modifiedon' AND @order = 1 THEN ModifiedOn END DESC
		offset @offset rows
		FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateCCSheetList
END
Go