INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT [RoleId], 'orders_edit_others'
	FROM [dbo].[Permission]
WHERE [Action] = 'orders_edit'
Go 

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
	SELECT [RoleId], 'orders_view_others'
	FROM [dbo].[Permission]
WHERE [Action] = 'orders_view'
Go