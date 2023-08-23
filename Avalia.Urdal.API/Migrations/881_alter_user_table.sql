Alter table [User]
	ADD Phone_Dialcode varchar(20);

GO

UPDATE [User] set Phone_Dialcode = '+47';