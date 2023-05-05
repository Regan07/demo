Alter table SalesAccount
Add
	RelatedVatCodes varchar(max)

Go

Alter table ProductTax
Add
	Title varchar(50),
	VatCode int