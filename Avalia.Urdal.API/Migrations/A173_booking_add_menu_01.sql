INSERT INTO [WebPage] (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
	VALUES('Bookings', 'Bookings','Bookings', 'Bookings', 1, '/bookings', 'bookings', 'mdi-book', 7, 0, 0, 0, 'booking.bookings' )
GO

INSERT INTO [WebPage] (Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, ModuleId, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey)
	VALUES('Booking status', 'Booking status','Booking status', 'Booking status', 1, '/bookingstatus', 'bookingstatus', 'mdi-book-cog', 39, 0, 34, 1, 'booking.bookingStatus' )
GO