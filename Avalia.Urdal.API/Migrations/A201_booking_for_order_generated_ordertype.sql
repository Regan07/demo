
EXEC sp_RENAME 'Booking.OrderType' , 'GeneratedOrderType', 'COLUMN';

Alter table Booking 
Add
	[OrderTypeIds] text null
GO