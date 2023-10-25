ALTER TABLE Appointment
	ADD IsRecurrent bit NOT NULL DEFAULT(0),
		RecurrentInterval int,
		RecurrentType varchar(15),
		RecurrentPeriod varchar(100),
		RecurrentUntil datetime;

GO

UPDATE Appointment SET IsRecurrent = 0;

GO