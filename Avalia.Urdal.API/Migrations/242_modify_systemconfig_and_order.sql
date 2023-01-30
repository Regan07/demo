Alter table SystemConfiguration
Add
	HourEnterStyle int


Alter table [Order]
Add
	IsHourlyBased bit,
	HourCostPrice real,
	HourSalePrice real