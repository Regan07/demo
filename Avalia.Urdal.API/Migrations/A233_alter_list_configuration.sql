ALTER TABLE [ListConfiguration]
	Add UserId int default -1;

Go

Update ListConfiguration Set UserId = -1;

GO
