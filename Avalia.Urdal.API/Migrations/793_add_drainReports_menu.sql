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
           ('Drain & Fill Reports'
           ,'Drain & Fill Reports'
           ,'Drain & Fill Reports'
           ,'Drain & Fill Reports'
           ,1
           ,'/drainfill_reports'
           ,null
           ,null
           ,'mdi-basket-fill'
           ,21
           ,0
           ,16
           ,0
           ,'layout.drainAndFillReport');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/drainfill_reports'