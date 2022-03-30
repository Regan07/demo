Alter table [Order]
Add
	OccurOnSpecificDays bit;

Alter table [Order]
DROP COLUMN
	OccurOnEveryDay;