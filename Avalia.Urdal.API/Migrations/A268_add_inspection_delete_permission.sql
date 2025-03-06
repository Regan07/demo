INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'inspection_delete_others'
	FROM UserRole;

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT UserRole.Id, 'inspection_delete'
	FROM UserRole;


