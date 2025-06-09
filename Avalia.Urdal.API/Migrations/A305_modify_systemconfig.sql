Alter table SystemConfiguration
Add
	AllowMailSending bit;

GO

Update SystemConfiguration Set AllowMailSending = 1;