ALTER TABLE [SystemConfiguration]
	ADD IsGenerateProjectNumber bit NOT NULL DEFAULT(0);

GO

UPDATE [SystemConfiguration] set  IsGenerateProjectNumber = 1;

GO