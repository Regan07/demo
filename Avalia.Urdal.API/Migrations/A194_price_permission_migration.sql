INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'productprices_full_access'
	FROM UserRole