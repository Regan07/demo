ALTER TABLE [SystemConfiguration]
	ADD [InitialStockEnabled] bit default(0);

GO

UPDATE [SystemConfiguration] set InitialStockEnabled = 0;

GO
