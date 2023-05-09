Alter table SmsSetting
Add
	MailSubject varchar(1000);

GO

UPDATE SmsSetting SET NotifyBy = 'sms';