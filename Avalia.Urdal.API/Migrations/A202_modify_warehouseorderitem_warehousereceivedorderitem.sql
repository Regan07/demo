Alter table WarehouseOrderItem
Add
	CreatedBy int,
	CreatedOn DateTime,
	ModifiedBy int,
	ModifiedOn dateTime

GO

Alter table WarehouseReceivedOrder
Add
	ReceivedBy int