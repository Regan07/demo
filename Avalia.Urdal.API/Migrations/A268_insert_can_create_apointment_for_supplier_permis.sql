INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'appointments_create_for_suppliers'
	FROM UserRole