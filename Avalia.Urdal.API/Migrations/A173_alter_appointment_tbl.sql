ALTER TABLE [Appointment]
	ADD EndDate datetime,
		IsDeletedOnOutlook bit;
GO

ALTER TABLE [Order]
	ADD IsDeletedOnOutlook bit;
GO
