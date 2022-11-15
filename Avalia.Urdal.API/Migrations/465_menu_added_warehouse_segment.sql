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
           ('Segments'
           ,'Segments'
           ,1
           ,'/wh_segments'
           ,null
           ,null
           ,'mdi-view-list'
           ,51
           ,0
           ,0
           ,1
           ,'layout.segments');

Go

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE [Path] = '/salesaccounts' and Is_Setting_Page = 1) where Path = '/wh_segments';

