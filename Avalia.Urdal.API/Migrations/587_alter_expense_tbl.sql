Alter table Expense
Add
	Sharepoint_ReceiptName varchar(max);

GO

Alter table ExpenseItem
Add
	SalesAccountId int;