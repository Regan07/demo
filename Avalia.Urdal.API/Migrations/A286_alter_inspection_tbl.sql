ALTER TABLE Inspection
	 Add IsHidden bit;
GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateInspections.sql' ,0)
GO