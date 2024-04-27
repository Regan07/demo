ALTER PROCEDURE [dbo].[P_GetOrderOverviewSaleReport]

@saleAccountIds varchar(max),
@dateFrom datetime,
@dateTill datetime

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
Select  
    Results2.SaleAccountId,
	Results2.TotalCost,
    Results2.Total_Sum_Ex_Vat,
    Results2.Total_Sum_Incl_vat,
    [SalesAccount].Name As saleaccountname,
    [SalesAccount].AccountNumber As saleaccountnumber
    from(select 
		results.SaleAccountId,
        sum(results.Sum_Ex_Vat) as Total_Sum_Ex_Vat,
        sum(results.Price) as Total_Sum_Incl_vat,
        sum(results.Cost) as TotalCost
			from (Select 
                OrderOverview.Sum_Ex_Vat AS Sum_Ex_Vat,
                OrderOverview.Price AS Price,
                OrderOverview.Cost AS Cost,
                OrderOverview.SaleAccountId AS SaleAccountId
                from OrderOverview
                LEFT JOIN [Invoice] ON [Invoice].Id = OrderOverview.Invoice_Id
                WHERE
                (@saleAccountIds = '' OR (OrderOverview.SaleAccountId IN (SELECT value FROM OPENJSON(@saleAccountIds)))) -- sale filter
                AND ([Invoice].Invoice_Date >= @dateFrom OR @dateFrom IS NULL)
                AND ([Invoice].Invoice_Date <= @dateTill OR @dateTill IS NULL)
                and OrderOverview.SaleAccountId is not null 
                and OrderOverview.SaleAccountId != 0
				) As results 
              GROUP BY results.SaleAccountId) AS Results2
        LEFT JOIN SalesAccount ON SalesAccount.Id = Results2.SaleAccountId

EXEC sp_recompile P_GetOrderOverviewSaleReport

END