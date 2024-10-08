Alter table 
	EquipmentPaginationView
	Alter column Customer_Phone varchar(80);

INSERT INTO [ChangeLog] (TableName, OperationType, PrimaryKeyValue, Processed, Purpose)
SELECT 
    'Equipment' AS TableName, 
    'U' AS OperationType, 
    Equipment.Id AS PrimaryKeyValue,
    0 AS Processed,
	'equipment_pagination' As Purpose
FROM Equipment;

EXEC P_UpdateEquipmentPaginationView;