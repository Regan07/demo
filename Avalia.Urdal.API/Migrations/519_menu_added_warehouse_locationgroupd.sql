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
           ('Location groups'
           ,'Location groups'
           ,1
           ,'/warehouse_location_groups'
           ,null
           ,null
           ,'mdi-map-marker-multiple'
           ,51
           ,0
           ,0
           ,1
           ,'warehouse.locationGroups');

Go

Update WebPage Set 
Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE [Path] = '/warehouse_location' and Is_Setting_Page = 1),
Order_No = (Select WebPage.Order_No FROM WebPage WHERE [Path] = '/warehouse_location' and Is_Setting_Page = 1)
where Path = '/warehouse_location_groups';

