INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'productprices_fullaccess'
	FROM UserRole