ALTER TABLE 
	CustomerBooking
ALTER COLUMN Accepted int NULL;
GO

Alter table [CustomerBooking]
Add	
  [CancelledOn] datetime NULL;