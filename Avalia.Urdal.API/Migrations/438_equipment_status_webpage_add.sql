INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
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
           ('Status'
           ,'Status'
           ,1
           ,'/equipmentstatus'
           ,null
           ,null
           ,'mdi-list-status'
           ,38
           ,0
           ,0
           ,1
           ,'common.status');
Go



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/equipmentfabricate') where Path = '/equipmentstatus';