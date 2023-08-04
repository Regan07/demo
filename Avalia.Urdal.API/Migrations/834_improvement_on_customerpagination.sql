ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(255),  
    @order varchar(4),  
    @contacttype int,  
	@status int  
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
	DECLARE @SqlQuery NVARCHAR(MAX)
	DECLARE @CountQuery NVARCHAR(MAX)
	DECLARE @CommonSearchQuery NVARCHAR(MAX)

	-- COMMON SEARCH QUERY
	SET @CommonSearchQuery = '
	WHERE ((@contacttype = -1) OR (@contacttype = 1 AND (Customer.IsCustomer = 1 OR Customer.IsPrivateCustomer = 1)) OR (@contacttype = 2 AND Customer.IsSupplier = 1))
			AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
			AND (Customer.Name LIKE ''%'' + @search + ''%''
           OR Customer.Email LIKE ''%'' + @search + ''%''
           OR Customer.Phone LIKE ''%'' + @search + ''%''
           OR Customer.Website LIKE ''%'' + @search + ''%''
           OR Customer.OrganizationNumber LIKE ''%'' + @search + ''%''
           OR Customer.Industry LIKE ''%'' + @search + ''%''
           OR U.Name LIKE ''%'' + @search + ''%'')
	'
	-- QUERY TO RETURN RECORDS
	SET @SqlQuery = '
    SELECT Id, 
		'+ 
		(SELECT
			STRING_AGG(REPLACE(SUBSTRING(value, 2, LEN(value) - 2), '"', ''), ',') AS ArrayElement
		FROM
			ListConfiguration
		CROSS APPLY
			STRING_SPLIT(VisibleColumns, ',')
		WHERE
			VisibleColumns IS NOT NULL AND Module = 'crm_list')
		+ '
        FROM  (
        SELECT ROW_NUMBER() OVER (ORDER BY [Customer].Name) AS RowNum, Customer.*,
        U.Name as ResponsibleName
		FROM [dbo].[Customer] AS Customer
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
        ' + @CommonSearchQuery + '
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
    WHERE RowNum BETWEEN @offset AND (@limit + @offset)
	'

	--QUERY TO GET TOTAL COUNT
	SET @CountQuery = '  
		SELECT COUNT(*) AS Total
		FROM [dbo].[Customer] AS Customer
        LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
		' + @CommonSearchQuery

	SET @SqlQuery = @SqlQuery + '; ' + @CountQuery
	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn varchar(255), @order varchar(4), @contactType INT, @status INT', @offset, @limit, @search, @SortColumn, @order, @contacttype, @status

	EXEC sp_recompile P_PaginateCustomers
END