Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'OccurOnEveryDay'
          AND Object_ID = Object_ID(N'Order'))
BEGIN
Alter table [Order]
Add
	OccurOnEveryDay bit;
END


