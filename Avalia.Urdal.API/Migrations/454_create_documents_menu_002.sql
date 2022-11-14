Delete from WebPage where Path = '/documents'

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
           ('Documents'
           ,'Documents'
           ,1
           ,'/documents'
           ,null
           ,null
           ,'mdi-file-document-multiple'
           ,0
           ,0
           ,0
           ,0
           ,'layout.documents');

Go

Update WebPage Set [Order_No] = (Select (Order_No - 1) as Order_No From [WebPage] where ModuleId = 'hse') where Path = '/documents'