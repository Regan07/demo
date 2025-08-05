Alter table OfferOrderOverview
Add
	[CheckListFormId] varchar(1000),
	[CheckListRowId] varchar(1000);

GO
Alter table OfferProduct
Add
	ProductNumber varchar(2000),
	[CheckListFormId] varchar(1000),
	[CheckListRowId] varchar(1000);

alter table OfferChecklist
Add
	[ShowWarningForOverview] bit,
	[OrderOverviewProducts] varchar(max);

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0);