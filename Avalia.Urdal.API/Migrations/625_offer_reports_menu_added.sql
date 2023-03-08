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
           ('Offer'
           ,'Tilbud'
           ,1
           ,'/offer_reports'
           ,null
           ,null
           ,'mdi-offer'
           ,17
           ,0
           ,0
           ,0
           ,'layout.offerReports');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/equipment_serialnumber_reports') where Path = '/offer_reports'