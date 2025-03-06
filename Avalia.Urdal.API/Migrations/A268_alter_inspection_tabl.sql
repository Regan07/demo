Alter table Inspection
Add
	IsCorrectedInspection bit default 0,
	SourceForChange varchar(2000),
	ReasonForChange varchar(max);