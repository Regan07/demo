-- Optimized stored procedure for filtering equipment inspection details
-- This procedure performs filtering at the database level instead of loading all records into memory
-- Uses the same logic as P_ReadEquipmentInspectionDetails to get inspection status

CREATE OR ALTER PROCEDURE [dbo].[P_FilterEquipmentInspectionDetails]
    @filtersJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    -- Create temp table to store filter criteria
    CREATE TABLE #FilterCriteria (
        InspectionControlTypeId INT,
        NextVisitFrom DATE,
        NextVisitTo DATE,
        LastVisitFrom DATE,
        LastVisitTo DATE,
        InspectionStatus NVARCHAR(MAX)
    );

    -- Parse JSON filters and insert into temp table
    INSERT INTO #FilterCriteria (InspectionControlTypeId, NextVisitFrom, NextVisitTo, LastVisitFrom, LastVisitTo, InspectionStatus)
    SELECT 
        InspectionControlTypeId,
        CASE WHEN NextVisitFrom = '1950-01-01' THEN '1950-01-01' ELSE CAST(NextVisitFrom AS DATE) END,
        CASE WHEN NextVisitTo = '9999-01-01' THEN '9999-01-01' ELSE CAST(NextVisitTo AS DATE) END,
        CASE WHEN LastVisitFrom = '1950-01-01' THEN '1950-01-01' ELSE CAST(LastVisitFrom AS DATE) END,
        CASE WHEN LastVisitTo = '9999-01-01' THEN '9999-01-01' ELSE CAST(LastVisitTo AS DATE) END,
        InspectionStatus
    FROM OPENJSON(@filtersJson)
    WITH (
        InspectionControlTypeId INT '$.InspectionControlTypeId',
        NextVisitFrom NVARCHAR(50) '$.NextVisitFrom',
        NextVisitTo NVARCHAR(50) '$.NextVisitTo',
        LastVisitFrom NVARCHAR(50) '$.LastVisitFrom',
        LastVisitTo NVARCHAR(50) '$.LastVisitTo',
        InspectionStatus NVARCHAR(MAX) '$.InspectionStatus'
    );

    -- Main query with layered CTEs for cleaner logic
    WITH PreAggregatedInspection AS (
        SELECT 
            EquipmentId,
            TypeId,
            Id AS LatestInspectionId,
            Status,
            ROW_NUMBER() OVER (
                PARTITION BY EquipmentId, TypeId 
                ORDER BY Date DESC
            ) AS RowNum
        FROM Inspection
    ),
    -- First layer: Calculate all date logic once
    InspectionDetailsWithDates AS (
        SELECT 
            EID.EquipmentId,
            EID.ControlTypeId,
            EID.CalculatedLastVisitDate,
            -- Calculate Next Visit Date once
            COALESCE(
                EID.CalculatedNextVisitDate,
                CASE 
                    WHEN EID.CalculatedLastVisitDate IS NOT NULL THEN
                        CASE 
                            WHEN InspectionControlType.SetDueDateToEndOfMonth = 1 THEN 
                                EOMONTH(DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate))
                            ELSE 
                                DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate)
                        END
                    ELSE NULL
                END
            ) AS CalculatedNextVisitDate,
            -- Calculate Status once
            CASE 
                WHEN COALESCE(EID.CalculatedNextVisitDate, GETDATE()) < CAST(GETDATE() AS DATE) THEN 'overdue'
                ELSE IFS.Status
            END AS Status
        FROM EquipmentInspectionDetail AS EID
        LEFT JOIN InspectionControlType 
            ON InspectionControlType.Id = EID.ControlTypeId
        LEFT JOIN PreAggregatedInspection AS IFS 
            ON IFS.EquipmentId = EID.EquipmentId
            AND IFS.TypeId = EID.ControlTypeId
            AND IFS.RowNum = 1 -- Only take the latest inspection
    ),
    -- Second layer: Apply filters using simple comparisons
    FilteredInspectionDetails AS (
        SELECT DISTINCT IDWD.EquipmentId
        FROM InspectionDetailsWithDates AS IDWD
        INNER JOIN #FilterCriteria fc ON IDWD.ControlTypeId = fc.InspectionControlTypeId
        WHERE 1 = 1
            -- Next visit date filter (simple comparison)
            AND (
                (fc.NextVisitFrom = '1950-01-01' AND fc.NextVisitTo = '9999-01-01') -- No date filter applied
                OR (
                    IDWD.CalculatedNextVisitDate IS NOT NULL
                    AND CAST(IDWD.CalculatedNextVisitDate AS DATE) >= fc.NextVisitFrom
                    AND CAST(IDWD.CalculatedNextVisitDate AS DATE) <= fc.NextVisitTo
                )
            )
            -- Last visit date filter (simple comparison)
            AND (
                (fc.LastVisitFrom = '1950-01-01' AND fc.LastVisitTo = '9999-01-01') -- No date filter applied
                OR (
                    IDWD.CalculatedLastVisitDate IS NOT NULL
                    AND CAST(IDWD.CalculatedLastVisitDate AS DATE) >= fc.LastVisitFrom
                    AND CAST(IDWD.CalculatedLastVisitDate AS DATE) <= fc.LastVisitTo
                )
            )
            -- Status filter using OPENJSON (like the ServiceContract example)
            AND (
                fc.InspectionStatus = '' -- No status filter applied
                OR (
                    IDWD.Status IS NOT NULL 
                    AND IDWD.Status IN (SELECT value FROM OPENJSON(fc.InspectionStatus))
                )
            )
    )
    SELECT EquipmentId
    FROM FilteredInspectionDetails;

    -- Clean up
    DROP TABLE #FilterCriteria;

     EXEC sp_recompile P_PaginateExpenses
END
