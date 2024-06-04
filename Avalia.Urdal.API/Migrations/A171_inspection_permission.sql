INSERT INTO Permission (RoleId, [Action])
SELECT Id, 'inspection_full_access' FROM UserRole WHERE Id IN (1, 2);
Go
