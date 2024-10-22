CREATE OR ALTER PROCEDURE P_GetFilteredEquipmentInspectionDetails
    @jsonFilter varchar(MAX),
	@ids varchar(MAX)
AS
BEGIN

	-- Create a temporary table to hold the filter criteria
    CREATE TABLE #TempFilter
    (
        InspectionControlTypeId INT,
        
		NextVisitFrom varchar(50),
        NextVisitTo varchar(50), 

        LastVisitFrom varchar(50),
        LastVisitTo varchar(50),
		InspectionStatus NVARCHAR(MAX),
		PlannedFilter int
    );


	 -- Parse the JSON and insert into the temporary table
    INSERT INTO #TempFilter (InspectionControlTypeId, NextVisitFrom, NextVisitTo, LastVisitFrom, LastVisitTo, InspectionStatus, PlannedFilter)
    SELECT 
        InspectionControlTypeId,
        NextVisitFrom,
        NextVisitTo,
        LastVisitFrom,
        LastVisitTo,
		InspectionStatus,
		PlannedFilter
    FROM 
        OPENJSON(@jsonFilter)
    WITH 
    (
        InspectionControlTypeId INT,
        NextVisitFrom varchar(50),
        NextVisitTo varchar(50),
        LastVisitFrom varchar(50),
        LastVisitTo varchar(50),
		InspectionStatus NVARCHAR(MAX) AS JSON,
		PlannedFilter int
    );

	SELECT 
        Results.ControlTypeId,
        Results.Status,
        Results.EquipmentId,
        Results.CalculatedLastVisitDate,
        Results.CalculatedNextVisitDate,
		Results.Id
    FROM 
        (Select 
			EID.ControlTypeId,
			EID.CalculatedLastVisitDate,
			EID.CalculatedNextVisitDate,
			EID.Id,
			EID.EquipmentId,
			IIF(EID.CalculatedNextVisitDate < CAST(GETDATE() AS DATE), 'overdue', InspectionForStatus.Status) AS Status
			from EquipmentInspectionDetail As EID
			LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
					SELECT TOP 1 Inspection.Id
					FROM Inspection
					Where EquipmentId = EID.EquipmentId and TypeId = EID.ControlTypeId
					ORDER BY
						--CASE 
						--	WHEN Inspection.Status = 'not_approved' THEN 1
						--	WHEN Inspection.Status = 'not_controlled' THEN 2
						--	ELSE 3
						--END,
						--CASE 
						--	WHEN Inspection.Status IN ('repaired_approved', 'approved') THEN 0
						--	ELSE 1
						--END,
						Inspection.Date DESC)
		
			Where 
				(@ids = '' OR (EID.EquipmentId in (SELECT value FROM OPENJSON(@ids))))
			) As Results
	
	INNER JOIN #TempFilter TF
		ON (TF.InspectionControlTypeId IS NULL OR Results.ControlTypeId = TF.InspectionControlTypeId)
		AND (TF.NextVisitFrom IS NULL OR Results.CalculatedNextVisitDate >= CONVERT(DATE, TF.NextVisitFrom, 103))
		AND (TF.NextVisitTo IS NULL OR Results.CalculatedNextVisitDate <= CONVERT(DATE, TF.NextVisitTo, 103))
		AND (TF.LastVisitFrom IS NULL OR Results.CalculatedLastVisitDate >= CONVERT(DATE, TF.LastVisitFrom, 103))
		AND (TF.LastVisitTo IS NULL OR Results.CalculatedLastVisitDate <= CONVERT(DATE, TF.LastVisitTo, 103))
		AND (TF.InspectionStatus = '' OR TF.InspectionStatus = '[]' OR (Results.Status IN (SELECT value FROM OPENJSON(TF.InspectionStatus))))
END;