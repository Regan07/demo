ALTER TABLE Booking
	ADD TotalNotificationSMSInvoiced int NULL;
GO

UPDATE Booking SET TotalNotificationSMSInvoiced = TotalNotificationSMSCount;
GO