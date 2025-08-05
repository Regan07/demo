ALTER TABLE WorkType
	ADD ExcludeFromTimeBank bit default 0;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetHoursWithFiltersForReport.sql' ,0)
GO