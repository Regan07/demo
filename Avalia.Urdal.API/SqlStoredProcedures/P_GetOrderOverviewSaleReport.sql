CREATE OR ALTER PROCEDURE [dbo].[P_GetOrderOverviewSaleReport]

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
			SELECT [Sum_Ex_Vat] * ISNULL(ExchangeRate,1) AS [Sum_Ex_Vat]  --Exchange rate must exist. This is not the best solution for validation
				  ,Price * ISNULL(ExchangeRate,1) AS Price
				  ,[Cost] * ISNULL(ExchangeRate,1) AS [Cost]
				  ,[SaleAccountId]
				  ,[Invoice_Id] AS InvoiceId
				  ,InvoiceNumber
				  ,A.PowerOfficeDepartmentCodeId AS Order_PowerOfficeDepartmentCodeId 
			  FROM [InvoiceItem]
			  LEFT JOIN (
				SELECT Invoice.Id, [Order].PowerOfficeDepartmentCodeId, Invoice.Number AS InvoiceNumber, Invoice.Invoice_Date,
				(
					SELECT TOP 1 C.ExchangeRate
					FROM [Currency] C
					WHERE C.CurrencyId = Invoice.InvoiceCurrencyId
						AND C.ValidFrom <= Invoice.Invoice_Date
					ORDER BY C.ValidFrom DESC
				) AS ExchangeRate
				FROM Invoice
				LEFT JOIN [Order] ON [Order].Id = Invoice.Order_Id
				) A
				ON A.Id = [InvoiceItem].[Invoice_Id]
				WHERE
				A.InvoiceNumber is NOT NULL
				And A.InvoiceNumber > 0
				AND (@saleAccountIds = '' OR ([InvoiceItem].SaleAccountId IN (SELECT value FROM OPENJSON(@saleAccountIds)))) -- sale filter
				AND (@powerofficeDepartmentCodeIds = '' OR (A.PowerOfficeDepartmentCodeId IN (SELECT value FROM OPENJSON(@powerofficeDepartmentCodeIds)))) -- powerofficeDepartmentCodeIds filter
				AND (A.Invoice_Date >= @dateFrom OR @dateFrom IS NULL)
				AND (A.Invoice_Date <= @dateTill OR @dateTill IS NULL)
				AND (@splitByInvoice != 1 OR (@splitByInvoice = 1 AND [InvoiceItem].Invoice_Id > 0))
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
		Order BY
			CASE 
				WHEN @groupByDepartment = 1 THEN [PowerOfficeDepartmentCode].Name
				ELSE ''
			END,
			CASE 
				WHEN @splitByInvoice = 1 THEN Invoice.Number
				ELSE 0
			END,
			Results2.SaleAccountId

EXEC sp_recompile P_GetOrderOverviewSaleReport

END