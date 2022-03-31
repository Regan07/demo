Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'IsMainContact'
          AND Object_ID = Object_ID(N'BuildingContact'))
BEGIN
Alter table [BuildingContact]
Add
	IsMainContact bit;
END
Go
  update [WebPage] set Name_NO=N'Kategorier' where Path like '%/event_category'
Go
  update [WebPage] set Name_NO=N'Hendelsesrapport' where Path like '%/event_location'
Go
 update [WebPage] set Name_NO=N'HMS',Name_EN=N'HSE' where Id =11
 