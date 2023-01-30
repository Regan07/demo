ALTER PROCEDURE [dbo].[P_SearchForProductBySupplier]
	-- Add the parameters for the stored procedure here
	@supplierId int,
	@term varchar(255),
	@productId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT TOP(50) Product.Id,
	Number,
	Product.Name,
	UnitId,
	P_Unit.Name AS UnitName,
	Product.IsActive,
	Product.CostPrice,
	Product.SalesPrice,
	Product.OpenStructure,
	Product.Type,
	Product.BatchRequired,
	Product.Group_Id,
	Product.Equipment
	From [dbo].Product
	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	WHERE Product.Id IN (Select ProductSupplier.ProductId FROm ProductSupplier WHERE ProductSupplier.SupplierId = @supplierId) 
	AND Product.IsActive = 1 AND Product.Is_Rate = 0
	AND (@productId = 0 OR @productId = Product.Id)
	AND
	(
		Product.Number LIKE '%'+@term+'%'
		OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%'+@term+'%'
		OR Product.Name LIKE '%'+@term+'%'
	)
	ORDER BY Product.Number
END