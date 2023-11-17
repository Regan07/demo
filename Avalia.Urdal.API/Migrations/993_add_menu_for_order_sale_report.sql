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
           ('Sale account report'
           ,'Sale account report'
           ,'Sale account report'
           ,'Sale account report'
           ,1
           ,'/sales_report'
           ,null
           ,null
           ,'mdi-sale-outline'
           ,25
           ,0
           ,16
           ,0
           ,'layout.saleAccount');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/sales_report'