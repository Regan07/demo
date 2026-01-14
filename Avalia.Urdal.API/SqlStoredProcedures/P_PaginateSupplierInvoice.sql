CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateSupplierInvoice]  
    -- Add the parameters for the stored procedure here 
	@orderIds varchar(max),
    @projectIds varchar(max),
	@isImported int,
	@isDeleted bit,
	@clarificationStatus int,
	@search varchar(255),
	@offset int,
	@limit int,
	@sortcolumn NVARCHAR(MAX),  
    @sortorder NVARCHAR(MAX)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (
		SELECT
			[TripletexSupplierInvoice].*,
			[Order].Name AS Order_Name,
			[Order].Number AS Order_Number,
			[Project].Name AS Project_Name,
			[Project].Number AS Project_Number,
			[Customer].Name AS Customer_Name
        FROM [TripletexSupplierInvoice]
		LEFT JOIN [Order] ON [Order].Id = [TripletexSupplierInvoice].OrderId
		LEFT JOIN [Project] ON [Project].Id = [TripletexSupplierInvoice].ProjectId
		LEFT JOIN [Customer] ON [Customer].Id = [TripletexSupplierInvoice].SupplierId
		WHERE (@isImported IS NULL OR [TripletexSupplierInvoice].[IsImported] = @isImported)
			AND (@isDeleted = 0 OR [TripletexSupplierInvoice].[IsDeleted] = @isDeleted)
			AND (@clarificationStatus = 0 OR [TripletexSupplierInvoice].[ClarificationStatus] = @clarificationStatus)
			AND (@orderIds = '' OR ([TripletexSupplierInvoice].[OrderId] IN (SELECT value FROM OPENJSON(@orderIds))))
			AND (@projectIds = '' OR ([TripletexSupplierInvoice].[ProjectId] IN (SELECT value FROM OPENJSON(@projectIds))))
	)
	
	SELECT *, COUNT(Id) over() as Total
	FROM Records
	WHERE (
            ProjectNumber LIKE '%' + @search + '%'
            OR InvoiceNumber LIKE '%' + @search + '%'
            OR SupplierName LIKE '%' + @search + '%'
            OR Order_Name LIKE '%' + @search + '%'
            OR Order_Number LIKE '%' + @search + '%'
            OR Project_Name LIKE '%' + @search + '%'
            OR Project_Number LIKE '%' + @search + '%'
            OR Customer_Name LIKE '%' + @search + '%'
        )
	ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @sortorder = 0 THEN Id END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @sortorder = 1 THEN Id END DESC,
		CASE WHEN @sortcolumn = 'invoicenumber' AND @sortorder = 0 THEN InvoiceNumber END ASC,  
		CASE WHEN @sortcolumn = 'invoicenumber' AND @sortorder = 1 THEN InvoiceNumber END DESC,
		CASE WHEN @sortcolumn = 'supplier_name' AND @sortorder = 0 THEN SupplierName END ASC,  
		CASE WHEN @sortcolumn = 'supplier_name' AND @sortorder = 1 THEN SupplierName END DESC,
		CASE WHEN @sortcolumn = 'amountexcludingvat' AND @sortorder = 0 THEN AmountExcludingVat END ASC,  
		CASE WHEN @sortcolumn = 'amountexcludingvat' AND @sortorder = 1 THEN AmountExcludingVat END DESC,
		CASE WHEN @sortcolumn = 'amountexvatfromerp' AND @sortorder = 0 THEN AmountExVatFromERP END ASC,  
		CASE WHEN @sortcolumn = 'amountexvatfromerp' AND @sortorder = 1 THEN AmountExVatFromERP END DESC,
		CASE WHEN @sortcolumn = 'amount' AND @sortorder = 0 THEN Amount END ASC,  
		CASE WHEN @sortcolumn = 'amount' AND @sortorder = 1 THEN Amount END DESC,
		CASE WHEN @sortcolumn = 'projectname' AND @sortorder = 0 THEN Project_Name END ASC,  
		CASE WHEN @sortcolumn = 'projectname' AND @sortorder = 1 THEN Project_Name END DESC,
		CASE WHEN @sortcolumn = 'ordername' AND @sortorder = 0 THEN Order_Name END ASC,  
		CASE WHEN @sortcolumn = 'ordername' AND @sortorder = 1 THEN Order_Name END DESC,
		CASE WHEN @sortcolumn = 'accountcode' AND @sortorder = 0 THEN AccountCode END ASC,  
		CASE WHEN @sortcolumn = 'accountcode' AND @sortorder = 1 THEN AccountCode END DESC
		offset @offset rows  
		FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateSupplierInvoice
END