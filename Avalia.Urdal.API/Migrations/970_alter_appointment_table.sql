ALTER TABLE Appointment
	ADD IsReadOnly bit DEFAULT(0),
		OrganizerEmailAddress varchar(200);
GO
