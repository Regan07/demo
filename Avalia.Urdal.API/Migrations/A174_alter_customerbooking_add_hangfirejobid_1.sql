ALTER TABLE CustomerBooking
	ADD HangfireJobId int NULL;
GO

ALTER TABLE 
	Booking
ALTER COLUMN HangfireJobId int NULL;
GO