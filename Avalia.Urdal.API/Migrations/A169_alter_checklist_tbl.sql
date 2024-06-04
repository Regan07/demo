ALTER TABLE [CheckList]
	ADD 
		EnableVersion bit,
		VersionDate datetime,
		VersionDocumentNumber varchar(255),
		VersionNumber varchar(100);

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0)
GO
