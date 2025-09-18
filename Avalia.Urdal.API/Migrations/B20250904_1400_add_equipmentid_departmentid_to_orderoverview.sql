-- Migration: Add EquipmentId and DepartmentId to OrderOverview table
-- Description: Add new foreign key fields EquipmentId and DepartmentId to OrderOverview for better tracking and organization

ALTER TABLE [dbo].[OrderOverview] 
    ADD [EquipmentIdForPO] INT NULL,
      [DepartmentIdForPO] INT NULL;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0);

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetInvoiceItemsForERPSync.sql' ,0);