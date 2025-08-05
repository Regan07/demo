ALTER PROCEDURE [dbo].[P_PaginateBuildings]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@fromdate varchar(50),
    @tilldate varchar(50),
	@zipfrom int,
	@zipto int,
	@serviceintervalfrom int,
	@serviceintervalto int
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
		IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), Planned_Visit) AS Planned_VisitFilter,
		Building.Last_visit,
		Building.Visits_Qty_Year,
		Building.Comment,
		Building.SharePoint_Id,
		Building.ServiceInterval,
		--IIF((Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 'multiple', 
		--	(Select Customer.Name FROM Customer Where Customer.Id = 
		--			(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id))
		--			) AS Customer_Name,
		IIF( (Select COUNT(*) FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id) > 1, 0, 
			(Select TOP(1) CustomerBuilding.Customer_Id FROM CustomerBuilding Where CustomerBuilding.Building_Id = Building.Id)
					) AS CustomerId,
		GroupedFacility.ServiceContractCount,
		GroupedFacility.ServiceContractIds,
		IIF(GroupedFacility.ServiceContractCount = 1, (SELECT CONCAT_WS(' - ', Number, NULLIF(Name, NULL)) FROM ServiceContract WHERE Id = GroupedFacility.ServiceContractIds), '') AS ServiceContractName
		From Building
		LEFT JOIN (
			SELECT
				ServiceContract.FacilityId,
				COUNT(ServiceContract.FacilityId) AS ServiceContractCount,
				STRING_AGG(ServiceContract.Id, ',') AS ServiceContractIds
			FROM ServiceContract
			GROUP BY ServiceContract.FacilityId
			HAVING COUNT(ServiceContract.FacilityId) > 0
		) AS GroupedFacility ON GroupedFacility.FacilityId = [Building].Id
	)
	Select
	Records.Id,
	Short_Name,
	Records.Address,
	Records.City,
	Zip,
	Hours_Per_Visit,
	Planned_Visit,
	Last_visit,
	Visits_Qty_Year,
	Customer.Name AS Customer_Name,
	Customer.Phone AS Customer_Phone,
	Comment,
	Records.SharePoint_Id,
	ServiceInterval,
	CustomerId,
	ServiceContractCount,
	ServiceContractIds,
	ServiceContractName,
	count(Records.Id) over() as Total
	FROM Records
	LEFT JOIN Customer ON Customer.Id = Records.CustomerId
	WHERE
	Planned_VisitFilter >= CONVERT(DATETIME, @fromdate, 102) AND Planned_VisitFilter <= CONVERT(DATETIME, @tilldate, 102)
	AND ((@zipfrom = 0 AND @zipto = 0) OR 
			(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Zip as int) >= @zipfrom AND TRY_CAST(Zip as int) <= @zipto) OR
			(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Zip as int) >= @zipfrom) OR
			(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Zip as int) <= @zipto))
	AND ((@serviceintervalfrom = 0 AND @serviceintervalto = 0) OR 
			(@serviceintervalfrom > 0 AND @serviceintervalto > 0 AND ServiceInterval >= @serviceintervalfrom AND ServiceInterval <= @serviceintervalto) OR
			(@serviceintervalfrom > 0 AND @serviceintervalto = 0 AND ServiceInterval >= @serviceintervalfrom) OR
			(@serviceintervalfrom = 0 AND @serviceintervalto > 0 AND ServiceInterval <= @serviceintervalto))
	AND
        (
        Short_Name LIKE '%'+@search+'%'
        OR Records.Address LIKE '%'+@search+'%'
        OR Records.City LIKE '%'+@search+'%'
		OR Zip LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Visits_Qty_Year LIKE '%'+@search+'%'
		OR Comment LIKE '%'+@search+'%'
        OR Customer.Name LIKE '%'+@search+'%'
        OR Customer.Phone LIKE '%'+@search+'%')
    ORDER BY
    CASE WHEN @sortcolumn = 'short_name' AND @order = 0 THEN Short_Name END ASC,
    CASE WHEN @sortcolumn = 'short_name' AND @order = 1 THEN Short_Name END DESC,
    CASE WHEN @sortcolumn = 'address' AND @order = 0 THEN Records.Address END ASC,
    CASE WHEN @sortcolumn = 'address' AND @order = 1 THEN Records.Address END DESC,
    CASE WHEN @sortcolumn = 'city' AND @order = 0 THEN Records.City END ASC,
    CASE WHEN @sortcolumn = 'city' AND @order = 1 THEN Records.City END DESC,
	CASE WHEN @sortcolumn = 'zip' AND @order = 0 THEN Zip END ASC,
    CASE WHEN @sortcolumn = 'zip' AND @order = 1 THEN Zip END DESC,
	CASE WHEN @sortcolumn = 'serviceinterval' AND @order = 0 THEN ServiceInterval END ASC,
    CASE WHEN @sortcolumn = 'serviceinterval' AND @order = 1 THEN ServiceInterval END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 0 THEN Visits_Qty_Year END ASC,
    CASE WHEN @sortcolumn = 'visits_qty_year' AND @order = 1 THEN Visits_Qty_Year END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer.Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer.Name END DESC,
	CASE WHEN @sortcolumn = 'customer_phone' AND @order = 0 THEN Customer.Phone END ASC,
    CASE WHEN @sortcolumn = 'customer_phone' AND @order = 1 THEN Customer.Phone END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'last_visit' AND @order = 0 THEN Last_visit END ASC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 1 THEN Last_visit END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

	EXEC sp_recompile P_PaginateBuildings
END