ALTER TABLE Appointment
	ADD IsPrivate bit DEFAULT(0);
GO

UPDATE Appointment set IsPrivate = 0;

GO