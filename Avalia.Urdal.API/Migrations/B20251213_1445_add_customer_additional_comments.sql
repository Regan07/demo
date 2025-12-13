IF NOT EXISTS (SELECT * FROM sys.columns WHERE NAME = N'AdditionalComments1' AND object_id = OBJECT_ID(N'dbo.Customer'))
BEGIN
    ALTER TABLE [dbo].[Customer] ADD AdditionalComments1 VARCHAR(MAX) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE NAME = N'AdditionalComments2' AND object_id = OBJECT_ID(N'dbo.Customer'))
BEGIN
    ALTER TABLE [dbo].[Customer] ADD AdditionalComments2 VARCHAR(MAX) NULL;
END
GO
