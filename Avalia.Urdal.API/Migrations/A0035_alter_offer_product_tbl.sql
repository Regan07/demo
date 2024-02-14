Alter table OfferOrderOverview
Add
	PackageId int,
	MainPackageId int,
	PaddingIndex int,
	AlignIndex int,
	ZoneValue varchar(50),
	OriginalQty decimal(18,2),
	IsPackage bit default(0);

GO

Alter table OfferProduct
Add
	IsPackage bit default(0),
	HasOnlyContent bit default(0),
	MainPackageId int,
	PackageId int,
	PaddingIndex int,
	OrderIndex int;

GO


UPDATE OfferProduct set IsPackage = 0, HasOnlyContent = 0;

GO

UPDATE OfferOrderOverview set IsPackage = 0, OriginalQty = Qty;

GO