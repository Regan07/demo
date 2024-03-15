ALTER    PROCEDURE [dbo].[P_PaginateInvoice]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @status varchar(255),
	@orderId int,
	@customerId int,
	@parentInvoiceId int,
	@projectId int,
	@projectleadid int,
	@ProjectLeadDepartmentIds NVARCHAR(max),
	@orderCustomerIds varchar(max),
	@invoiceToIds varchar(max),
	@invoiceDateFrom datetime,
	@invoiceDateTill datetime,
	@dueDateFrom datetime,
	@dueDateTill datetime,
	@totalExVatFrom decimal,
	@totalExVatTo decimal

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
		AND (@orderId = 0  OR (Invoice.Order_Id = @orderId 
								OR  (@parentInvoiceId != 0  AND Invoice.Id = @parentInvoiceId)
								OR [Order].Parent_Invoice_Id IN (SELECT Id FROM Invoice WHERE Order_Id = @orderId)
								))
		AND (@projectId = 0 OR [Order].Project_Id = @projectId)
		AND (@customerId  = 0 OR (Invoice.OrderCustomer_Id = @customerId OR Invoice.Customer_Id = @customerId))
		AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
		AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					INTERSECT 
					SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
		AND (@orderCustomerIds = '''' OR (Invoice.OrderCustomer_Id IN (SELECT value FROM OPENJSON(@orderCustomerIds)))) -- product filter
		AND (@invoiceToIds = '''' OR (Invoice.Customer_Id IN (SELECT value FROM OPENJSON(@invoiceToIds)))) -- product filter
		AND (Invoice.Invoice_Date >= @invoiceDateFrom OR @invoiceDateFrom IS NULL)
		AND (Invoice.Invoice_Date <= @invoiceDateTill OR @invoiceDateTill IS NULL)
		AND (Invoice.Due_Date >= @dueDateFrom OR @dueDateFrom IS NULL)
		AND (Invoice.Due_Date <= @dueDateTill OR @dueDateTill IS NULL)
		AND ((@totalExVatFrom > 0 AND @totalExVatTo > 0 AND (Invoice.Total_Sum >= @totalExVatFrom AND Invoice.Total_Sum <= @totalExVatTo))
				OR (@totalExVatFrom > 0 AND @totalExVatTo = 0 AND Invoice.Total_Sum >= @totalExVatFrom)
				OR (@totalExVatTo > 0 AND @totalExVatFrom = 0 AND Invoice.Total_Sum <= @totalExVatTo)
				OR (@totalExVatTo = 0 AND @totalExVatFrom = 0))
        AND ((Invoice.Number LIKE ''%'' + @search + ''%'')
				OR (Invoice.CustomerName LIKE ''%'' + @search + ''%'')
				OR (Invoice.OrderCustomerName LIKE ''%'' + @search + ''%''))
    '

    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
    SELECT * 
	FROM  (SELECT *, 
		(SELECT Id,Name, Number from [Order] where [Order].Parent_Invoice_Id = CustomersWithRowNumbers.Id  FOR JSON AUTO) As PartialCreditOrders,
		ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT Invoice.*,
		IIF((@parentInvoiceId != 0  AND Invoice.Id = @parentInvoiceId), 1, 0) As IsParentInvoice,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		ProjectLead.Name AS ProjectLead_Name,
		ProjectLead.DepartmentIds AS ProjectLead_DepartmentIds,
		CurrentInvoiceActivity.MailId As MailId,
		CurrentInvoiceActivity.MailStatus As MailStatus 
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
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

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @status varchar(255), @orderId int, @customerId int, @parentInvoiceId int,
									@projectId int, @projectleadid int, @ProjectLeadDepartmentIds NVARCHAR(max), @orderCustomerIds varchar(max), @invoiceToIds varchar(max), 
									@invoiceDateFrom datetime, @invoiceDateTill datetime, @dueDateFrom datetime, @dueDateTill datetime, @totalExVatFrom decimal, @totalExVatTo decimal',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @status, @orderId, @customerId, @parentInvoiceId, 
									@projectId, @projectleadid, @ProjectLeadDepartmentIds, @orderCustomerIds, @invoiceToIds, 
									@invoiceDateFrom, @invoiceDateTill, @dueDateFrom, @dueDateTill, @totalExVatFrom, @totalExVatTo


    EXEC sp_recompile P_PaginateInvoice
END

GO

ALTER    PROCEDURE [dbo].[P_GetInvoicePaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @status varchar(255),
	@orderId int,
	@customerId int,
	@parentInvoiceId int,
	@projectId int,
	@projectleadid int,
	@ProjectLeadDepartmentIds NVARCHAR(max),
	@orderCustomerIds varchar(max),
	@invoiceToIds varchar(max),
	@invoiceDateFrom datetime,
	@invoiceDateTill datetime,
	@dueDateFrom datetime,
	@dueDateTill datetime,
	@totalExVatFrom decimal,
	@totalExVatTo decimal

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
		LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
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
		AND (@orderId = 0  OR (Invoice.Order_Id = @orderId 
								OR  (@parentInvoiceId != 0  AND Invoice.Id = @parentInvoiceId)
								OR [Order].Parent_Invoice_Id IN (SELECT Id FROM Invoice WHERE Order_Id = @orderId)
								))
		AND (@projectId = 0 OR [Order].Project_Id = @projectId)
		AND (@customerId  = 0 OR (Invoice.OrderCustomer_Id = @customerId OR Invoice.Customer_Id = @customerId))
		AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
		AND (@ProjectLeadDepartmentIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					INTERSECT 
					SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
		AND (@orderCustomerIds = '' OR (Invoice.OrderCustomer_Id IN (SELECT value FROM OPENJSON(@orderCustomerIds))))
		AND (@invoiceToIds = '' OR (Invoice.Customer_Id IN (SELECT value FROM OPENJSON(@invoiceToIds))))
		AND (Invoice.Invoice_Date >= @invoiceDateFrom OR @invoiceDateFrom IS NULL)
		AND (Invoice.Invoice_Date <= @invoiceDateTill OR @invoiceDateTill IS NULL)
		AND (Invoice.Due_Date >= @dueDateFrom OR @dueDateFrom IS NULL)
		AND (Invoice.Due_Date <= @dueDateTill OR @dueDateTill IS NULL)
		AND ((@totalExVatFrom > 0 AND @totalExVatTo > 0 AND (Invoice.Total_Sum >= @totalExVatFrom AND Invoice.Total_Sum <= @totalExVatTo))
				OR (@totalExVatFrom > 0 AND @totalExVatTo = 0 AND Invoice.Total_Sum >= @totalExVatFrom)
				OR (@totalExVatTo > 0 AND @totalExVatFrom = 0 AND Invoice.Total_Sum <= @totalExVatTo)
				OR (@totalExVatTo = 0 AND @totalExVatFrom = 0))
        AND ((Invoice.Number LIKE '%' + @search + '%')
				OR (Invoice.CustomerName LIKE '%' + @search + '%')
				OR (Invoice.OrderCustomerName LIKE '%' + @search + '%'))
    ) AS CustomersWithRowNumbers
		
	EXEC sp_recompile P_GetInvoicePaginationTotalCount


END

GO