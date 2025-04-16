INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'contacts_full_access'
	FROM UserRole;