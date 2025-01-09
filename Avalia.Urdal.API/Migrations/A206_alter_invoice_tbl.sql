Alter table Invoice
Add
	IsPartialCredit bit;

GO

UPDATE Invoice SET IsPartialCredit = 1 WHERE (Invoice_Ref is null OR  invoice.Invoice_Ref = 0) AND [Type] = 2;

GO

Alter table OrderProduct
Add
	RelatedInvoice_OrderOverviewId int;

GO