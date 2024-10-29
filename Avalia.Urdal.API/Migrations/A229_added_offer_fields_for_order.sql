Alter table [Order]
Add
	IsUserActionSubmitted bit,
	StatusUpdatedOn datetime,
	DeclinedComments varchar(max);