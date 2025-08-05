CREATE TABLE [dbo].[OrderIntegrationReference] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [OrderNumber] INT NOT NULL,
    [Tripletex_Project_Id] NVARCHAR(50) NULL,
    [Tripletex_Project_Url] NVARCHAR(255) NULL,
    [CreatedAt] DATETIME NULL,
    [UpdatedAt] DATETIME NULL
);
