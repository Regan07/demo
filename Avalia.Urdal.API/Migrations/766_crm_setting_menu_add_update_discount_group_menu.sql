INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
				VALUES ('CRM Settings', 'CRM innstillinger', 'CRM Settings', 'CRM Settings', 1, 'mdi-account-cog', (Select (Order_No - 1) from WebPage where Path = '/system_config'), 0, 0, 1,'layout.crmSettings');
GO

Update WebPage set
Parent_Id = (Select Id from WebPage where Name_EN = 'CRM Settings' and TranslationKey = 'layout.crmSettings')
,NAME_EN = 'Product earning & discount'
,Name_NO = 'Product earning & discount'
,Name_PO = 'Product earning & discount'
,Name_SW = 'Product earning & discount'
where Path = '/discountgroups'