Alter table [Order]
Add
	HoursEstimation float,
	NotifyWhenHoursReach bit NOT NULL Default 0,
	HoursNotifyPercentage decimal,
	SumEstimation float,
	SumNotifyPercentage decimal,
	NotifyWhenSumReach bit NOT NULL Default 0;



Alter table Project
Add
	HoursEstimation float,
	NotifyWhenHoursReach bit NOT NULL Default 0,
	HoursNotifyPercentage decimal,
	SumEstimation float,
	SumNotifyPercentage decimal,
	NotifyWhenSumReach bit NOT NULL Default 0;