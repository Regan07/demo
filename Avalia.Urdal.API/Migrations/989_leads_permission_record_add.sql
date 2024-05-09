
INSERT INTO Permission (RoleId, [Action])
SELECT Id, 'leads_full_access' FROM UserRole;
Go

INSERT INTO Permission (RoleId, [Action])
SELECT Id, 'customers_view_others' FROM UserRole;
GO

INSERT INTO Permission (RoleId, [Action])
SELECT Id, 'customers_manage_others' FROM UserRole;
Go