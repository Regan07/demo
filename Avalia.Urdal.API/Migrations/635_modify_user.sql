Alter table [User]
Drop column HR_ResponsibleId;

GO

Alter table [User]
Add
	HR_ResponsibleIds varchar(50);