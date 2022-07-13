Alter table [Order]
Add
	Hours_Discount float,
	Products_Discount float;

Alter table OrderOverview
Add
	Is_Excluded_From_Invoice bit;