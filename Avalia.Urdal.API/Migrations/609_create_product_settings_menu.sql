INSERT 
[dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES
(N'Product settings', N'Product settings', 1, N'/product_settings', NULL, NULL, N'mdi-cogs',
(SELECT (Order_No + 1) FROM [dbo].[WebPage] where Path = '/product_earning_groups'),
0, (SELECT Parent_Id FROM [dbo].[WebPage] where path = '/product_earning_groups'), 1)
GO