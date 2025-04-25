CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateExpenses]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @fromdate varchar(50),
    @tilldate varchar(50),
	@paymentTypeIds varchar(max),
	@bookedStatus int,
	@createdBy int,
	@projectId int,
	@orderId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
    SELECT  
        [Expense].Id,  
        [Expense].Title,  
        [Expense].Project_Id,  
        [Expense].Order_Id,  
        [Expense].TotalPrice,  
        [Expense].Sharepoint_ReceiptName,  
        [Expense].PaidWith,  
        [Expense].CreatedBy,  
        [Expense].CreatedOn,  
        [Expense].Status,  
        [Expense].Date,  
        [Expense].UpdatedBy,  
        [Expense].UpdatedOn,
        [Expense].Booked,
		[Expense].ExpensePaymentTypeId,
		[Order].Number As Order_Number,
		[ExpensePaymentType].Name As ExpensePaymentType_Name
        FROM [Expense]  
		LEFT JOIN [dbo].[Order] [Order] ON [Order].Id = [Expense].Order_Id
		LEFT JOIN [dbo].[Project] [Project] ON [Project].Id = [Expense].Project_Id
		LEFT JOIN [dbo].[ExpensePaymentType] [ExpensePaymentType] ON [ExpensePaymentType].Id = [Expense].ExpensePaymentTypeId
		where 
		(@createdBy = 0 OR @createdBy = [Expense].CreatedBy)
		AND (@projectId = 0 OR [Project].Id = @projectId)
		AND (@orderId = 0 OR [Order].Id = @orderId)
		AND ((@bookedStatus = -1) 
				OR (@bookedStatus = 1 AND [Expense].Booked = 1) 
				OR (@bookedStatus = 0 AND ([Expense].Booked is null Or [Expense].Booked = 0)))
		AND (@paymentTypeIds = '' OR ([Expense].ExpensePaymentTypeId IN (SELECT value FROM OPENJSON(@paymentTypeIds))))
		AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00')
					 OR ([Expense].Date >= CONVERT(DATETIME, @fromdate, 102) AND [Expense].Date <= CONVERT(DATETIME, @tilldate, 102)))
    )  
    SELECT  
        Id,  
        Title,  
        Project_Id,  
		Order_Id,  
        TotalPrice,  
		Sharepoint_ReceiptName,
        PaidWith,  
        Status,
		CreatedBy, 
		CreatedOn,
		Date,
		UpdatedBy,
		UpdatedOn,
		ExpensePaymentTypeId,
		Order_Number,
		ExpensePaymentType_Name,
        Booked,
		count(Id) over() as Total
    FROM Records  
    WHERE  
        (  
        Title LIKE '%'+@search+'%'  
        OR TotalPrice LIKE '%'+@search+'%'  
        OR PaidWith LIKE '%'+@search+'%')
		
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Title END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Title END DESC,  
    CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,  
    CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC,  
    CASE WHEN @sortcolumn = 'order_number' AND @order = 0 THEN Order_Number END ASC,  
    CASE WHEN @sortcolumn = 'order_number' AND @order = 1 THEN Order_Number END DESC,  
	CASE WHEN @sortcolumn = 'date' AND @order = 0 THEN Date END ASC,	
    CASE WHEN @sortcolumn = 'date' AND @order = 1 THEN Date END DESC,  
    CASE WHEN @sortcolumn = 'totalprice' AND @order = 0 THEN TotalPrice END ASC,  
    CASE WHEN @sortcolumn = 'totalprice' AND @order = 1 THEN TotalPrice END DESC,
	CASE WHEN @sortcolumn = 'expensepaymenttype_name' AND @order = 0 THEN ExpensePaymentType_Name END ASC,  
    CASE WHEN @sortcolumn = 'expensepaymenttype_name' AND @order = 1 THEN ExpensePaymentType_Name END DESC
    offset @offset rows  
    FETCH NEXT @limit rows only  

    EXEC sp_recompile P_PaginateExpenses
END