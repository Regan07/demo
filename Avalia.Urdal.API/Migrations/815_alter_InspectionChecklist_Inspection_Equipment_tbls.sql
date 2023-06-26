Alter table Inspection
	Add isFinalized bit
Go

Alter table InspectionChecklist
	Add DefectCounts int,
		DefectsApproved int
Go