INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[TranslationKey]
           ,[IsEnabled]
           ,[Path]
           ,[ModuleId]
           ,[Url]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page])
     VALUES
           ('Shifts'
           ,'Shifts'
           ,'Shifts'
           ,'Shifts'
           ,'Shifts'
           ,0
           ,'/shift_setting'
           ,null
           ,null
           ,'mdi-clock-outline'
           ,(Select (Order_No + 1) from WebPage WHere Is_Setting_Page = 1 AND [Path] = '/departments')
           ,0
           ,(Select [Parent_Id] from WebPage WHere Is_Setting_Page = 1 AND [Path] = '/departments')
           ,1)
Go
