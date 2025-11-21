-- Add IsGroupedHoursParent field to OrderOverview table
-- This field marks parent rows that aggregate grouped hours
-- When a parent is invoiced, a new parent row will be created for subsequent hours

ALTER TABLE [OrderOverview] ADD IsGroupedHoursParent BIT NULL;
GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);
