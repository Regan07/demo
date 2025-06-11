--Add new field to CustomerIntegrationReference named "AvaliaTransparencyId" of type INT and set it to NULL
ALTER TABLE [dbo].[CustomerIntegrationReference]
	ADD [AvaliaTransparencyId] INT NULL;