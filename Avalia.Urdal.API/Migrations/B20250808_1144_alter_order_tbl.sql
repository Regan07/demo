ALTER TABLE [Order]
	ADD PriceFromByCustomerId int;

GO

UPDATE [Order] SET PriceFromByCustomerId = CustomerId;