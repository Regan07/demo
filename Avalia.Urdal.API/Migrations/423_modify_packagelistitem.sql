Alter table PackingListItem
alter column PackedQty decimal(18,2) 
GO

Alter table PackingListItem
Add
	Qty decimal(18,2),
	RestQty decimal(18,2)