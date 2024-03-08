Alter table OfferHistory
Add
	MailId varchar(250),
	MailStatus varchar(50);

GO

Alter table OrderHistory
Add
	Recipients varchar(500),
	MailId varchar(250),
	MailStatus varchar(50);

GO