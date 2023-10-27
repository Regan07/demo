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
           ('Calls Report'
           ,'Calls Report'
           ,'Calls Report'
           ,'Calls Report'
           ,1
           ,'/calls_report'
           ,null
           ,null
           ,'mdi-phone'
           ,21
           ,0
           ,16
           ,0
           ,'layout.callsReport');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/calls_report'