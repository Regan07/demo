INSERT [dbo].[WebPage] 
([Name_EN], [Name_NO], [Name_PO], [Name_SW],[TranslationKey], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page])
VALUES 
(N'Invoice', N'Invoice', N'Invoice', N'Invoice', 'layout.invoice', 1, '/invoice', 'invoice', NULL, N'mdi-currency-usd', 30, 1, 0, 0)
GO