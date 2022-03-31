Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ServiceInterval'
          AND Object_ID = Object_ID(N'Equipment'))
BEGIN

Alter table Equipment
Add
	ServiceInterval int,
	LeakInterval int
END

