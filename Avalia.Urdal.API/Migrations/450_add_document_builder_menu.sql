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
           ('Document builder'
           ,'Document builder'
           ,1
           ,'/document_builder'
           ,null
           ,null
           ,'mdi-file-document-edit'
           ,22
           ,0
           ,0
           ,0
           ,'layout.documentBuilder');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/equipment_serialnumber_reports') where Path = '/document_builder'