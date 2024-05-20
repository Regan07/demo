﻿
ALTER TABLE [CheckList]
	ADD 
		CertificateNumber varchar(255);

GO


INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) VALUES ('P_PaginateModuleChecklists.sql' ,0)
GO
