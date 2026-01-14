CREATE TABLE [dbo].[AvaliaTransparencyConfiguration] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [BaseUrl] NVARCHAR(500) NOT NULL,
    [AuthKey] NVARCHAR(500) NOT NULL,
    [TenantId] int NOT NULL
);
