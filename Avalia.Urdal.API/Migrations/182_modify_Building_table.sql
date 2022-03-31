Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Planned_Visit'
          AND Object_ID = Object_ID(N'Building'))
BEGIN
Alter table Building
Add
	Planned_Visit	datetime null,
	Next_Visit datetime null,
	ServiceInterval int null

END

