
CREATE TABLE [dbo].[ChecklistReading] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ShiftId] INT NOT NULL,
    [ChecklistId] INT NOT NULL,
    [CheckpointId] VARCHAR(255) NOT NULL,
    [Module] VARCHAR(255) NOT NULL,
    [CreatedAt] DATETIME NOT NULL,
    [ReadingValue] DECIMAL(18, 2) NOT NULL, 
    CONSTRAINT [PK_ChecklistReading] PRIMARY KEY CLUSTERED ([Id] ASC)
        WITH (
            PAD_INDEX = OFF, 
            STATISTICS_NORECOMPUTE = OFF, 
            IGNORE_DUP_KEY = OFF, 
            ALLOW_ROW_LOCKS = ON, 
            ALLOW_PAGE_LOCKS = ON
        ) ON [PRIMARY]
) ON [PRIMARY];
GO
