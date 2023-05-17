-- AirExtractAndSupply

Alter table AirExtractAndSupply
alter column Qty decimal(18,2);

GO

-- Building

Alter table Building
alter column Hours_Per_Visit decimal(18,2);

Alter table Building
alter column ExpectedCost decimal(18,2);

Alter table Building
alter column ExpectedSale decimal(18,2);

Alter table Building
alter column ExpectedEarning decimal(18,2);

Alter table Building
alter column HoursEstimation decimal(18,2);

Alter table Building
alter column SumEstimation decimal(18,2);

Alter table Building
alter column SumNotifyPercentage decimal(18,2);

Alter table Building
alter column Products_Earning_Percentage decimal(18,2);

Alter table Building
alter column Hours_Earning_Percentage decimal(18,2);

Alter table Building
alter column Hours_Discount decimal(18,2);

Alter table Building
alter column Products_Discount decimal(18,2);

Alter table Building
alter column HourCostPrice decimal(18,2);

Alter table Building
alter column HourSalePrice decimal(18,2);

GO

-- CCSheetItem

Alter table CCSheetItem
alter column OnStock decimal(18,2) NOT NULL;

Alter table CCSheetItem
alter column Counted decimal(18,2);

Alter table CCSheetItem
alter column SalesPrice decimal(18,2);

Go

-- CommonSetting

Alter table CommonSetting
alter column Mininum_Hours decimal(18,2);

Alter table CommonSetting
alter column Default_Break_Hour decimal(18,2);

Go
-- Currency

Alter table Currency
alter column ExchangeRate decimal(18,2) not null;

Go
-- CurrencyRateHistory

Alter table CurrencyRateHistory
alter column ExchangeRate decimal(18,2) NOT NULL;

Go
-- Customer

Alter table Customer
alter column Hours_Discount_Rate decimal(18,2);

Alter table Customer
alter column Supply_Discount_Rate decimal(18,2);

Alter table Customer
alter column BeltsDiscount decimal(18,2);

Alter table Customer
alter column Products_Earning_Percentage decimal(18,2);

Alter table Customer
alter column Hours_Earning_Percentage decimal(18,2);

Alter table Customer
alter column Hours_Discount decimal(18,2);

Alter table Customer
alter column Products_Discount decimal(18,2);

Go
-- CustomerNetPrice

Alter table CustomerNetPrice
alter column SalesPrice decimal(18,2) NOT NULL;

Go
-- DrainFill

Alter table DrainFill
alter column DrainQty decimal(18,2) NOT NULL;

Alter table DrainFill
alter column DrainPrice decimal(18,2) NOT NULL;

Alter table DrainFill
alter column FillQty decimal(18,2) NOT NULL;

Alter table DrainFill
alter column FillPrice decimal(18,2) NOT NULL;

Go

--DiscountGroup
Alter table DiscountGroup
alter column Discount decimal(18,2) NOT NULL;

-- DrainFillHistory

Alter table DrainFillHistory
alter column DrainQty decimal(18,2);

Alter table DrainFillHistory
alter column DrainPrice decimal(18,2);

Alter table DrainFillHistory
alter column FillQty decimal(18,2);

Alter table DrainFillHistory
alter column FillPrice decimal(18,2);


Go
-- Equipment

Alter table Equipment
alter column Refrigerant_Volume decimal(18,2);

Alter table Equipment
alter column Hours_Per_Visit decimal(18,2);

Alter table Equipment
alter column GWP decimal(18,2);

Alter table Equipment
alter column CO2 decimal(18,2);

Alter table Equipment
alter column Leak_Check decimal(18,2);

Alter table Equipment
alter column HourMeter decimal(18,2);

Alter table Equipment
alter column MaxTemperature decimal(18,2);

Alter table Equipment
alter column MinTemperature decimal(18,2);

Alter table Equipment
alter column MaxBattery decimal(18,2);

Alter table Equipment
alter column MinBattery decimal(18,2);

Go

-- Event

Alter table [Event]
alter column EstCost decimal(18,2);