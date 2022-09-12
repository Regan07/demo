CREATE OR ALTER PROCEDURE [dbo].[P_PaginateInternalEquipments]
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
    @serviceagreement bit,
    @zipfrom int,
    @zipto int,
	@followupFrom varchar(50),
	@followupTo varchar(50)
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
	CONVERT(DATETIME, '1950-01-01 00:00:00', 102) as Last_Visit,
	CONVERT(DATETIME, '1950-01-01 00:00:00', 102) as Next_Visit,
    InternalEquipment.ServiceInterval,
	InternalEquipment.FollowUp
    FROM InternalEquipment
    LEFT JOIN EquipmentFabricate ON InternalEquipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON InternalEquipment.Model_Id = EquipmentModel.Id
    LEFT JOIN Refrigerant ON InternalEquipment.Refrigerant_Id = Refrigerant.Id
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
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
		Comment,
        Refrigerant_Name,
        IsServiceAgreement,
		FollowUp,
        IIF(Last_Visit IS NULL, LastService, Last_Visit) As Last_Visit,
        IIF(Next_Visit IS NULL, IIF(Last_Visit IS NOT NULL, DATEADD(MONTH, IIF(EquipmentRecords.ServiceInterval IS NULL, 0, EquipmentRecords.ServiceInterval), Last_Visit), NextService), Next_Visit) As Next_Visit
        -- BuildingFilter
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
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
        Comment,
        Refrigerant_Name,
        Last_Visit,
        Next_Visit,
        -- UnplannedCount,
        -- PlannedIn3MonthsCount,
        IsServiceAgreement,
		FollowUp,
        count(Id) over() as Total
    FROM Records
    WHERE
    ((@fromdate = '1950-01-01 00:00:00' AND  @tilldate = '9999-01-01 00:00:00') OR (Next_Visit >= CONVERT(DATETIME, @fromdate, 102) AND Next_Visit <= CONVERT(DATETIME, @tilldate, 102)))
	AND ((@followupFrom = '1950-01-01 00:00:00' AND @followupTo = '9999-01-01 00:00:00') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
    AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
    AND (
        Number LIKE '%'+@search+'%'
        OR Agreement_Number LIKE '%'+@search+'%'
        OR Barcode LIKE '%'+@search+'%'
        OR Serial_Number LIKE '%'+@search+'%'
        OR Refrigerant_Volume LIKE '%'+@search+'%'
        -- OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Last_Visit, 126) LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
        OR Warrenty_Due LIKE '%'+@search+'%'
        OR Hours_Per_Visit LIKE '%'+@search+'%'
        OR Fabricate_Name LIKE '%'+@search+'%'
        OR Model_Name LIKE '%'+@search+'%'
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
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 0 THEN Last_Visit END ASC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 1 THEN Last_Visit END DESC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END