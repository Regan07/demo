Alter table [User]
Add
	VisibleForResourcePlanner bit;

GO

Update [User] set VisibleForResourcePlanner = 1;

Go