ALTER PROCEDURE [dbo].[P_GetProjectsBudgetDashboardOverview]
	-- Add the parameters for the stored procedure here
	@year int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @validProjectIds AS TABLE (Id int);
		Insert into @validProjectIds(id) (Select [Project].Id From [Project] Where Project.BudgetType = 'quarterly' Group By(Project.Id));

	DECLARE @validOrderIds AS TABLE (Id int);
		Insert into @validOrderIds(id) (Select Id From [Order] where [Order].Project_Id IN (select Id from @validProjectIds));

	-- Budget total of the year
	Select SUM(NewSales) AS NewSales
			,SUM(RestFromLastYear) AS RestFromLastYear
			,SUM(Quarter1) As Quarter1
			,SUM(Quarter2) As Quarter2
			,SUM(Quarter3) As Quarter3
			,SUM(Quarter4) As Quarter4
			,SUM(RestSales) As RestSales
			,SUM(Quarter1_Difference) As Quarter1_Difference
			,SUM(Quarter2_Difference) As Quarter2_Difference
			,SUM(Quarter3_Difference) As Quarter3_Difference
			,SUM(Quarter4_Difference) As Quarter4_Difference
	from [Budget] where Budget.Year = @year and Budget.ProjectId In (select Id from @validProjectIds)

	-- Invoice total of the year
	SELECT 
		DATEPART(QUARTER, Invoice.Invoice_Date) AS Quarter,
		SUM(Invoice.Total_Sum) AS QuarterTotalValue
	FROM 
		[Invoice] Where Invoice.Order_Id IN (select Id from @validOrderIds) AND YEAR(Invoice_Date) = @year
	GROUP BY 
		DATEPART(QUARTER, Invoice.Invoice_Date)

	-- Total costs from orderoverview
	Select 
		DATEPART(QUARTER, Created_On) AS Quarter,
		SUM(Cost) AS QuarterTotalValue
	from OrderOverview
	Where Order_Id IN (select Id from @validOrderIds) AND Entry_Type IN (1,2) AND (Parent_Row is null OR Parent_Row = 0) AND YEAR(Created_On) = @year
	GROUP BY 
		DATEPART(QUARTER, Created_On)

	-- Total costs from hours which are not added to overview yet

	-- Declare the variable to be used.
	DECLARE @hourCostFromEmployee bit;

	Set @hourCostFromEmployee = (Select Top(1) Get_Hour_Cost_From_Employee from SystemConfiguration)

	Select
		DATEPART(QUARTER, [Hour].Start_Date) AS Quarter,
		Sum(([Hour].To_Invoice * (Case
			When @hourCostFromEmployee = 1 Then U.Cost_Per_Hour
			-- When O.IsHourlyBased = 1 Then O.HourCostPrice
			Else WT.Price
		End))) AS QuarterTotalValue
	from [Hour]
	Left Join [User] as U ON U.Id = Hour.User_Id
	Left Join [Order] as O ON O.Id = Hour.Order_Id
	Left Join [WorkType] as WT ON WT.Id = Hour.Work_Id
	Where 
	Hour.Order_Id IN (select Id from @validOrderIds) AND YEAR(Start_Date) = @year
	AND Hour.Id NOT IN (
		Select [OrderOverview].Entry_Id from OrderOverview where Order_Id IN (select Id from @validOrderIds) AND Entry_Type = 2 AND (Parent_Row is null OR Parent_Row = 0) AND YEAR(Created_On) = @year
	)
	GROUP BY 
		DATEPART(QUARTER, Hour.Start_Date)

EXEC sp_recompile P_GetProjectsBudgetDashboardOverview

END