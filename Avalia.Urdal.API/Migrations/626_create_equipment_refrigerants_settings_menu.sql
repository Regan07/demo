INSERT 
[dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES
(N'Refrigerant', N'Kjølemiddel', 1, N'/refrigerants', NULL, NULL, N'mdi-gas-cylinder',
(SELECT (Order_No + 1) FROM [dbo].[WebPage] where Path = '/equipmentstatus'),
0, (SELECT Parent_Id FROM [dbo].[WebPage] where path = '/equipmentstatus'), 1)
GO