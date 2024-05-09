CREATE OR ALTER  PROCEDURE [dbo].[P_PaginateInvoice]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @status varchar(255),
	@orderId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)

    -- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    where (@status = ''''
			OR (@status = ''draft'' and Invoice.Status = @status)
			OR (@status = ''completed'' and Invoice.Status = @status)
			OR (@status = ''paid'' and Invoice.IsPaid = 1)
			OR (@status = ''unpaid'' and Invoice.IsPaid != 1)
			OR (@status = ''toBeExported'' and (Invoice.Exported_For_Uni = 1 or Invoice.Exported_For_Visma = 1))
			OR (@status = ''exported'' and (Invoice.Exported_For_Uni != 1 and Invoice.Exported_For_Visma != 1))
			)
		AND (@orderId = 0 OR Invoice.Order_Id = @orderId)
        AND ((Invoice.Number LIKE ''%'' + @search + ''%'')
				OR (Invoice.CustomerName LIKE ''%'' + @search + ''%'')
				OR (Invoice.OrderCustomerName LIKE ''%'' + @search + ''%''))
    '

    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
    SELECT * 
	FROM  (SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT Invoice.*,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		CurrentInvoiceActivity.MailId As MailId,
		CurrentInvoiceActivity.MailStatus As MailStatus 
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN (
			SELECT Invoice_Id, MAX(Id) AS MaxId
			FROM InvoiceActivity
			GROUP BY Invoice_Id
		) AS LatestInvoiceActivity ON Invoice.Id = LatestInvoiceActivity.Invoice_Id
		LEFT JOIN InvoiceActivity AS CurrentInvoiceActivity ON LatestInvoiceActivity.MaxId = CurrentInvoiceActivity.Id
        ' + @CommonSearchQuery + '
    ) AS CustomersWithRowNumbers) AS CustomersWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
    '

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @status varchar(255), @orderId int',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @status, @orderId


    EXEC sp_recompile P_PaginateInvoice
END

GO

CREATE OR ALTER  PROCEDURE [dbo].[P_GetInvoicePaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @status varchar(255),
	@orderId int

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	SELECT count(*)
        FROM (
        SELECT  Invoice.*,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		CurrentInvoiceActivity.MailId As MailId,
		CurrentInvoiceActivity.MailStatus As MailStatus 
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN (
			SELECT Invoice_Id, MAX(Id) AS MaxId
			FROM InvoiceActivity
			GROUP BY Invoice_Id
		) AS LatestInvoiceActivity ON Invoice.Id = LatestInvoiceActivity.Invoice_Id
		LEFT JOIN InvoiceActivity AS CurrentInvoiceActivity ON LatestInvoiceActivity.MaxId = CurrentInvoiceActivity.Id
		where (@status = ''
			OR (@status = 'draft' and Invoice.Status = @status)
			OR (@status = 'completed' and Invoice.Status = @status)
			OR (@status = 'paid' and Invoice.IsPaid = 1)
			OR (@status = 'unpaid' and Invoice.IsPaid != 1)
			OR (@status = 'toBeExported' and (Invoice.Exported_For_Uni = 1 or Invoice.Exported_For_Visma = 1))
			OR (@status = 'exported' and (Invoice.Exported_For_Uni != 1 and Invoice.Exported_For_Visma != 1))
			)
		AND (@orderId = 0 OR Invoice.Order_Id = @orderId)
        AND ((Invoice.Number LIKE '%' + @search + '%')
				OR (Invoice.CustomerName LIKE '%' + @search + '%')
				OR (Invoice.OrderCustomerName LIKE '%' + @search + '%'))
    ) AS CustomersWithRowNumbers
		
	EXEC sp_recompile P_GetInvoicePaginationTotalCount


END