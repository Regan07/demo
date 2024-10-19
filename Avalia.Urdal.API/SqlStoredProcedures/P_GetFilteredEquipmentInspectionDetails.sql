CREATE OR ALTER   PROCEDURE [dbo].[P_GetFilteredEquipmentInspectionDetails]
    @jsonFilter varchar(MAX),
	@ids varchar(MAX)
AS
BEGIN

	--Drop table #TempFilter
	--DEclare @jsonFilter varchar(max);
	--SET @jsonFilter = '[{"InspectionControlTypeId":2,"InspectionStatus":[],"LastVisitFrom":null,"LastVisitTo":null,"NextVisitFrom":null,"NextVisitTo":null},{"InspectionControlTypeId":4,"InspectionStatus":[],"LastVisitFrom":null,"LastVisitTo":null,"NextVisitFrom":null,"NextVisitTo":null}]'

	-- Create a temporary table to hold the filter criteria
    CREATE TABLE #TempFilter
    (
        InspectionControlTypeId INT,
        
		NextVisitFrom varchar(50),
        NextVisitTo varchar(50), 

        LastVisitFrom varchar(50),
        LastVisitTo varchar(50),
		InspectionStatus NVARCHAR(MAX)
    );


	 -- Parse the JSON and insert into the temporary table
    INSERT INTO #TempFilter (InspectionControlTypeId, NextVisitFrom, NextVisitTo, LastVisitFrom, LastVisitTo, InspectionStatus)
    SELECT 
        InspectionControlTypeId,
        NextVisitFrom,
        NextVisitTo,
        LastVisitFrom,
        LastVisitTo,
		InspectionStatus
    FROM 
        OPENJSON(@jsonFilter)
    WITH 
    (
        InspectionControlTypeId INT,
        NextVisitFrom varchar(50),
        NextVisitTo varchar(50),
        LastVisitFrom varchar(50),
        LastVisitTo varchar(50),
		InspectionStatus NVARCHAR(MAX) AS JSON
    );

	--Select * from #TempFilter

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
		
			) As Results
				LEFT JOIN #TempFilter as f on f.InspectionControlTypeId = Results.ControlTypeId
			WHERE
				(f.NextVisitFrom IS NULL OR Results.CalculatedNextVisitDate >= TRY_CONVERT(DATE, f.NextVisitFrom, 103))
				AND (f.NextVisitTo IS NULL OR Results.CalculatedNextVisitDate <= TRY_CONVERT(DATE, f.NextVisitTo, 103))
				AND (f.LastVisitFrom IS NULL OR Results.CalculatedLastVisitDate >= TRY_CONVERT(DATE, f.LastVisitFrom, 103))
				AND (f.LastVisitTo IS NULL OR Results.CalculatedLastVisitDate <= TRY_CONVERT(DATE, f.LastVisitTo, 103))
				AND (f.InspectionStatus is null OR f.InspectionStatus = '' OR f.InspectionStatus = '[]' OR (Results.Status IN (SELECT value FROM OPENJSON(f.InspectionStatus))))
				AND (@ids = '' OR (Results.EquipmentId in (SELECT value FROM OPENJSON(@ids))))
			
			
END;