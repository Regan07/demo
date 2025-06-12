CREATE OR ALTER PROCEDURE [dbo].[P_GetInspectionReport]
@completedOnly int,
@customerIds varchar(max),
@inspectorIds varchar(max),
@lastInspectionFromDate NVARCHAR(50),
@lastInspectionTillDate NVARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;
	SELECT * FROM (
		SELECT
			[Inspection].Id,
			[Inspection].ControlNumber,
			[Inspection].Status,
			[Inspection].InspectedBy,
			[User].Name as InspectedByName,
			[Customer].Id as CustomerId,
			[Customer].Name as CustomerName,
			[Equipment].Id as EquipmentId,
			[Equipment].Machine as EquipmentMachine,
			[Equipment].Serial_Number as EquipmentSerialNumber,
			[Equipment].Number as EquipmentNumber,
			[Equipment].Barcode as EquipmentBarcode,
			[EquipmentType].Id as EquipmentTypeId,
			[EquipmentType].Name as EquipmentTypeName,
			[EquipmentCategory].Id as EquipmentCategoryId,
			[EquipmentCategory].Name as EquipmentCategoryName,
			[EquipmentInspectionDetail].CalculatedLastVisitDate as LastInspectionDate
		FROM [Inspection]
		LEFT JOIN [Customer] ON [Customer].Id = [Inspection].CustomerId
		LEFT JOIN [Equipment] ON [Equipment].Id = [Inspection].EquipmentId
		LEFT JOIN [EquipmentType] ON [EquipmentType].Id = [Equipment].Type_Id
		LEFT JOIN [EquipmentCategory] ON [EquipmentCategory].Id = [Equipment].CategoryId
		LEFT JOIN [EquipmentInspectionDetail] ON [EquipmentInspectionDetail].EquipmentId = [Inspection].EquipmentId
		LEFT JOIN [User] ON [User].Id = [Inspection].InspectedBy
		WHERE (@customerIds = '' OR ([Customer].Id IN (SELECT value FROM OPENJSON(@customerIds))))
			AND (@inspectorIds = '' OR ([Inspection].InspectedBy IN (SELECT value FROM OPENJSON(@inspectorIds))))
			AND ((@lastInspectionFromDate = '1950-01-01 00:00:00' AND @lastInspectionTillDate = '9999-01-01 00:00:00') OR ([EquipmentInspectionDetail].CalculatedLastVisitDate >= CONVERT(DATETIME, @lastInspectionFromDate, 102) AND [EquipmentInspectionDetail].CalculatedLastVisitDate <= CONVERT(DATETIME, @lastInspectionTillDate, 102)))
			AND (@completedOnly = 0 OR [Inspection].Status IN ('approved', 'approved_with_remarks', 'repaired_approved', 'repaired_approved_with_remarks'))
	) As Results
EXEC sp_recompile P_GetInspectionReport
END