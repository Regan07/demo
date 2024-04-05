Alter table InspectionChecklist
	Add Defect2TotalCount int,
		Defect1TotalCount int
Go

Alter table InspectionHistory
	Add DefectsCount varchar(300)
Go