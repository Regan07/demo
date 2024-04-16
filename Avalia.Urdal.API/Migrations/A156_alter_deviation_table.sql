ALTER TABLE [Event]
	ADD ReminderHangfireJobId varchar(255),
		IsReminderSent bit;