INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (1, N'message.common.draft', N'#ffeb3b', 0, 1, 0)
GO
INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (2, N'message.common.new', N'#2196F3', 0, 1, 0)
GO
INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (3, N'message.unimicro.sent', N'#3b38e9', 0, 1, 0)
GO
INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (4, N'message.offer.accepted', N'#4CAF50', 0, 1, 0)
GO
INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (5, N'message.offer.declined', N'#F44336', 0, 1, 0)
GO
INSERT [dbo].[OfferStatusList] ([Status], [Name], [Color], [IsDefault], [IsInternal], [IsClosed]) VALUES (6, N'message.offer.contactMe', N'#FFA600', 0, 1, 0)
GO

INSERT INTO [dbo].[WebPage]
           ([Name_EN]
           ,[Name_NO]
           ,[Name_PO]
           ,[Name_SW]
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
           ('Offer status'
           ,'Tilbud status'
		   ,'Offer status'
		   ,'Offer status'
           ,1
           ,'/offer_status'
           ,null
           ,null
           ,'mdi-list-status'
           ,51
           ,0
           ,0
           ,1
           ,'common.status');
Go

Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/offer_types') where Path = '/offer_status';