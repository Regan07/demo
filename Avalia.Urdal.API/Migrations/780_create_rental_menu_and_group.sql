INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
                VALUES (N'Rental', N'Rental', N'Rental', N'Rental', 1, N'rental', N'mdi-cart-variant', (Select (Order_No) From WebPage where Path = '/equipments_rental'), 0, 0, 0, 'layout.rental')
GO

Update [dbo].[WebPage]
	Set Parent_Id = (Select Id from WebPage where ModuleId = 'rental')
where Path IN ('/equipments_rental', '/rental')

Go