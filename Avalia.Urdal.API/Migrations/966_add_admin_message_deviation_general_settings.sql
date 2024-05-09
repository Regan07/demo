Alter table CommonSetting
	Add
		Admin_Message_For_Deviation VARCHAR(MAX);
Go

ALTER TABLE EVENT
DROP COLUMN AdminMessage;
Go
