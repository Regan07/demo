ALTER PROCEDURE [dbo].[P_PaginateNotes]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadId int,
	@customerId int,
	@createdByIds NVARCHAR(max),
	-- created date
	@created_from datetime,
	@created_till datetime

AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	WITH Records AS
    (SELECT  
        nt.*,
		cst.Name as CustomerName,
		led.Name as LeadName,
		cb.Name as CreatedByName,
		ub.Name as UpdatedByName,
		count(nt.Id) over() as Total
        FROM [Note] AS nt
		LEFT JOIN [User] AS cb On cb.Id = nt.CreatedBy
		LEFT JOIN [Customer] AS cst On cst.Id = nt.CustomerId
		LEFT JOIN [Lead] AS led On led.Id = nt.LeadId
		LEFT JOIN [User] AS ub On ub.Id = nt.UpdatedBy
		WHERE 
		(@leadId = 0 OR @leadId = nt.LeadId)
		AND 
		(@customerId = 0 OR @customerId = nt.CustomerId)
	)
	
	SELECT * From Records
	WHERE
		( 
			CustomerName LIKE '%'+@search+'%'
			OR LeadName LIKE '%'+@search+'%'
			OR CreatedByName LIKE '%'+@search+'%'
		)
		AND (@createdByIds = '' OR (Records.CreatedBy IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
		AND ((@created_from = CAST('1753-01-01 00:00:00.000' AS DATETIME) AND @created_till = CAST('9999-12-31 23:59:59' AS DATETIME)) OR (Records.CreatedOn >= @created_from AND Records.CreatedOn <= @created_till))
	ORDER BY 
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
	CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC, 
	CASE WHEN @sortcolumn = 'leadname' AND @order = 0 THEN LeadName END ASC,  
	CASE WHEN @sortcolumn = 'leadname' AND @order = 1 THEN LeadName END DESC, 
	CASE WHEN @sortcolumn = 'createdon' AND @order = 0 THEN CreatedOn END ASC,  
	CASE WHEN @sortcolumn = 'createdon' AND @order = 1 THEN CreatedOn END DESC,
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 0 THEN CreatedByName END ASC,  
	CASE WHEN @sortcolumn = 'createdbyname' AND @order = 1 THEN CreatedByName END DESC,
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 0 THEN UpdatedOn END ASC,  
	CASE WHEN @sortcolumn = 'updatedon' AND @order = 1 THEN UpdatedOn END DESC
	offset @offset rows  
	FETCH NEXT @limit rows only
END