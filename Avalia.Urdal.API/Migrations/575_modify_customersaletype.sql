alter table CustomerSaleType
Add
	SetSalePriceFromCostPrice bit

GO

Alter table CustomerSaleType
drop column SetCostPriceFromSalePrice