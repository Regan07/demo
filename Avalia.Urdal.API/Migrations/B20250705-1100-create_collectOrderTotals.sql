USE [digitooltesting_avalia_Avalia_NO]
GO
/****** Object:  StoredProcedure [dbo].[P_CollectOrderTotals]    Script Date: 06/07/2025 16:18:24 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[P_CollectOrderTotals]
	-- Add the parameters for the stored procedure here
	@OrderId INT = NULL,
	@DaysBackInTime INT = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

DECLARE @OrderIds TABLE (Order_Id INT);

IF @OrderId IS NULL
BEGIN
	-- Insert the results of the query into the table variable
	IF @DaysBackInTime IS NULL
	BEGIN
		INSERT INTO @OrderIds (Order_Id)
		SELECT Id as Order_Id FROM [Order];
	END
	ELSE
	BEGIN
		INSERT INTO @OrderIds (Order_Id)
		SELECT Id as Order_Id FROM [Order]
		WHERE [Updated_On]  >= DATEADD(DAY, - @DaysBackInTime, GETDATE())
		UNION 
		SELECT [Order_Id] FROM [dbo].[OrderOverview]
		WHERE Modified_On >= DATEADD(DAY, - @DaysBackInTime, GETDATE());
	END
END
ELSE
BEGIN
	INSERT INTO @OrderIds (Order_Id)
	VALUES (@OrderId);
END

MERGE INTO WRepOrderTotals AS TargetTable
USING (
	SELECT C.CustomerName, OrderTotals.*, 
		U.*, OSL.*, 
		Invoiced + CreditedAmount AS TotalInvoiced,
		IIF(FixedPriceOrder = 1, 
				BudgetFixedPrice + Addon - CalculatedCost - AddonCost, 
				ToInvoice - CalculatedCost - AddonCost) AS DB,
		--ToInvoice - CalculatedCost - AddonCost AS DB, 
		IIF(FixedPriceOrder = 1, 
				IIF((BudgetFixedPrice + Addon) <> 0, ROUND((BudgetFixedPrice + Addon - CalculatedCost - AddonCost)/(BudgetFixedPrice + Addon) *100, 2), 100), 
				IIF(ToInvoice <> 0, ROUND((ToInvoice - CalculatedCost - AddonCost)/ToInvoice *100, 2), 100)) AS DG,
		--IIF(ToInvoice <>0, ROUND((ToInvoice - CalculatedCost - AddonCost)/ToInvoice *100, 2), 100) AS DG, 
		IIF(FixedPriceOrder = 1, 
				IIF((BudgetFixedPrice + Addon) <> 0, ROUND(IIF(Invoiced + CreditedAmount < 0, 0, Invoiced + CreditedAmount)/(BudgetFixedPrice + Addon) *100 ,2 ), 100), 
				IIF(ToInvoice <> 0, ROUND(IIF(Invoiced + CreditedAmount < 0, 0, Invoiced + CreditedAmount)/ToInvoice *100 ,2 ), 100)) AS InvoicedPST,
				ISNULL(C1.[CurrencyId],'') AS CurrencyId, ISNULL(C1.CurrencyName,'NOK') AS CurrencyName,
		--IIF(ToInvoice <> 0, ROUND(IIF(Invoiced + CreditedAmount < 0, 0, Invoiced + CreditedAmount)/ToInvoice *100 ,2 ), 100) AS InvoicedPST,
		GETDATE() AS UpdatedOn
	FROM (
		SELECT id, Number, Status as OrderStatus, CustomerId, DepartmentId, PowerOfficeDepartmentCodeId, 
			ProjectLead_Id,
			ISNULL(CAST(StartDate AS DATE),'') AS StartDate, 
			ISNULL(CAST(EndDate AS DATE),'') AS EndDate,
			ISNULL(CAST(OrderDate AS DATETIME),'') AS OrderDate,
			ISNULL(CAST(Created_On AS DATETIME),'') AS CreatedOn,
			ISNULL(Name, '') AS OrderName, 
			ISNULL([InvoiceCurrencyId], '') AS [InvoiceCurrencyId], 
			IIF(IsFixedPriceOrder =1, 1,0) AS FixedPriceOrder,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT TOP(1) [Sum_Ex_Vat] FROM [OrderOverview] WHERE IsFixedPriceRow = 1 and Order_Id = [Order].Id),
				ISNULL([Order].ExpectedSale,0)), 0) AS BudgetFixedPrice,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT TOP(1) Cost FROM [OrderOverview] WHERE IsFixedPriceRow = 1 and Order_Id = [Order].Id),
				ISNULL([Order].ExpectedCost,0)), 0) AS BudgetFixedCost,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT 
					COALESCE((SELECT TOP(1) [Sum_Ex_Vat] 
							FROM [OrderOverview] 
							WHERE IsFixedPriceRow = 1 AND Order_Id = [Order].Id), 0) 
					+ 
					COALESCE((SELECT SUM([Sum_Ex_Vat]) 
							FROM [OrderOverview] 
							WHERE Order_Id = [Order].Id 
							AND (IsFixedPriceRow = 0 OR IsFixedPriceRow IS NULL) 
							AND (AddToFixedPriceRow = 0 OR AddToFixedPriceRow IS NULL) 
							AND ([PackageId] = 0 OR [PackageId] is null)
							AND ISNULL(Parent_Row,0) = 0), 0)),
				(SELECT SUM([Sum_Ex_Vat]) 
					FROM [OrderOverview] 
					WHERE ([Is_Excluded] = 0 OR [Is_Excluded] is null) 
							AND ([Is_Excluded_From_Invoice] = 0 OR [Is_Excluded_From_Invoice] is null) 
							AND (Is_Akonto = 0 OR Is_Akonto is null) 
							AND ISNULL(Parent_Row,0) = 0
							and Order_Id = [Order].Id)
				), 0) AS ToInvoice,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT TOP(1) [Cost] FROM [OrderOverview] WHERE IsFixedPriceRow = 1 and Order_Id = [Order].Id),
				(SELECT SUM([Cost]) 
					FROM [OrderOverview] 
					WHERE ([Is_Excluded] = 0 OR [Is_Excluded] is null) 
							-- AND ([Is_Excluded_From_Invoice] = 0 OR [Is_Excluded_From_Invoice] is null) 
							and Order_Id = [Order].Id
							AND ISNULL(Parent_Row,0) = 0)
				), 0) AS CalculatedCost,
			ISNULL((Select SUM(Total_sum) from Invoice Where Type = 1 and Order_Id = [Order].Id) ,0) + 
			ISNULL((Select SUM(Sale) from [OrderBalance] Where [OrderId] = [Order].Id) ,0) AS Invoiced,
			ISNULL((Select SUM(Total_sum) from Invoice Where Type = 2 and Order_Id = [Order].Id) ,0) AS CreditedAmount,
			ISNULL(
				(SELECT 0-SUM([Sum_Ex_Vat]) 
					FROM [OrderOverview] 
					WHERE Order_Id = [Order].Id and [Invoice_Id] is not null AND Is_Akonto = 1)
				, 0) AS Akonto,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT SUM([Sum_Ex_Vat]) 
					FROM [OrderOverview] 
					WHERE Order_Id = [Order].Id AND 
						(IsFixedPriceRow = 0 OR IsFixedPriceRow is null) AND 
						([AddToFixedPriceRow] = 0 OR [AddToFixedPriceRow] is null) AND 
						Parent_Row is null AND ISNULL(Is_Akonto,0) <> 1 AND
						([PackageId] = 0 OR [PackageId] is null)),
				0
				), 0) AS Addon, --tillegg
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT SUM([Cost]) 
					FROM [OrderOverview] 
					WHERE Order_Id = [Order].Id 
					AND (IsFixedPriceRow = 0 OR IsFixedPriceRow is null)
					AND ([AddToFixedPriceRow] = 0 OR [AddToFixedPriceRow] is null) 
					AND Parent_Row is null AND ([PackageId] = 0 OR [PackageId] is null)),
				0
				), 0) AS AddonCost,
			ISNULL(IIF([Order].IsFixedPriceOrder =1, 
				(SELECT TOP(1) [Sum_Ex_Vat] FROM [OrderOverview] WHERE ([Is_Excluded] = 1 OR [Is_Excluded_From_Invoice] = 1) and Order_Id = [Order].Id),
				(SELECT SUM([Sum_Ex_Vat]) FROM [OrderOverview] WHERE ([Is_Excluded] = 1 OR [Is_Excluded_From_Invoice] = 1) and Order_Id = [Order].Id)
				), 0) AS Excluded,
			ISNULL((SELECT SUM(Amount) FROM [Hour]
				WHERE State <> 'not_delivered' and Order_Id = [Order].Id
				GROUP BY Order_Id), 0) AS LoggedHours,
			ISNULL((SELECT SUM(To_Invoice) FROM [Hour]
				WHERE State <> 'not_delivered' and Order_Id = [Order].Id
				GROUP BY Order_Id), 0) AS HoursToInvoice,
			ISNULL((SELECT Name FROM Department D
				WHERE D.Id = [Order].DepartmentId), 0) AS DepartmentName,
			ISNULL((SELECT Name FROM PowerOfficeDepartmentCode POD
				WHERE POD.Id = [Order].PowerOfficeDepartmentCodeId), 0) AS PODepartmentName,
			ISNULL((SELECT ExchangeRate FROM [Currency]
					WHERE Id = (SELECT TOP(1) Id FROM [Currency] 
								WHERE CurrencyId = [Order].[InvoiceCurrencyId] and 
									ValidFrom <= ISNULL([Order].StartDate,GETDATE()) ORDER BY ValidFrom desc)), 1) AS ExchangeRate
		FROM [Order] 
		WHERE [Order].Id IN (SELECT Order_Id FROM @OrderIds)
	) AS OrderTotals
	LEFT JOIN (SELECT Id AS CustId, Name as CustomerName FROM Customer) C ON C.CustId = OrderTotals.CustomerId 
	LEFT JOIN (SELECT Id AS UserId, Name as EmployeeName FROM [User]) U ON U.UserId = OrderTotals.ProjectLead_Id
	LEFT JOIN (SELECT Id AS StatusId, Name as OrderStatusLabel FROM [OrderStatusList]) OSL ON OSL.StatusId = OrderTotals.OrderStatus
	LEFT JOIN (SELECT Id AS CurrencyId, Name as CurrencyName FROM CurrencyList) C1 ON C1.CurrencyId = OrderTotals.[InvoiceCurrencyId] 
	) AS SourceTable
	ON TargetTable.Id = SourceTable.Id
	WHEN MATCHED THEN
	UPDATE SET
		TargetTable.[CustomerId] = SourceTable.[CustomerId],
		TargetTable.[UserId] = SourceTable.[UserId],
		TargetTable.[EmployeeName] = SourceTable.[EmployeeName],
		TargetTable.[Number] = SourceTable.Number,
		TargetTable.[OrderName]  = SourceTable.[OrderName],
		TargetTable.[CustomerName] = SourceTable.CustomerName,
		TargetTable.[StartDate] = SourceTable.[StartDate],
		TargetTable.[EndDate] = SourceTable.[EndDate],
		TargetTable.[OrderDate] = SourceTable.[OrderDate],
		TargetTable.[CreatedOn] = SourceTable.[CreatedOn],
		TargetTable.[OrderStatus] = SourceTable.[OrderStatus],
		TargetTable.[OrderStatusLabel] = SourceTable.[OrderStatusLabel],
		TargetTable.[FixedPriceOrder] = SourceTable.[FixedPriceOrder],
		TargetTable.[BudgetOrFixedPrice] = SourceTable.[BudgetFixedPrice],
		TargetTable.[BudgetFixedCost] = SourceTable.[BudgetFixedCost],		
		TargetTable.[ToInvoice] = SourceTable.[ToInvoice],
		TargetTable.[CalculatedCost] = SourceTable.[CalculatedCost],
		TargetTable.[Invoiced] = SourceTable.[Invoiced],
		TargetTable.[CreditedAmount] = SourceTable.[CreditedAmount],
		TargetTable.[Akonto] = SourceTable.[Akonto],
		TargetTable.[Addon] = SourceTable.[Addon],
		TargetTable.[AddonCost] = SourceTable.[AddonCost],
		TargetTable.[Excluded] = SourceTable.[Excluded],
		TargetTable.[TotalInvoiced] = SourceTable.[TotalInvoiced],
		TargetTable.[CurrencyId] = SourceTable.[CurrencyId],
		TargetTable.[CurrencyName] = SourceTable.[CurrencyName],
		TargetTable.[ExchangeRate] = SourceTable.[ExchangeRate],
		TargetTable.[DB] = SourceTable.[DB],
		TargetTable.[DG] = SourceTable.[DG],
		TargetTable.[InvoicedPst] = SourceTable.InvoicedPST,
		TargetTable.[LoggedHours] = SourceTable.[LoggedHours],
		TargetTable.HoursToInvoice = SourceTable.HoursToInvoice,
		TargetTable.[Dep_Id] = SourceTable.DepartmentId,
		TargetTable.DepartmentName = SourceTable.DepartmentName,
		TargetTable.[PODep_Id] = SourceTable.PowerOfficeDepartmentCodeId,
		TargetTable.PODepartmentName = SourceTable.PODepartmentName,
		TargetTable.UpdatedOn = SourceTable.UpdatedOn

	WHEN NOT MATCHED BY TARGET THEN
		INSERT 
				(Id
				,[CustomerId]
				,[UserId]
				,[EmployeeName]
				,[Number]
				,[OrderName]
				,[CustomerName]
				,[StartDate]
				,[EndDate]
				,[OrderDate]
				,[CreatedOn]
				,[OrderStatus]
				,[OrderStatusLabel]
				,[FixedPriceOrder]
				,[BudgetOrFixedPrice]
				,[ToInvoice]
				,[CalculatedCost]
				,[Invoiced]
				,[CreditedAmount]
				,[Akonto]
				,[Addon]
				,[AddonCost]
				,[Excluded]
				,[TotalInvoiced]
				,[CurrencyId]
				,[CurrencyName]
				,[ExchangeRate]
				,[DB]
				,[DG]
				,[InvoicedPst]
				,[LoggedHours]
				,[HoursToInvoice]
				,[Dep_Id]
				,DepartmentName
				,[PODep_Id]
				,PODepartmentName
				,UpdatedOn)
			VALUES
				(SourceTable.Id, SourceTable.[CustomerId], SourceTable.[UserId], SourceTable.[EmployeeName], SourceTable.Number, SourceTable.[OrderName], SourceTable.CustomerName, 
					SourceTable.[StartDate],SourceTable.[EndDate],SourceTable.[OrderDate],SourceTable.[CreatedOn],
					SourceTable.[OrderStatus], SourceTable.[OrderStatusLabel], SourceTable.[FixedPriceOrder], SourceTable.[BudgetFixedPrice], SourceTable.[ToInvoice], 
					SourceTable.[CalculatedCost],
					SourceTable.[Invoiced], SourceTable.[CreditedAmount], SourceTable.[Akonto], SourceTable.[Addon], SourceTable.[AddonCost], SourceTable.[Excluded],
					SourceTable.[TotalInvoiced], SourceTable.[CurrencyId], SourceTable.[CurrencyName], SourceTable.[ExchangeRate], SourceTable.[DB], SourceTable.[DG], SourceTable.InvoicedPST, 
					SourceTable.[LoggedHours], SourceTable.HoursToInvoice,
					SourceTable.DepartmentId, SourceTable.DepartmentName,SourceTable.PowerOfficeDepartmentCodeId, SourceTable.PODepartmentName, UpdatedOn);
END