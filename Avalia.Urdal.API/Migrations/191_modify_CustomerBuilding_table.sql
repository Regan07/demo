Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsMainContact'
          AND Object_ID = Object_ID(N'CustomerBuilding'))
BEGIN
Alter table [CustomerBuilding]
Add
	IsMainContact bit;
END

 