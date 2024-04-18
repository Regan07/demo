
UPDATE [User]
SET [Employee_DepartmentId] = JSON_VALUE(DepartmentIds, '$[0]')
WHERE LEN(DepartmentIds) - LEN(REPLACE(DepartmentIds, ',', '')) = 0;