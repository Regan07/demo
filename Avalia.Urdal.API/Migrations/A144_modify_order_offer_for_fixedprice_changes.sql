Alter table [Order]
Add IsFixedPriceOrder bit


Alter table OrderProduct
Add
	IsFixedPriceRow bit,
	AddToFixedPriceRow bit


Alter table OrderOverview
Add
	IsFixedPriceRow bit,
	AddToFixedPriceRow bit


Alter table [Offer]
Add
	IsFixedPriceOffer bit


Alter table OfferProduct
Add
	IsFixedPriceRow bit


Alter table OfferOrderOverview
Add
	IsFixedPriceRow bit

Alter table [Hour]
Add
	AddToFixedPriceRow bit