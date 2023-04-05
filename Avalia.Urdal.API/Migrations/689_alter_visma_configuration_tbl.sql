Alter table [VismaBusinessApiConfiguration]
Add
	DebitAccount int,
	CreditAccount int,
	InvoiceVoucherSeriesNo int,
	CreditNoteVoucherSeriesNo int,
	InvoiceVoucherType int,
	InvoiceVoucherName varchar(255),
	CreditNoteVoucherType int,
	CreditNoteVoucherName varchar(255),
	CurrencyNo int;