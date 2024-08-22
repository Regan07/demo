ALTER TABLE Equipment
	Add HermeticallySealed bit;

GO

ALTER TABLE [ChecklistLeakageOrRepair]
	ADD DrainFillId int, IsDisposal bit;

GO