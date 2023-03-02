Alter table [Warehouse]
Add
	SyncToShopbox bit;

GO

sp_rename 'Warehouse.SyncToShopboxAndOpencart', 'SyncToOpencart', 'COLUMN';
