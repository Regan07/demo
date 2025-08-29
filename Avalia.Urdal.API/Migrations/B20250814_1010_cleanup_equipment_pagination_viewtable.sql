-- 1️⃣ Delete orphaned records from EquipmentPaginationView
DELETE epv
FROM EquipmentPaginationView epv
LEFT JOIN Equipment e 
    ON epv.EquipmentId = e.Id
WHERE e.Id IS NULL;


-- 2️⃣ Insert missing Equipment IDs into ChangeLog for update
INSERT INTO [ChangeLog] (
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
    GETDATE() AS ChangeTimestamp
FROM Equipment e
LEFT JOIN EquipmentPaginationView epv 
    ON e.Id = epv.EquipmentId
WHERE epv.EquipmentId IS NULL;


-- 3️⃣ Run the update procedure to populate new records
EXEC P_UpdateEquipmentPaginationView;