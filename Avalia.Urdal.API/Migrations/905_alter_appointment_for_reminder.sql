EXEC sp_rename 'dbo.[Appointment].Reminder', 'ReminderInMins', 'COLUMN';

GO

UPDATE [Appointment] set [ReminderInMins] = 60 where [ReminderInMins] = 'one_hour'

GO

UPDATE [Appointment] set [ReminderInMins] = 30 where [ReminderInMins] = 'thirty_mins'

GO

ALTER TABLE Appointment
ALTER COLUMN ReminderInMins int;

GO