-- Add sync flags to UniMicroConfiguration table
ALTER TABLE [dbo].[UniMicroConfiguration]
ADD [SyncOrderToUni] BIT NULL,
    [SyncHoursToUni] BIT NULL;
GO

-- Set default value for SyncOrderToUni to match current functionality
UPDATE [dbo].[UniMicroConfiguration]
SET [SyncOrderToUni] = 1
WHERE [SyncOrderToUni] IS NULL;
GO

-- Add UniMicroId field to HourIntegrationReference table
ALTER TABLE [dbo].[HourIntegrationReference]
ADD [UniMicroId] NVARCHAR(255) NULL;
GO
