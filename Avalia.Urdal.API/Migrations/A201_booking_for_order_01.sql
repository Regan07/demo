Alter table Booking 
Add
	[ModuleId] int null
GO

EXEC sp_RENAME 'CustomerBooking.OrderId' , 'GeneratedOrderId', 'COLUMN';
EXEC sp_RENAME 'CustomerBooking.EquipmentId' , 'RecordId', 'COLUMN';

Update Booking Set ModuleId = 3; -- 3 = Equipment
GO