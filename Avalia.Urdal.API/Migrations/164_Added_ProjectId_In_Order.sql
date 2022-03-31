Go
 IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'Project_Id'
          AND Object_ID = Object_ID(N'Order'))
BEGIN
ALTER TABLE [Order]
ADD Project_Id int null

END

