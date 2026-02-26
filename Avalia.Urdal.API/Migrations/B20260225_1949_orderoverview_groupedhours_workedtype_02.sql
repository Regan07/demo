IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo'
      AND TABLE_NAME   = 'OrderOverview'
      AND COLUMN_NAME  = 'HourWorkType'
)
BEGIN
    ALTER TABLE [dbo].[OrderOverview]
    ADD [HourWorkType] INT NULL;
END

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo'
      AND TABLE_NAME   = 'WorkType'
      AND COLUMN_NAME  = 'ExcludeFromVerkstedsmateriel'
)
BEGIN
    ALTER TABLE [dbo].[WorkType]
    ADD [ExcludeFromVerkstedsmateriel] BIT NULL;
END

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);