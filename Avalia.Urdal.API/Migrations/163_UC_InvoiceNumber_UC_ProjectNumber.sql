
GO
IF OBJECT_ID('dbo.[UC_ProjectNumber]') IS NOT NULL 
 begin
    ALTER TABLE dbo.[Project] DROP CONSTRAINT UC_ProjectNumber
   end
Go
ALTER TABLE Project
ALTER COLUMN  Number int;
Go
ALTER TABLE Project
ADD CONSTRAINT UC_ProjectNumber UNIQUE (Number); 