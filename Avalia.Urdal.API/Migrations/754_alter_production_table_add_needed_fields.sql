Alter table [WorkflowState]
	Add IsFirstStep bit NOT NULL DEFAULT(0),
		IsLastStep bit NOT NULL DEFAULT(0),
		Position int;