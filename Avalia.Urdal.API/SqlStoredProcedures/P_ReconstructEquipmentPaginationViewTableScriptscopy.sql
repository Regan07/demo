-- clear all the records from EquipmentPagiantionView

Delete from ChangeLog  WHERE Purpose = 'equipment_pagination';

Delete from EquipmentPaginationView;


-- insert all the equipments for view table
INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose, ChangeTimestamp)
SELECT
    'Equipment' AS TableName,
    'U' AS OperationType,
    Equipment.Id AS PrimaryKeyValue,
    0 AS Processed,
    'equipment_pagination' As Purpose,
    '2024-10-07 15:19:23.210'
FROM Equipment;
 
-- Execute the update procedure to populate the view
EXEC P_UpdateEquipmentPaginationView;


-- Cleanup migration for EquipmentPaginationView

-- DELETE EPV
-- DELETE EPV
-- 	FROM  EquipmentPaginationView EPV
-- 		  LEFT JOIN Equipment  ON EPV.EquipmentId = Equipment.Id
-- 	WHERE Equipment.Id IS NULL;
