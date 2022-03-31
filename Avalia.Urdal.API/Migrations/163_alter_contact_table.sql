Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'PowerOffice_Id'
          AND Object_ID = Object_ID(N'Contact'))
BEGIN
Alter table Contact
Add
	PowerOffice_Id varchar(100)
END

