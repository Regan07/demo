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
           ('Equipment Economy'
           ,'Equipment Economy'
           ,'Equipment Economy'
           ,'Equipment Economy'
           ,1
           ,'/equipment_economy'
           ,null
           ,null
           ,'mdi-file-chart'
           ,21
           ,0
           ,16
           ,0
           ,'layout.equipmentEconomy');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/equipment_economy'