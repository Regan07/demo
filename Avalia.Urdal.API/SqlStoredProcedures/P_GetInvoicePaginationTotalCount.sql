CREATE OR ALTER    PROCEDURE [dbo].[P_GetInvoicePaginationTotalCount]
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
	--@ProjectLeadDepartmentIds NVARCHAR(max),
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
	SET NOCOUNT ON;

	
	SELECT count(*)
        FROM (
        SELECT  Invoice.*,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		CurrentInvoiceActivity.MailId As MailId,
		MailSentHistory.MailStatus As MailStatus 
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
		LEFT JOIN (
			SELECT Invoice_Id, MAX(Id) AS MaxId
			FROM InvoiceActivity
			GROUP BY Invoice_Id
		) AS LatestInvoiceActivity ON Invoice.Id = LatestInvoiceActivity.Invoice_Id
		LEFT JOIN InvoiceActivity AS CurrentInvoiceActivity ON LatestInvoiceActivity.MaxId = CurrentInvoiceActivity.Id
		LEFT JOIN MailSentHistory ON MailSentHistory.MailId = CurrentInvoiceActivity.MailId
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
		AND (@completionType = 0 OR [Invoice].Completion_Type = @completionType)
		AND (@customerId  = 0 OR (Invoice.OrderCustomer_Id = @customerId OR Invoice.Customer_Id = @customerId))
		AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
		AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
		--AND (@ProjectLeadDepartmentIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
		--			INTERSECT 
		--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
		AND (@orderCustomerIds = '' OR (Invoice.OrderCustomer_Id IN (SELECT value FROM OPENJSON(@orderCustomerIds))))
		AND (@invoiceToIds = '' OR (Invoice.Customer_Id IN (SELECT value FROM OPENJSON(@invoiceToIds))))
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
        AND ((Invoice.Number LIKE '%' + @search + '%')
				OR (Invoice.CustomerName LIKE '%' + @search + '%')
				OR (Invoice.OrderCustomerName LIKE '%' + @search + '%'))
		AND (@mailStatus = '' OR (MailSentHistory.MailStatus = @mailStatus))
    ) AS CustomersWithRowNumbers
	LEFT JOIN MailSentHistory ON MailSentHistory.MailId = CustomersWithRowNumbers.MailId
		
	EXEC sp_recompile P_GetInvoicePaginationTotalCount


END