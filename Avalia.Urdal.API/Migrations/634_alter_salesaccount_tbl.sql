Alter table [SalesAccount]
Add
	VatId int,
	Keywords varchar(max);
Go

Alter table [ExpenseItem]
Add
	VatId int;
Go