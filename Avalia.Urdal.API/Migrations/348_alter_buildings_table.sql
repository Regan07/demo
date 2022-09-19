Alter table [Building]
Add
	ExpectedCost real,
	ExpectedSale real,
	ExpectedEarning real,
	HoursEstimation float,
	NotifyWhenHoursReach bit NOT NULL Default 0,
	HoursNotifyPercentage decimal,
	SumEstimation float,
	SumNotifyPercentage decimal,
	NotifyWhenSumReach bit NOT NULL Default 0,
	Products_Earning_Percentage decimal,
	Hours_Earning_Percentage decimal,
	Hours_Discount decimal,
	Products_Discount decimal,
	IsHourlyBased bit NOT NULL Default 0,
	HourCostPrice real,
	HourSalePrice real,
	RoundTrip_Km int;