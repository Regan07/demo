USE [Urdal]
GO
/****** Object:  StoredProcedure [dbo].[P_PaginateInternalEquipments]    Script Date: 11-08-2023 11:04:32 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[P_PaginateInternalEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @nextVisitFrom varchar(50),
    @nextVisitTo varchar(50),
    @plannedfilter int,
    @serviceagreement bit,
	@followupFrom varchar(50),
	@followupTo varchar(50),
	@typeId int,
	@fabricateId int,
	@modelId int,
	@status int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;
    -- Insert statements for procedure here
    WITH EquipmentRecords AS
    (
    SELECT
    InternalEquipment.Id,
    InternalEquipment.Number,
    InternalEquipment.Agreement_Number,
    InternalEquipment.Barcode,
    InternalEquipment.Serial_Number,
    InternalEquipment.Refrigerant_Volume,
    InternalEquipment.Warrenty_Due,
    InternalEquipment.Hours_Per_Visit,
    InternalEquipment.SharePoint_Id,
    InternalEquipment.SharePoint_Link,
    InternalEquipment.Checklist_Id,
    InternalEquipment.NextService,
    InternalEquipment.LastService,
    InternalEquipment.Machine,
    InternalEquipment.Comment,
    InternalEquipment.IsServiceAgreement,
    Refrigerant.Name as Refrigerant_Name,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
	EquipmentType.Name AS Type_Name,
    InternalEquipment.ServiceInterval,
	InternalEquipment.FollowUp,
	InternalEquipment.IsActive
    FROM InternalEquipment
    LEFT JOIN EquipmentFabricate ON InternalEquipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON InternalEquipment.Model_Id = EquipmentModel.Id
    LEFT JOIN Refrigerant ON InternalEquipment.Refrigerant_Id = Refrigerant.Id
	LEFT JOIN EquipmentType ON EquipmentType.Id = InternalEquipment.Type_Id
	WHERE (@typeId = 0 OR @typeId = InternalEquipment.Type_Id) -- type filter
	AND (@fabricateId = 0 OR @fabricateId = InternalEquipment.Fabricate_Id) -- fabricate filter
	AND (@modelId = 0 OR @modelId = InternalEquipment.Model_Id) -- model filter
	AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND InternalEquipment.IsServiceAgreement = 1))
	AND ((@status = -1) OR (@status = 1 AND InternalEquipment.IsActive = 1) OR (@status = 0 AND InternalEquipment.IsActive = 0))
    ),
    Records AS (
        Select
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Warrenty_Due,
        Hours_Per_Visit,
        Fabricate_Name,
        Model_Name,
		Type_Name,
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
		Comment,
        Refrigerant_Name,
        IsServiceAgreement,
		FollowUp,
		ServiceInterval,
		LastService,
		NextService
		--IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
		--			IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate > DATEADD(month, (12 / (select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)),
		--						   IIF(Next_Visit = CONVERT(DATETIME, '1950-01-01 00:00:00'), null, Next_Visit))) > 0, 0, 1)) AS UnplannedCount,
		--IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
		--    IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
		--        IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
		--        )) AS PlannedIn3MonthsCount
        FROM EquipmentRecords
    )
    SELECT
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Warrenty_Due,
        Hours_Per_Visit,
        Fabricate_Name,
        Model_Name,
		Type_Name,
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
        Comment,
        Refrigerant_Name,
        LastService,
		NextService,
		ServiceInterval,
        -- UnplannedCount,
        -- PlannedIn3MonthsCount,
        IsServiceAgreement,
		FollowUp,
        count(Id) over() as Total
    FROM Records
    WHERE
    ((@nextVisitFrom = '1950-01-01 00:00:00' AND  @nextVisitTo = '9999-01-01 00:00:00') OR (NextService >= CONVERT(DATETIME, @nextVisitFrom, 102) AND NextService <= CONVERT(DATETIME, @nextVisitTo, 102)))
	AND ((@followupFrom = '1950-01-01 00:00:00' AND @followupTo = '9999-01-01 00:00:00') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
    AND (
        Number LIKE '%'+@search+'%'
        OR Agreement_Number LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR Serial_Number LIKE '%'+@search+'%'
        OR Refrigerant_Volume LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), LastService, 126) LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), NextService, 126) LIKE '%'+@search+'%'
        OR Warrenty_Due LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
        OR Fabricate_Name LIKE '%'+@search+'%'
        OR Model_Name LIKE '%'+@search+'%'
        OR Type_Name LIKE '%'+@search+'%'
        OR Comment LIKE '%'+@search+'%'
        OR Machine LIKE '%'+@search+'%'
        OR Refrigerant_Name LIKE '%'+@search+'%'
        OR (Records.Id IN (Select EquipmentPart.EquipmentId FROM EquipmentPart WHERE EquipmentPart.SerialNumber LIKE '%'+@search+'%'))
        )
    --AND (
    --    @plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0
    --                          WHEN @plannedfilter = 1 THEN UnplannedCount
    --                          WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
    --                          END
    --)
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
	CASE WHEN @sortcolumn = 'followup' AND @order = 0 THEN FollowUp END ASC,
    CASE WHEN @sortcolumn = 'followup' AND @order = 1 THEN FollowUp END DESC,
	CASE WHEN @sortcolumn = 'comment' AND @order = 0 THEN Comment END ASC,
    CASE WHEN @sortcolumn = 'comment' AND @order = 1 THEN Comment END DESC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'type_name' AND @order = 0 THEN Type_Name END ASC,
    CASE WHEN @sortcolumn = 'type_name' AND @order = 1 THEN Type_Name END DESC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 0 THEN LastService END ASC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 1 THEN LastService END DESC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN NextService END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN NextService END DESC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateInternalEquipments
END