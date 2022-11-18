Alter table TripletexSupplierInvoice
Add
	AmountExVatFromERP float

GO

Update TripletexSupplierInvoice Set AmountExVatFromERP = ROUND(Amount/1.25, 2) where Amount is not null and Amount != 0