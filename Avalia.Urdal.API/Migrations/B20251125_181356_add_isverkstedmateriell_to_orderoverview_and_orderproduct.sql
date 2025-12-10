-- Add IsWorkshopMaterial flag to OrderOverview table
-- This flag is used to identify verkstedmateriell products for surcharge calculation
-- When set to true, the system will apply percentage-based surcharge calculation
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderOverview]') AND name = 'IsWorkshopMaterial')
BEGIN
    ALTER TABLE [dbo].[OrderOverview]
    ADD IsWorkshopMaterial BIT NULL DEFAULT 0;
END
GO

-- Add IsWorkshopMaterial flag to OrderProduct table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[OrderProduct]') AND name = 'IsWorkshopMaterial')
BEGIN
    ALTER TABLE [dbo].[OrderProduct]
    ADD IsWorkshopMaterial BIT NULL DEFAULT 0;
END
GO