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
           ,[Is_Setting_Page])
     VALUES
           ('User roles'
           ,'Bruker roller'
           ,1
           ,'/userrole'
           ,null
           ,null
           ,'mdi-account-lock'
           ,22
           ,0
           ,0
           ,1)