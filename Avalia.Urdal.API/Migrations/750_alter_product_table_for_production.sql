Update Product Set AkontoValue = 0;

GO
Alter table SystemConfiguration
	Add HasLabelPrintingOnProduct bit;

GO
Alter table Invoice
	Add PaidOn datetime, PaidBy int;

GO
Alter table Product
	Add ProdDisplayWorkColumn int;
