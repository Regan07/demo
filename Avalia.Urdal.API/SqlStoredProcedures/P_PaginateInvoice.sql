CREATE OR ALTER PROCEDURE [dbo].[P_PaginateInvoice]  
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
	@departmentIds NVARCHAR(max),
	@orderCustomerIds varchar(max),
	@invoiceToIds varchar(max),
	@invoiceDateFrom datetime,
	@invoiceDateTill datetime,
	@dueDateFrom datetime,
	@dueDateTill datetime,
	@totalExVatFrom decimal,
	@totalExVatTo decimal,
	@completionType int,
	@mailStatus varchar(255)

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
		AND (@completionType = 0 OR [Invoice].Completion_Type = @completionType)
		AND (@customerId  = 0 OR (Invoice.OrderCustomer_Id = @customerId OR Invoice.Customer_Id = @customerId))
		AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
		AND (@departmentIds = '''' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
		--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
		--			INTERSECT 
		--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
		AND (@orderCustomerIds = '''' OR (Invoice.OrderCustomer_Id IN (SELECT value FROM OPENJSON(@orderCustomerIds)))) -- product filter
		AND (@invoiceToIds = '''' OR (Invoice.Customer_Id IN (SELECT value FROM OPENJSON(@invoiceToIds)))) -- product filter
		AND (Invoice.Invoice_Date >= @invoiceDateFrom OR @invoiceDateFrom IS NULL)
		AND (Invoice.Invoice_Date <= @invoiceDateTill OR @invoiceDateTill IS NULL)
		AND (Invoice.Due_Date >= @dueDateFrom OR @dueDateFrom IS NULL)
		AND (Invoice.Due_Date <= @dueDateTill OR @dueDateTill IS NULL)
		AND (
				-- Case when both @totalExVatFrom and @totalExVatTo are provided (including 0)
				(@totalExVatFrom IS NOT NULL AND @totalExVatTo IS NOT NULL
					AND Invoice.Total_Sum >= @totalExVatFrom 
					AND Invoice.Total_Sum <= @totalExVatTo)

				-- Case when only @totalExVatFrom is provided (including 0) and @totalExVatTo is NULL
				OR (@totalExVatFrom IS NOT NULL AND @totalExVatTo IS NULL
					AND Invoice.Total_Sum >= @totalExVatFrom)

				-- Case when only @totalExVatTo is provided (including 0) and @totalExVatFrom is NULL
				OR (@totalExVatTo IS NOT NULL AND @totalExVatFrom IS NULL
					AND Invoice.Total_Sum <= @totalExVatTo)

				-- Case when both are NULL, no filter is applied
				OR (@totalExVatFrom IS NULL AND @totalExVatTo IS NULL)
			)
        AND ((Invoice.Number LIKE ''%'' + @search + ''%'')
				OR (Invoice.CustomerName LIKE ''%'' + @search + ''%'')
				OR (Invoice.OrderCustomerName LIKE ''%'' + @search + ''%''))
    '

    -- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
	  Select 
		CustomersWithRowNumbers_3.*,
		MailSentHistory.Smtp2GoMessage As Smtp2GoMessage,
		MailSentHistory.MailStatusUpdatedAt As MailStatusUpdatedAt,
		MailSentHistory.MailStatus As MailStatus,
		ISNULL(ReminderCount.ReminderSentCount, 0) As ReminderSentCount
		from
	(
	SELECT 
		CustomersWithRowNumbers_2.*

	FROM  (SELECT *, 
		(SELECT Id,Name, Number from [Order] where [Order].Parent_Invoice_Id = CustomersWithRowNumbers.Id  FOR JSON AUTO) As PartialCreditOrders,
		ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
        SELECT Invoice.*,
		IIF((@parentInvoiceId != 0  AND Invoice.Id = @parentInvoiceId), 1, 0) As IsParentInvoice,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		[Order].InvoiceCurrencyId As Order_InvoiceCurrencyId,
		[Order].Type_Id As Order_Type_Id,
		[OrderType].Name As Order_Type_Name,
		ProjectLead.Name AS ProjectLead_Name,
		[Order].DepartmentId AS Order_Department_Id,
		[Order].Responsible_Id AS Order_Responsible_Id,
		[Department].Name As Order_Department_Name,
		--ProjectLead.DepartmentIds AS ProjectLead_DepartmentIds,
		CurrentInvoiceActivity.MailId As MailId
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN [OrderType]  ON [OrderType].Id = [Order].Type_Id
		LEFT JOIN [Department] On [Department].Id = [Order].DepartmentId
		LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
		LEFT JOIN (
			SELECT Invoice_Id, MAX(Id) AS MaxId
			FROM InvoiceActivity
			GROUP BY Invoice_Id
		) AS LatestInvoiceActivity ON Invoice.Id = LatestInvoiceActivity.Invoice_Id
		LEFT JOIN InvoiceActivity AS CurrentInvoiceActivity ON LatestInvoiceActivity.MaxId = CurrentInvoiceActivity.Id
        ' + @CommonSearchQuery + '
    ) AS CustomersWithRowNumbers) AS CustomersWithRowNumbers_2
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)) AS CustomersWithRowNumbers_3
	LEFT JOIN MailSentHistory ON MailSentHistory.MailId = CustomersWithRowNumbers_3.MailId
	LEFT JOIN (
		SELECT Invoice_Id, COUNT(*) AS ReminderSentCount
		FROM InvoiceActivity
		WHERE Type = 5
		GROUP BY Invoice_Id
	) AS ReminderCount ON CustomersWithRowNumbers_3.Id = ReminderCount.Invoice_Id
	WHERE (@mailStatus = '''' OR (MailSentHistory.MailStatus = @mailStatus))
    '

    EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @status varchar(255), @orderId int, @customerId int, @parentInvoiceId int,
									@projectId int, @projectleadid int, @departmentIds NVARCHAR(max), @orderCustomerIds varchar(max), @invoiceToIds varchar(max), 
									@invoiceDateFrom datetime, @invoiceDateTill datetime, @dueDateFrom datetime, @dueDateTill datetime, @totalExVatFrom decimal, @totalExVatTo decimal, @completionType int, @mailStatus varchar(255)',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @status, @orderId, @customerId, @parentInvoiceId, 
									@projectId, @projectleadid, @departmentIds, @orderCustomerIds, @invoiceToIds, 
									@invoiceDateFrom, @invoiceDateTill, @dueDateFrom, @dueDateTill, @totalExVatFrom, @totalExVatTo, @completionType, @mailStatus


    EXEC sp_recompile P_PaginateInvoice
END