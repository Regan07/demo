Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'[Order]'))
BEGIN
Alter table [Order]
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END


Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Tripletex_Id'
          AND Object_ID = Object_ID(N'[OrderOverview]'))
BEGIN
Alter table [OrderOverview]
Add 
	Tripletex_Id varchar(100),
	Tripletex_Url varchar(1000);

END
