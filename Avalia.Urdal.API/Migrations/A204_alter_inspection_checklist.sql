Alter table InspectionChecklist
    Add [IncludeFillAndDrain] bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0)
GO
