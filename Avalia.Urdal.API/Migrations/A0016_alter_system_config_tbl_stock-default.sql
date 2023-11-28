ALTER TABLE SystemConfiguration
	 DROP COLUMN EnableProductStockItem;
GO

ALTER TABLE SystemConfiguration
	 Add EnableProductStockItem bit;
GO