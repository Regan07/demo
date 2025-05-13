Alter table [Contact]
	Add Building_Ids varchar(2000);



INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetInspectionDetailView.sql' ,0);