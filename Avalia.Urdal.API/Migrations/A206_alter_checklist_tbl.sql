ALTER TABLE [CheckList]
	Add IncludeFgasFlexibility bit;

GO

ALTER TABLE [InspectionChecklist]
	Add IncludeFgasFlexibility bit;
	
GO

ALTER TABLE [EquipmentChecklist]
	Add IncludeFgasFlexibility bit;

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0)
GO