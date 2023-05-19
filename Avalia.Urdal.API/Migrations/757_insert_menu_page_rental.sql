INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Path], [ModuleId], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page]) 
                VALUES (N'Rental', N'Rental', N'Rental', N'Rental', 1, N'/rental', N'/rental_list', N'mdi-cart-variant', (Select (Order_No + 1) From WebPage where Path = '/equipments_rental'), 0, 0, 0)
GO