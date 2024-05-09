

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
SELECT p1.[RoleId], 'orders_delete_others'
FROM [dbo].[Permission] p1
WHERE p1.[Action] = 'orders_delete'
AND NOT EXISTS (
    SELECT 1
    FROM [dbo].[Permission] p2
    WHERE p2.[RoleId] = p1.[RoleId]
    AND p2.[Action] = 'orders_delete_others'
)

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
SELECT p1.[RoleId], 'customers_edit_others'
FROM [dbo].[Permission] p1
WHERE p1.[Action] = 'customers_manage_others'
AND NOT EXISTS (
    SELECT 1
    FROM [dbo].[Permission] p2
    WHERE p2.[RoleId] = p1.[RoleId]
    AND p2.[Action] = 'customers_edit_others'
)


INSERT INTO [dbo].[Permission] ([RoleId], [Action])
SELECT p1.[RoleId], 'customers_delete_others'
FROM [dbo].[Permission] p1
WHERE p1.[Action] = 'customers_manage_others'
AND NOT EXISTS (
    SELECT 1
    FROM [dbo].[Permission] p2
    WHERE p2.[RoleId] = p1.[RoleId]
    AND p2.[Action] = 'customers_delete_others'
)

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
SELECT p1.[RoleId], 'leads_edit_others'
FROM [dbo].[Permission] p1
WHERE p1.[Action] = 'leads_manage_others'
AND NOT EXISTS (
    SELECT 1
    FROM [dbo].[Permission] p2
    WHERE p2.[RoleId] = p1.[RoleId]
    AND p2.[Action] = 'leads_edit_others'
)

INSERT INTO [dbo].[Permission] ([RoleId], [Action])
SELECT p1.[RoleId], 'leads_delete_others'
FROM [dbo].[Permission] p1
WHERE p1.[Action] = 'leads_manage_others'
AND NOT EXISTS (
    SELECT 1
    FROM [dbo].[Permission] p2
    WHERE p2.[RoleId] = p1.[RoleId]
    AND p2.[Action] = 'leads_delete_others'
)

