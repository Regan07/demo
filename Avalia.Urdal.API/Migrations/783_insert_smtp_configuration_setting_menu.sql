INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
           ,[IsEnabled]
           ,[Path]
           ,[Icon]
           ,[Order_No]
           ,[Is_Mobile_Page]
           ,[Parent_Id]
           ,[Is_Setting_Page])
     VALUES
           ('SMTP configuration'
           ,'SMTP konfigurasjon'
           ,'SMTP configuration'
           ,'SMTP configuration'
           ,1
           ,'/smtp_configuration'
           ,'mdi-email-sync'
           ,(Select Order_No from WebPage where Path = '/integrations')
           ,0
           ,(Select Parent_Id from WebPage where Path = '/integrations')
           ,1)