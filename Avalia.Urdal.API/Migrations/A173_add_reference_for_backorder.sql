ALTER TABLE WarehouseOrder
	ADD SaleOrderIds varchar(MAX);

GO

ALTER TABLE WarehouseOrderItem
	ADD IsCreatedFromBackOrder bit;

GO

ALTER TABLE OrderOverview
	ADD IsSupplierOrderCreatedByBackOrder bit;