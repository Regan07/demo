ALTER PROCEDURE [dbo].[P_GetOrderOverviewSaleReport]

@saleAccountIds varchar(max),
@powerofficeDepartmentCodeIds varchar(max),
@dateFrom datetime,
@dateTill datetime,
@groupByDepartment int,
@splitByInvoice int

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

Select  
    Results2.SaleAccountId,
    Results2.InvoiceId,
	Results2.TotalCost,
    Results2.Total_Sum_Ex_Vat,
    Results2.Total_Sum_Incl_vat,
    Results2.Order_PowerOfficeDepartmentCodeId,
	[Invoice].Number As InvoiceNumber,
    [SalesAccount].Name As saleaccountname,
    [SalesAccount].AccountNumber As saleaccountnumber,
	[PowerOfficeDepartmentCode].Name AS PowerOfficeDepartment_Name,
	[PowerOfficeDepartmentCode].Code AS PowerOfficeDepartment_Code
    from(SELECT 
			CASE 
				WHEN @groupByDepartment = 1 THEN results.Order_PowerOfficeDepartmentCodeId
				ELSE 0
			END AS Order_PowerOfficeDepartmentCodeId,
			CASE 
				WHEN @splitByInvoice = 1 THEN results.InvoiceId
				ELSE 0
			END AS InvoiceId,
			results.SaleAccountId,
			SUM(results.Sum_Ex_Vat) AS Total_Sum_Ex_Vat,
			SUM(results.Price) AS Total_Sum_Incl_vat,
			SUM(results.Cost) AS TotalCost
		FROM 
			(
			SELECT 
				OrderOverview.Sum_Ex_Vat AS Sum_Ex_Vat,
				OrderOverview.Price AS Price,
				OrderOverview.Cost AS Cost,
				OrderOverview.SaleAccountId AS SaleAccountId,
				[Invoice].Id AS InvoiceId,
				[Invoice].Number AS InvoiceNumber,
				[Order].PowerOfficeDepartmentCodeId AS Order_PowerOfficeDepartmentCodeId
			FROM 
				OrderOverview
				LEFT JOIN [Order] ON [Order].Id = OrderOverview.Order_Id
				LEFT JOIN [Invoice] ON [Invoice].Id = OrderOverview.Invoice_Id 
			WHERE
				(@saleAccountIds = '' OR (OrderOverview.SaleAccountId IN (SELECT value FROM OPENJSON(@saleAccountIds)))) -- sale filter
				AND (@powerofficeDepartmentCodeIds = '' OR ([Order].PowerOfficeDepartmentCodeId IN (SELECT value FROM OPENJSON(@powerofficeDepartmentCodeIds)))) -- powerofficeDepartmentCodeIds filter
				AND ([Invoice].Invoice_Date >= @dateFrom OR @dateFrom IS NULL)
				AND ([Invoice].Invoice_Date <= @dateTill OR @dateTill IS NULL)
				AND OrderOverview.SaleAccountId IS NOT NULL 
				AND OrderOverview.SaleAccountId != 0
				AND (@splitByInvoice != 1 OR (@splitByInvoice = 1 AND OrderOverview.Invoice_Id > 0)) 
		
			) AS results 
		GROUP BY 
			CASE 
				WHEN @groupByDepartment = 1 THEN results.Order_PowerOfficeDepartmentCodeId
				ELSE 0
			END,
			CASE 
				WHEN @splitByInvoice = 1 THEN results.InvoiceId
				ELSE 0
			END,
			results.SaleAccountId
		) 
		AS Results2
        LEFT JOIN SalesAccount ON SalesAccount.Id = Results2.SaleAccountId
		LEFT JOIN [Invoice] ON [Invoice].Id = Results2.InvoiceId 
		LEFT JOIN [PowerOfficeDepartmentCode] ON [PowerOfficeDepartmentCode].Id = Results2.Order_PowerOfficeDepartmentCodeId 

EXEC sp_recompile P_GetOrderOverviewSaleReport

END