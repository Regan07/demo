--sql query to make HubspotId nullable in CustomerIntegrationReference
ALTER TABLE [dbo].[CustomerIntegrationReference]
ALTER COLUMN [HubspotId] NVARCHAR(80) NULL;
