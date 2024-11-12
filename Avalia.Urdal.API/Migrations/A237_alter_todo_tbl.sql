Alter table ToDo
Add
	OutlookEventId varchar(250),
	ICalUId varchar(250);

Go

CREATE UNIQUE NONCLUSTERED INDEX idx_outlookeventid_notnull
ON [ToDo](OutlookEventId)
WHERE OutlookEventId IS NOT NULL;


GO