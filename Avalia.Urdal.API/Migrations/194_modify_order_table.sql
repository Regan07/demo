Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Address'
          AND Object_ID = Object_ID(N'Order'))
BEGIN
Alter table [Order]
Add
	[Address] varchar(255) null;
END


