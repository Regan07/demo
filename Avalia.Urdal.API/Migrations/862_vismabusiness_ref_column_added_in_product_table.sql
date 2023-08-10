Alter table [Product]
Add
	VismaBusiness_Id varchar(100);

Alter table [OrderProduct]
Add
	VismaBusiness_Id varchar(100);

Alter table [Customer]
Add
	VismaBusiness_Associate_Id int;

Alter table [VismaLakksApiConfiguration]
Add
	[LastSyncedAt] datetime;