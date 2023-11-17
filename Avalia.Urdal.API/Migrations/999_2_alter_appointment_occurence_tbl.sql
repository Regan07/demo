Alter table AppointmentOccurrence
Add
	[Status] int;

GO

ALTER TABLE AppointmentOccurrence
DROP COLUMN IsCompleted;