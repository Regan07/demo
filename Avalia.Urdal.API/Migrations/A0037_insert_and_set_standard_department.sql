INSERT INTO [Department] ([Name], [IsActive], [IsDefault])
     VALUES
           ('Standard', 1 ,0)
GO

/* Update user with setting standard department id */
Update [User] Set DepartmentId = (Select Top(1) Id from Department)
Go

/* Update user with setting standard department id */
Update Warehouse Set DepartmentIds = '[' + CONVERT(VARCHAR, (SELECT TOP 1 Id FROM Department)) + ']'
Go