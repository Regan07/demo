Alter table [User]
Add
	[BankGuaranteeNotify] bit ;

ALTER TABLE NotificationsQueueEmail
ALTER COLUMN ToEmailsAddress varchar(max);