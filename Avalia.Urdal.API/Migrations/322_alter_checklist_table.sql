Alter table CheckList
Add
	IsMachineServiceChecklist bit NOT NULL Default 0,
	ChecklistHeader varchar(MAX),
	ChecklistFooter varchar(MAX);