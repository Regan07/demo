INSERT 
[dbo].[WebPage] ([Name_EN], [Name_NO], Name_PO, Name_SW, 
	[IsEnabled], 
	[Path],
	[ModuleId],
	[Url],
	[Icon], 
	[Order_No],
	[Is_Mobile_Page],
	[Parent_Id],
	[Is_Setting_Page])
VALUES
(N'Equipment-Order description', N'Equipment-Order description', N'Equipment-Order description', N'Equipment-Order description',
	1, 
	N'/equipment_description_template',
	NULL,
	NULL,
	N'mdi-table-of-contents',
	(SELECT (Order_No + 3) FROM [dbo].[WebPage] where Path = '/equipmenttypes'),
	0, 
	(SELECT Parent_Id FROM [dbo].[WebPage] where path = '/equipmenttypes'),
	1)
GO