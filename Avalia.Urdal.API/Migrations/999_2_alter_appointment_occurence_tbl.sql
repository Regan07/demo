IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = N'Status' AND Object_ID = Object_ID(N'AppointmentOccurrence'))
BEGIN
   Alter table AppointmentOccurrence Add [Status] int;
END

GO


IF EXISTS (SELECT * FROM sys.columns WHERE Name = N'IsCompleted' AND Object_ID = Object_ID(N'AppointmentOccurrence'))
BEGIN
   ALTER TABLE AppointmentOccurrence DROP COLUMN IsCompleted;
END