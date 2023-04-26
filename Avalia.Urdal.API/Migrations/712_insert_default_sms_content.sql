INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [IsEnabled], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page],[TranslationKey]) 
		VALUES ('Default sms contents', 'Default sms contents', 'Default sms contents', 1, '/default_sms_contents', 'mdi-android-messages', 25, 0, 0, 1,'layout.defaultSmsContents');
 GO

INSERT [dbo].[DefaultSmsContent] ([Action], [Content]) VALUES (N'sms_to_equipment_customer', '');
GO