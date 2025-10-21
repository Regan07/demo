-- Migration: Create OrderOverviewIntegrationReference table
-- Date: 2025-10-15
-- Description: Creates table to track integration references for OrderOverview items synced to ERP systems (PowerOffice)

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderOverviewIntegrationReference]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[OrderOverviewIntegrationReference](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [OrderOverviewId] [int] NOT NULL,
        [PowerOfficeId] [nvarchar](50) NULL,
        CONSTRAINT [PK_OrderOverviewIntegrationReference] PRIMARY KEY CLUSTERED 
        (
            [Id] ASC
        ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY]

    -- Create index on OrderOverviewId for faster lookups
    CREATE NONCLUSTERED INDEX [IX_OrderOverviewIntegrationReference_OrderOverviewId] 
    ON [dbo].[OrderOverviewIntegrationReference] ([OrderOverviewId] ASC)
    
    -- Create index on PowerOfficeId for faster lookups
    CREATE NONCLUSTERED INDEX [IX_OrderOverviewIntegrationReference_PowerOfficeId] 
    ON [dbo].[OrderOverviewIntegrationReference] ([PowerOfficeId] ASC)
    WHERE [PowerOfficeId] IS NOT NULL

    PRINT 'Table OrderOverviewIntegrationReference created successfully'
END
ELSE
BEGIN
    PRINT 'Table OrderOverviewIntegrationReference already exists, skipping creation'
END
GO
