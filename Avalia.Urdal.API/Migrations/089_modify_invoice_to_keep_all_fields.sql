Alter table Invoice
Add
	CustomerData varchar(max),
	CustomerAddressData varchar(max),
	OurReferenceName varchar(255),
	OrderCustomerData varchar(max),
	ModifiedByName varchar(255),
	CreatedOn datetime,
	CreatedBy int,
	CreatedByName varchar(255),
	CommonSettingData varchar(max);

Alter table InvoiceItem
Add
	ProductNumber varchar(50),
	ProductUnitName varchar(255)

