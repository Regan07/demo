GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE P_GetBuildingsForCustomerRelation
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@customer_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	Building.Id,
	Building.Short_Name,
	Building.Address,
	Building.City,
	Building.Zip,
	@customer_id as CustomerId,
	IIF((select COUNT(*) from CustomerBuilding 
			where CustomerBuilding.Building_Id = Building.Id 
			AND CustomerBuilding.Customer_Id = @customer_id) > 0, 1, 0) AS IsAlreadyRelated
	FROM Building
	WHERE
	Id LIKE '%'+@search+'%'
    OR Short_Name LIKE '%'+@search+'%'
    OR Address LIKE '%'+@search+'%'
	OR City LIKE '%'+@search+'%'
	OR Zip LIKE '%'+@search+'%'
	ORDER BY IsAlreadyRelated DESC
END