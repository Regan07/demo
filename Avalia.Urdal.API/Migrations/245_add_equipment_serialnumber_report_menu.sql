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
           ('Equipment SerialNumber'
           ,'Utstyrs Serienummer'
           ,1
           ,'/equipment_serialnumber_reports'
           ,null
           ,null
           ,'mdi-dresser'
           ,21
           ,0
           ,16
           ,0
           ,'equipment.equipmentSerialNumber');



Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standardreports') where Path = '/equipment_serialnumber_reports'