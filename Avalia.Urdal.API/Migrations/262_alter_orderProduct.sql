Alter table [OrderProduct]
Add
	Supplier_InvoiceId int,
	Supplier_InvoiceNumber varchar(100);

Alter table [OrderOverview]
Add
	Supplier_InvoiceId int,
	Supplier_InvoiceNumber varchar(100);
