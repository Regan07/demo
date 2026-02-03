-- Add SyncProjectToUni flag to UniMicroConfiguration table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[UniMicroConfiguration]') AND name = 'SyncProjectToUni')
BEGIN
    ALTER TABLE [dbo].[UniMicroConfiguration]
    ADD [SyncProjectToUni] BIT NULL;
END
GO