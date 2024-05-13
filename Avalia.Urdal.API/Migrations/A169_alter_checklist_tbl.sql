ALTER TABLE [CheckList]
	ADD 
		EnableVersion bit,
		VersionDate datetime,
		VersionDocumentNumber varchar(255),
		VersionNumber varchar(100);