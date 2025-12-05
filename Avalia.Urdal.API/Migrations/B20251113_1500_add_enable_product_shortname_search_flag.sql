-- Migration to add EnableProductShortNameSearch flag to SystemConfiguration_V2

INSERT INTO [dbo].[SystemConfiguration_V2]
           ([KeyName]
           ,[Value])
     VALUES
           ('EnableProductShortNameSearch', 'false');

GO

-- Update ProcedureMigrations to mark P_SearchForProductBySupplier for re-execution
INSERT INTO [dbo].[ProcedureMigrations]
           ([ProcedureName] ,[IsExecuted]) 
     VALUES 
           ('P_SearchForProductBySupplier.sql', 0);

GO
