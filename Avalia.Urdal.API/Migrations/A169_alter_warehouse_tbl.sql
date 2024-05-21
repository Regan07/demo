ALTER TABLE [Warehouse]
	ADD DepartmentId int;

GO


Update Warehouse Set DepartmentId = IIF([Warehouse].DepartmentIds is not null and [Warehouse].DepartmentIds != '',  JSON_VALUE([Warehouse].DepartmentIds, '$[0]'), null)