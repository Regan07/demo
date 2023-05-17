-- GrossMargin
Alter table GrossMargin
alter column Gross_Margin decimal(18,2) NOT NULL;

Go

-- Hour
Alter table [Hour]
alter column Amount decimal(18,2);

Alter table [Hour]
alter column Break_Hr decimal(18,2);

Alter table [Hour]
alter column To_Invoice decimal(18,2);

Go

-- InternalEquipment
Alter table InternalEquipment
alter column Refrigerant_Volume decimal(18,2);

Alter table InternalEquipment
alter column Hours_Per_Visit decimal(18,2);

Alter table InternalEquipment
alter column GWP decimal(18,2);

Alter table InternalEquipment
alter column CO2 decimal(18,2);

Alter table InternalEquipment
alter column Leak_Check decimal(18,2);

Alter table InternalEquipment
alter column HourMeter decimal(18,2);

Go

-- Invoice
Alter table Invoice
alter column CustomerSupplyDiscountRate decimal(18,2);

Go

-- OfferProduct
Alter table OfferProduct
alter column Qty decimal(18,2) NOT NULL;

Alter table OfferProduct
alter column Price decimal(18,2);

Alter table OfferProduct
alter column Cost decimal(18,2);

Go

-- Order
Alter table [Order]
alter column HourCostPrice decimal(18,2);

Alter table [Order]
alter column HourSalePrice decimal(18,2);

Alter table [Order]
alter column Hours_Discount decimal(18,2);

Alter table [Order]
alter column Products_Discount decimal(18,2);

Alter table [Order]
alter column HoursEstimation decimal(18,2);

Alter table [Order]
alter column RoundTrip_Km decimal(18,2);

Alter table [Order]
alter column ExpectedCost decimal(18,2);

Alter table [Order]
alter column ExpectedSale decimal(18,2);

Alter table [Order]
alter column ExpectedEarning decimal(18,2);

Alter table [Order]
alter column BalanceCost decimal(18,2);

Alter table [Order]
alter column BalanceSale decimal(18,2);

Go

-- OrderBalance
Alter table OrderBalance
alter column Cost decimal(18,2);

Alter table OrderBalance
alter column Sale decimal(18,2);

Go

-- OrderMaterialStockPickTrack
Alter table OrderMaterialStockPickTrack
alter column QtyPicked decimal(18,2) NOT NULL;

Go

-- OrderRentalEquipmentProduct
Alter table OrderRentalEquipmentProduct
alter column Qty decimal(18,2);

Go