BEGIN TRANSACTION;

-------------------------------------------------
-- 1️⃣ Remove orphaned records from view table
-------------------------------------------------
DELETE epv
    FROM EquipmentPaginationView epv
    LEFT JOIN Equipment e  ON epv.EquipmentId = e.Id
WHERE e.Id IS NULL;

-------------------------------------------------
-- 2️⃣ Remove old 'equipment_pagination' ChangeLog entries
-------------------------------------------------
DELETE FROM ChangeLog
    WHERE Purpose = 'equipment_pagination';

-------------------------------------------------
-- 3️⃣ Add missing Equipment IDs into ChangeLog for insertion
-------------------------------------------------
INSERT INTO ChangeLog (
    TableName, 
    OperationType, 
    PrimaryKeyValue, 
    Processed, 
    Purpose, 
    ChangeTimestamp
)
SELECT
    'Equipment' AS TableName,
    'U' AS OperationType,
    e.Id AS PrimaryKeyValue,
    0 AS Processed,
    'equipment_pagination' AS Purpose,
    '2025-01-01 00:00:00.000' AS ChangeTimestamp
FROM Equipment e
    LEFT JOIN EquipmentPaginationView epv  ON e.Id = epv.EquipmentId
WHERE epv.EquipmentId IS NULL;

-------------------------------------------------
-- 4️⃣ Execute procedure to update view table
-------------------------------------------------
EXEC P_UpdateEquipmentPaginationView;

-------------------------------------------------
-- 5️⃣ FULL REFRESH OPTION (Run only when needed)
-------------------------------------------------
-- Uncomment the lines below to force full refresh of the view
/*
DELETE FROM ChangeLog  
WHERE Purpose = 'equipment_pagination';

DELETE FROM EquipmentPaginationView;

INSERT INTO ChangeLog (
    TableName, 
    OperationType, 
    PrimaryKeyValue, 
    Processed, 
    Purpose, 
    ChangeTimestamp
)
SELECT
    'Equipment' AS TableName,
    'U' AS OperationType,
    e.Id AS PrimaryKeyValue,
    0 AS Processed,
    'equipment_pagination' AS Purpose,
    '2025-01-01 00:00:00.000' AS ChangeTimestamp
FROM Equipment;

EXEC P_UpdateEquipmentPaginationView;
*/

COMMIT TRANSACTION;
