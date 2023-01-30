INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [IsEnabled], [Path], [ModuleId], [Url], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
VALUES (N'Invoice', N'Faktura', 1, NULL, 'invoice', NULL, N'mdi-currency-eur', 7, 0, 0, 0)
GO


Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Icon = 'mdi-currency-eur' and [Parent_Id] = 0), [Name_EN] = 'Invoices', [Name_NO] = 'Fakturaer' where Path = '/invoice';
Update WebPage Set Parent_Id = (Select WebPage.Id FROM WebPage WHERE Icon = 'mdi-currency-eur' and [Parent_Id] = 0), [Name_EN] = 'Undefined sup. invoices', [Name_NO] = 'Uavklarte lev. fakturaer' where Path = '/supplier_invoice';
