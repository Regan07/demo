CREATE OR ALTER   PROCEDURE [dbo].[P_GetProvisionReport]

@orderIds varchar(max),
@departmentIds varchar(max),
@employeeIds varchar(max),
@dateFrom datetime,
@dateTill datetime,
@kickbackOnly int

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	SELECT 
		[OrderOverview].Id AS ItemId
		, [Order].Id AS OrderId
		, [Order].Name AS OrderName
		, [Order].Number AS OrderNumber
		, [Order].DepartmentId AS OrderDepartmentId
		, OrderDepartment.Name AS OrderDepartment
		, [Order].Status AS OrderStatus
		, [Order].Created_On
		, [User].Id AS EmployeeId
		, [User].Name AS EmployeeName
		, EmployeeDepartment.Name AS EmployeeDepartment
		, [OrderOverview].Product_Id AS ProductId
		, [OrderOverview].Description AS ProductName
		, [OrderOverview].Number AS ProductNumber
		, [OrderOverview].Qty
		, [OrderOverview].Net_Price
		, [OrderOverview].Sum_Ex_Vat
		, [OrderOverview].EmployeeKickback
		, [OrderOverview].Created_On AS Item_Created_On
	FROM [Order]
	JOIN [OrderOverview] ON [OrderOverview].Order_Id = [Order].Id
	LEFT JOIN [User] ON [User].Id = [OrderOverview].Created_By
	LEFT JOIN [Department] AS OrderDepartment ON OrderDepartment.Id = [Order].DepartmentId
	LEFT JOIN [Department] AS EmployeeDepartment ON EmployeeDepartment.Id= [User].Employee_DepartmentId
	WHERE (@orderIds = '' OR ([Order].Id IN (SELECT value FROM OPENJSON(@orderIds))))
	AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds))))
	AND (@employeeIds = '' OR ([OrderOverview].Created_By IN (SELECT value FROM OPENJSON(@employeeIds))))
	AND ([OrderOverview].Created_On >= @dateFrom OR @dateFrom IS NULL)
	AND ([OrderOverview].Created_On <= @dateTill OR @dateTill IS NULL)
	AND (@kickbackOnly = 0 OR (@kickbackOnly = 1 AND [OrderOverview].EmployeeKickback IS NOT NULL AND [OrderOverview].EmployeeKickback > 0))

EXEC sp_recompile P_GetProvisionReport

END