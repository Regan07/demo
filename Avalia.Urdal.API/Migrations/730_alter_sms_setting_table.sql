Alter table SmsSetting
Add
	NotifyBy varchar(50);

UPDATE SmsSetting SET NotifyBy = 'sms';