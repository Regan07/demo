Alter table [HSECircle]
Add [SortOrder_No] [int] NULL;
Go

Update HSECircle
	Set SortOrder_No = HSECircle.Id
Go

