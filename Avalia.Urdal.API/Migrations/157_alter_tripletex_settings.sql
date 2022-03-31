Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Api_Url'
          AND Object_ID = Object_ID(N'TripletexSetting'))
BEGIN
Alter table TripletexSetting
Add 
	Api_Url varchar(100),
	Consumer_Token varchar(1000),
	Employee_Token varchar(1000);

END
