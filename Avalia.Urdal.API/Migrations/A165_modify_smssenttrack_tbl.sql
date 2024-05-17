Alter table SmsSentTrack
Add
	Body varchar(max),
	[Status] varchar(50),
	DateSent datetime,
	MessageId varchar(100),
	ScheduledAt datetime;
