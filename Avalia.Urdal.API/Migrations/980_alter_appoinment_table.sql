ALTER TABLE Appointment
Add ICalUId varchar(500);

GO


CREATE UNIQUE NONCLUSTERED INDEX idx_icaluid_notnull
ON [Appointment](ICalUId)
WHERE ICalUId IS NOT NULL;

GO

Alter table OutlookEventReference
Add
	ICalUId varchar(200);
GO