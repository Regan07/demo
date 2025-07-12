-- Table to store tenant API credentials
CREATE TABLE [dbo].[TenantApiCredential] (
    [Id] INT IDENTITY(1,1) PRIMARY KEY,
    [TenantId] INT NOT NULL,
    [ClientId] NVARCHAR(50) NOT NULL UNIQUE,
    [ClientSecret] NVARCHAR(255) NOT NULL, -- Store encrypted
    [IsActive] BIT NOT NULL DEFAULT 1,
    [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE(),
    [CreatedBy] INT NOT NULL,
    [ExpiresAt] DATETIME NULL,
    [LastUsedAt] DATETIME NULL,
    [UsageCount] BIGINT DEFAULT 0,
    [RateLimitPerHour] INT DEFAULT 1000,
    [AllowedScopes] NVARCHAR(MAX) NULL, -- JSON array of allowed endpoints/scopes
    FOREIGN KEY ([TenantId]) REFERENCES [dbo].[Tenant]([Id])
);
