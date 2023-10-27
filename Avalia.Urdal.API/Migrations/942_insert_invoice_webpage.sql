INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[IsEnabled]
           ,[Path]
           ,[ModuleId]
           ,[Url]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page]
           ,[TranslationKey])
     VALUES
           ('Invoice Report'
           ,'Invoice Report'
           ,'Invoice Report'
           ,'Invoice Report'
           ,1
           ,'/invoice_report'
           ,null
           ,null
           ,'mdi-currency-eur'
           ,21
           ,0
           ,16
           ,0
           ,'layout.invoiceReport');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/invoice_report'