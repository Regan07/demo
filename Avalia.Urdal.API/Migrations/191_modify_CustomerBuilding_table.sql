Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsMainContact'
          AND Object_ID = Object_ID(N'CustomerBuilding'))
BEGIN
Alter table [CustomerBuilding]
Add
	IsMainContact bit;
END

Go
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
Alter PROCEDURE [dbo].[P_PaginateBuildings]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS(
	SELECT 
	Building.Id,
	Building.Short_Name,
	Building.Address,
	Building.City,
	Building.Zip,
	Building.Hours_Per_Visit,
	Building.Planned_Visit,
	Building.Last_visit,
	Building.Visits_Qty_Year,
	Building.Comment,
	IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 'multiple', 
		(Select Customer.Name FROM Customer Where Customer.Id = 
				(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id))
				) AS Customer_Name,
	IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 0, 
		(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id)
				) AS CustomerId
	From Building
	)
	Select
	Id,
	Short_Name,
	Address,
	City,
	Zip,
	Hours_Per_Visit,
	Planned_Visit,
	Last_visit,
	Visits_Qty_Year,
	Customer_Name,
	Comment,
	CustomerId
	FROM Records
	WHERE
        (
        Short_Name LIKE '%'+@search+'%'
        OR Address LIKE '%'+@search+'%'
        OR City LIKE '%'+@search+'%'
		OR Zip LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Visits_Qty_Year LIKE '%'+@search+'%'
        OR Customer_Name LIKE '%'+@search+'%'
        )
    ORDER BY
    CASE WHEN @sortcolumn = 'short_name' AND @order = 0 THEN Short_Name END ASC,
    CASE WHEN @sortcolumn = 'short_name' AND @order = 1 THEN Short_Name END DESC,
    CASE WHEN @sortcolumn = 'address' AND @order = 0 THEN Address END ASC,
    CASE WHEN @sortcolumn = 'address' AND @order = 1 THEN Address END DESC,
    CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN City END ASC,
    CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN City END DESC,
	CASE WHEN @sortcolumn = 'zip' AND @order = 0 THEN Zip END ASC,
    CASE WHEN @sortcolumn = 'zip' AND @order = 1 THEN Zip END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 0 THEN Visits_Qty_Year END ASC,
    CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 1 THEN Visits_Qty_Year END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END
