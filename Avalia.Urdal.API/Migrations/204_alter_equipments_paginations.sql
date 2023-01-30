GO
-- =============================================  
ALTER PROCEDURE [dbo].[P_PaginateEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@fromdate varchar(50),
    @tilldate varchar(50),
	@buildingid int,
	@plannedfilter int,
	@serviceagreement bit
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    -- Insert statements for procedure here
    WITH EquipmentRecords AS
    (
    SELECT 
    Equipment.Id,
    Equipment.Number,
    Equipment.Agreement_Number,
    Equipment.Barcode,
    Equipment.Serial_Number,
    Equipment.Refrigerant_Volume,
    Equipment.Install_Date,
    Equipment.Warrenty_Due,
    Equipment.Hours_Per_Visit,
    Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
	Equipment.IsServiceAgreement,
	Refrigerant.Name as Refrigerant_Name,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] 
		Where [Order].StartDate < CONVERT(DATETIME, IIF(@fromdate = '1950-01-01 00:00:00', GetDate(), @fromdate), 102) 
				AND  [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id) 
						Order By [Order].StartDate desc) AS Planned_Visit, /*last visit*/
	(Select TOP(1) DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) FROM [Order] 
			Where DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) >= CONVERT(DATETIME, IIF(@fromdate = '1950-01-01 00:00:00', GetDate(), @fromdate), 102) 
					/* AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5 * as Kent said dont consider the status for filer here */
					AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
					Order By [Order].StartDate asc)  AS Next_Visit,
	IIF(@buildingid = 0, @buildingid, Equipment.Building_Id) AS BuildingFilter
	FROM Equipment
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id
	),
	Records AS (
		Select
		Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        Hours_Per_Visit,
        Building_Name,
        Building_Id,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
		Checklist_Id,
		Machine,
		Refrigerant_Name,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		IsServiceAgreement,
		IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), Next_Visit) AS Planned_VisitFilter,
		Next_Visit,
		BuildingFilter,
	IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
			IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
										AND [Order].StartDate > DATEADD(month, (12/(select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, '1950-01-01 00:00:00'), null, Next_Visit)))
										> 0, 0, 1)) AS UnplannedCount,

    IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 
		IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
			IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
			)
			) AS PlannedIn3MonthsCount
		
		FROM EquipmentRecords
	
	)
	
    SELECT
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        Hours_Per_Visit,
        Building_Name,
        Building_Id,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
		Checklist_Id,
		Machine,
		Refrigerant_Name,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit,
		UnplannedCount,
		PlannedIn3MonthsCount,
		IsServiceAgreement,
		count(Id) over() as Total
    FROM Records
    WHERE
	Planned_VisitFilter >= CONVERT(DATETIME, @fromdate, 102) AND Planned_VisitFilter <= CONVERT(DATETIME, @tilldate, 102)
	AND
	BuildingFilter = @buildingid
	AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
	AND (
        Number LIKE '%'+@search+'%'
        OR Agreement_Number LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR Serial_Number LIKE '%'+@search+'%'
        OR Refrigerant_Volume LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
        OR Warrenty_Due LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
        OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
        OR Fabricate_Name LIKE '%'+@search+'%'
        OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
		OR Refrigerant_Name LIKE '%'+@search+'%'
		)
	AND (
		@plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0 
						      WHEN @plannedfilter = 1 THEN UnplannedCount
							  WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
		                      END
	)
    ORDER BY 
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END

GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[P_PaginateOrderEquipments]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@order_id int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	 Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) FROM [Order] 
	Where DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit
	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id)
	)
	SELECT
		Id,
		Number,
		Agreement_Number,
		Barcode,
		Serial_Number,
		Refrigerant_Volume,
		Install_Date,
		Warrenty_Due,
		Hours_Per_Visit,
		Building_Name,
		Building_Id,
		Fabricate_Name,
		Model_Name,
		SharePoint_Id,
    SharePoint_Link,
	Checklist_Id,
	Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit,
		Machine,
		count(Id) over() as Total
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
	ORDER BY 
	CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
	CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END


GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
ALTER PROCEDURE [dbo].[P_PaginateCustomerEquipments]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@customer_id int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	 Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
    Building_Id,
	Equipment.Customer_Id,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) FROM [Order] 
	Where DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit

	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Customer_Id =  @customer_id
	)
	SELECT
		Id,
		Number,
		Agreement_Number,
		Barcode,
		Serial_Number,
		Refrigerant_Volume,
		Install_Date,
		Warrenty_Due,
		Hours_Per_Visit,
		Building_Name,
		Building_Id,
		SharePoint_Id,
    SharePoint_Link,
		Fabricate_Name,
		Model_Name,
		Checklist_Id,
		Machine,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		Next_Visit,
		count(Id) over() as Total
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
	ORDER BY 
	CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
	CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END