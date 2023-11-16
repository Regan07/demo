USE [Urdal]
GO
/****** Object:  StoredProcedure [dbo].[P_GetCallHistoryReport]    Script Date: 16-11-2023 2.08.57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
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
    Results2.TotalSum,
    [SalesAccount].Name As saleaccountname,
    [SalesAccount].AccountNumber As saleaccountnumber
    from(select 
		results.SaleAccountId,
        sum(results.Sum_Ex_Vat) as TotalSum
			from (Select 
                OrderOverview.Sum_Ex_Vat AS Sum_Ex_Vat,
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