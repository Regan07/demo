ALTER TABLE [OrderOverview]
	ADD IsPackedAndStockAdjusted bit;

GO

UPDATE [Translation] set [En_Value] = 'Do you want to put product back to stock?', [No_Value] = 'Do you want to put product back to stock?', [Po_Value] = 'Do you want to put product back to stock?', [Sw_Value] = 'Do you want to put product back to stock?' WHERE [SectionKey] = 'orderOverview' AND [Key] = 'sureToPutBackStock';

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetOrderOverview.sql' ,0)
GO
