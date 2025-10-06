INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
	VALUES (N'Booking', N'Booking', N'Booking', N'Booking', 1, N'bookingsettings', N'mdi-book-settings-outline', (Select MAX(Order_No) + 1 From WebPage WHERE Path != '/changelog'), 0, 0, 1, 'layout.bookings')
GO

INSERT [dbo].[WebPage] ([Name_EN], [Name_NO], [Name_PO], [Name_SW], [IsEnabled], [ModuleId], [Path], [Icon], [Order_No], [Is_Mobile_Page], [Parent_Id], [Is_Setting_Page], [TranslationKey])
	VALUES (N'Booking Settings', N'Booking Settings', N'Booking Settings', N'Booking Settings', 1, N'booking_settings', '/booking_settings' ,N'mdi-cog-outline', 1, 0, (SELECT (Id) FROM WebPage WHERE ModuleId = 'bookingsettings'), 1, 'layout.bookings')
GO