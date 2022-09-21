ALTER PROCEDURE [dbo].[P_SearchForProduct]
	-- Add the parameters for the stored procedure here
	@id int,
	@term varchar(255),
	@productId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT Product.Id,
	Number,
	Product.Name,
	UnitId,
	P_Unit.Name AS UnitName,
	Product.IsActive,
	Product.CostPrice,
	Product.SalesPrice,
	Product.OpenStructure,
	Product.Type
	From [dbo].Product
	LEFT JOIN ProductUnit AS P_Unit ON Product.UnitId = P_Unit.Id
	WHERE Product.Id != @id AND Product.IsActive = 1
	AND (@productId = 0 OR @productId = Product.Id)
	AND
	(
		Product.Number LIKE '%'+@term+'%'
		OR CONCAT(Product.Number, ' ', Product.Name) LIKE '%'+@term+'%'
		OR Product.Name LIKE '%'+@term+'%'
	)
	ORDER BY Product.Number
END