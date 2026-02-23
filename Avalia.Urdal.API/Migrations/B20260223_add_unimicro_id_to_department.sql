IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo'
      AND TABLE_NAME   = 'Department'
      AND COLUMN_NAME  = 'UniMicro_Id'
)
BEGIN
    ALTER TABLE [dbo].[Department]
    ADD [UniMicro_Id] INT NULL;
END
