Alter table [Order]
Add
	Hours_Estimation float,
	NotifyWhenHoursReach bit NOT NULL Default 0,
	HoursNotifyPercentage decimal,
	Sum_Estimation float,
	SumNotifyPercentage decimal,
	NotifyWhenSumReach bit NOT NULL Default 0;



Alter table Project
Add
	Hours_Estimation float,
	NotifyWhenHoursReach bit NOT NULL Default 0,
	HoursNotifyPercentage decimal,
	Sum_Estimation float,
	SumNotifyPercentage decimal,
	NotifyWhenSumReach bit NOT NULL Default 0;