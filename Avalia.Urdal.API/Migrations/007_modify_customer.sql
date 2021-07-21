Alter table [Customer]
Add [External_Id] varchar(100),
	[Customer_Type] varchar(100);

Alter table [Contact]
Drop Column [External_Id],
	[Customer_Type],
	[Web];