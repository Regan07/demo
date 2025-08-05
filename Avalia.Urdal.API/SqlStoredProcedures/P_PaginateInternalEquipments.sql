CREATE OR ALTER PROCEDURE [dbo].[P_PaginateInternalEquipments]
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
    @typeIds varchar(MAX),
	@responsibleIds varchar(MAX),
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
    InternalEquipmentFabricate.Name As Fabricate_Name,
    InternalEquipmentModel.Name AS Model_Name,
	InternalEquipmentType.Name AS Type_Name,
	Responsible.Name As Responsible_Name,
    InternalEquipment.ServiceInterval,
	InternalEquipment.FollowUp,
	InternalEquipment.IsActive,
	InternalEquipment.ApprovedBy,
	Approver.Name as ApprovedByName,
	CurrentInternalEquipmentApproval.ApprovedOn AS ApprovedOn,
	InternalEquipment.Responsible_Id
    FROM InternalEquipment
    LEFT JOIN InternalEquipmentFabricate ON InternalEquipment.Fabricate_Id = InternalEquipmentFabricate.Id
    LEFT JOIN InternalEquipmentModel ON InternalEquipment.Model_Id = InternalEquipmentModel.Id
    LEFT JOIN Refrigerant ON InternalEquipment.Refrigerant_Id = Refrigerant.Id
	LEFT JOIN InternalEquipmentType ON InternalEquipmentType.Id = InternalEquipment.Type_Id
	LEFT JOIN [User] AS Responsible ON Responsible.Id = InternalEquipment.Responsible_Id
	LEFT JOIN (
			SELECT InternalEquipmentId, MAX(Id) AS MaxId
			FROM InternalEquipmentApprovalHistory
			GROUP BY InternalEquipmentId
		) AS LatestInternalEquipmentApproval ON InternalEquipment.Id = LatestInternalEquipmentApproval.InternalEquipmentId
	LEFT JOIN InternalEquipmentApprovalHistory AS CurrentInternalEquipmentApproval ON LatestInternalEquipmentApproval.MaxId = CurrentInternalEquipmentApproval.Id
	LEFT JOIN [User] AS Approver ON Approver.Id = CurrentInternalEquipmentApproval.ApprovedBy
	WHERE 
	(@typeId = 0 OR @typeId = InternalEquipment.Type_Id) -- type filter
    AND (@typeIds = '' OR (InternalEquipment.Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter (multiple)
	AND (@fabricateId = 0 OR @fabricateId = InternalEquipment.Fabricate_Id) -- fabricate filter
	AND (@modelId = 0 OR @modelId = InternalEquipment.Model_Id) -- model filter
	AND (@responsibleIds = '' OR (InternalEquipment.Responsible_Id IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- responsible filter
	AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND InternalEquipment.IsServiceAgreement = 1))
	AND ((@status = -1) OR (@status = 1 AND InternalEquipment.IsActive = 1) OR (@status = 0 AND InternalEquipment.IsActive = 0))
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
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
		NextService,
        LastService,
        Machine,
        Comment,
        IsServiceAgreement,
        Refrigerant_Name,
        Fabricate_Name,
        Model_Name,
		Type_Name,
		Responsible_Name,
		ServiceInterval,
		FollowUp,
		IsActive,
		ApprovedBy,
		ApprovedByName,
		ApprovedOn,
		Responsible_Id,
        count(Id) over() as Total
    FROM EquipmentRecords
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
        OR Responsible_Name LIKE '%'+@search+'%'
        OR Type_Name LIKE '%'+@search+'%'
        OR Comment LIKE '%'+@search+'%'
        OR Machine LIKE '%'+@search+'%'
        OR Refrigerant_Name LIKE '%'+@search+'%'
        OR (Id IN (Select EquipmentPart.EquipmentId FROM EquipmentPart WHERE EquipmentPart.SerialNumber LIKE '%'+@search+'%'))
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
    CASE WHEN @sortcolumn = 'responsible_name' AND @order = 0 THEN Responsible_Name END ASC,
    CASE WHEN @sortcolumn = 'responsible_name' AND @order = 1 THEN Responsible_Name END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateInternalEquipments
END