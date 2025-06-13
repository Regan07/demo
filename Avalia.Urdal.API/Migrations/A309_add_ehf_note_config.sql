Insert into SystemConfiguration_V2 (KeyName, [Value])
Values
	('IncludeTasksPerformedInEHF', 'false');

GO

INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_GetInvoiceEHFResult.sql' ,0)
GO