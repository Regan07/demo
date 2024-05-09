UPDATE [User]

SET DepartmentIds = '['+CONVERT(VARCHAR(MAX), DepartmentId)+']'

WHERE DepartmentId > 0;