Alter table [UniMicroConfiguration]
	Drop Column [APIUrl],
				[IdToken];

Alter table [UniMicroConfiguration]
	Add LoggedUserName varchar(300);