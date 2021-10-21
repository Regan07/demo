GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[P_GetBuildingsForCustomerRelation]
	-- Add the parameters for the stored procedure here
	@search varchar(255),
	@customer_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	With Records AS(
	SELECT 
	Building.Id,
	Building.Short_Name,
	Building.Address,
	Building.City,
	Building.Zip,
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
	
	)

	Select
	Records.Id,
	Records.Short_Name,
	Records.Address,
	Records.City,
	Records.Zip,
	Records.IsAlreadyRelated,
	IIF(Records.IsAlreadyRelated = 1, @customer_id, null) as CustomerId
	FROM Records
	ORDER BY IsAlreadyRelated DESC
END