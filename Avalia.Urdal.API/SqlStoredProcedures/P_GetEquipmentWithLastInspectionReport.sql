CREATE OR ALTER PROCEDURE [dbo].[P_GetEquipmentWithLastInspectionReport]
@customerIds varchar(max),
@equipmentAreaIds varchar(max),
@inspectorIds varchar(max),
@nextInspectionFromDate NVARCHAR(50),
@nextInspectionTillDate NVARCHAR(50)

AS

BEGIN

	SET NOCOUNT ON;

	SELECT * FROM (
		SELECT [Equipment].Id,
			[Equipment].Machine,
			[Equipment].Serial_Number,
			[Equipment].Number,
			[Equipment].Barcode,
			[EquipmentArea].Id as EquipmentAreaId,
			[EquipmentArea].Name as EquipmentAreaName,
			[EquipmentFabricate].Name as FabricateName,
			[EquipmentModel].Name as ModelName,
			[Customer].Id as CustomerId,
			[Customer].Name as CustomerName,
			CASE WHEN [EquipmentInspectionDetail].CalculatedNextVisitDate IS NULL THEN [LatestInspection].NextInspection ELSE [EquipmentInspectionDetail].CalculatedNextVisitDate END as NextInspectionDate,
			[EquipmentInspectionDetail].CalculatedLastVisitDate as LastInspectionDate,
			[Order].StartDate as ScheduledDate,
			[LatestInspection].InspectedBy,
			[LatestInspection].Status
		FROM [Equipment]
		LEFT JOIN [Customer] ON [Customer].Id = [Equipment].Customer_Id
		LEFT JOIN [EquipmentArea] ON [EquipmentArea].Id = [Equipment].EquipmentAreaId
		LEFT JOIN [EquipmentInspectionDetail] ON [EquipmentInspectionDetail].EquipmentId = [Equipment].Id
		LEFT JOIN [EquipmentFabricate] On [EquipmentFabricate].Id = [Equipment].Fabricate_Id
		LEFT JOIN [EquipmentModel] On [EquipmentModel].Id = [Equipment].Model_Id
		OUTER APPLY (
			SELECT TOP 1 [Inspection].*
			FROM [Inspection]
			WHERE [Inspection].EquipmentId = [Equipment].Id
			ORDER BY [Inspection].CreatedAt DESC
		) AS LatestInspection
		LEFT JOIN [Order] ON [Order].Id = [LatestInspection].OrderId
		WHERE (@customerIds = '' OR ([Customer].Id IN (SELECT value FROM OPENJSON(@customerIds))))
		AND (@equipmentAreaIds = '' OR ([EquipmentArea].Id IN (SELECT value FROM OPENJSON(@equipmentAreaIds))))
		AND (@inspectorIds = '' OR ([LatestInspection].InspectedBy IN (SELECT value FROM OPENJSON(@inspectorIds))))
	) As Results
	WHERE ((@nextInspectionFromDate = '1950-01-01 00:00:00' AND @nextInspectionTillDate = '9999-01-01 00:00:00') OR (Results.NextInspectionDate >= CONVERT(DATETIME, @nextInspectionFromDate, 102) AND Results.NextInspectionDate <= CONVERT(DATETIME, @nextInspectionTillDate, 102)))

EXEC sp_recompile P_GetEquipmentWithLastInspectionReport
END