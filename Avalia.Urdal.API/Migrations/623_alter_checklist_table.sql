Alter table [CheckList]
Add
	[UpdateOrderOverview] bit;

GO
Alter table [OrderOverview]
Add
	[CheckListRowId] varchar(MAX);

GO
Alter table [OrderProduct]
Add
	[CheckListRowId] varchar(MAX);