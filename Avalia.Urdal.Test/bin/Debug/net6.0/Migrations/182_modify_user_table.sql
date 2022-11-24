Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Color'
          AND Object_ID = Object_ID(N'User'))
BEGIN
Alter table [User]
Add
	Color [varchar](20) NULL

END

