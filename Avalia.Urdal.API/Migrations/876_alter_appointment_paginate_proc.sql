ALTER   PROCEDURE [dbo].[P_PaginateAppointments]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@leadIds varchar(max),
	@customerIds varchar(max),
	@orderIds varchar(max),
	@typeIds varchar(max),
	@statusIds varchar(MAX)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

	WITH Records AS
    (SELECT  
        ap.*,
		[Customer].Name AS Customer_Name,
		ct.Name as TypeName,
		ct.ShortName as TypeShortName,
		cs.Name as StatusName,
		cs.ShortName as StatusShortName,
		IIF(@statusIds = '', 0, ct.Id) AS StatusFilter,
		IIF(@typeIds = '', 0, cs.Id) AS TypeFilter,
		IIF(@orderIds = '', 0, o.Id) AS OrderFilter,
		IIF(@leadIds = '', 0, [Lead].Id) AS LeadFilter,
		IIF(@customerIds = '', 0, apcu.Id) AS CustomerFilter
        FROM Appointment AS ap
		LEFT JOIN [Order] AS o On o.Id = ap.OrderId
		LEFT JOIN [Customer] On Customer.Id = o.CustomerId
		LEFT JOIN [Lead] On [Lead].Id = ap.LeadId
		LEFT JOIN [Customer] AS apcu On apcu.Id = ap.CustomerId
		LEFT JOIN CalendarMeetingType AS ct On ct.Id = ap.[Type]
		LEFT JOIN CalendarMeetingState AS cs On cs.Id = ap.[Status]
	)
	
	SELECT *, 
		count(*) over() as Total From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, ','))) 
		AND
		(TypeFilter IN (SELECT * FROM [dbo].SplitString(@typeIds, ','))) 
		AND
		(OrderFilter IN (SELECT * FROM [dbo].SplitString(@orderIds, ',')))
		AND
		(LeadFilter IN (SELECT * FROM [dbo].SplitString(@leadIds, ','))) 
		AND
		(CustomerFilter IN (SELECT * FROM [dbo].SplitString(@customerIds, ','))) 
		AND
		( 
			Id LIKE '%'+@search+'%'
			OR Name LIKE '%'+@search+'%'
			OR CONVERT(VARCHAR(25), StartDate, 126) LIKE '%'+@search+'%'  
			OR Email LIKE '%'+@search+'%'
			OR Customer_Name LIKE '%'+@search+'%'
		)
		ORDER BY  
		CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,  
		CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
		CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
		CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
		CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC, 
		CASE WHEN @sortcolumn = 'startat' AND @order = 0 THEN StartAt END ASC,  
		CASE WHEN @sortcolumn = 'startat' AND @order = 1 THEN StartAt END DESC, 
		CASE WHEN @sortcolumn = 'endat' AND @order = 0 THEN EndAt END ASC,  
		CASE WHEN @sortcolumn = 'endat' AND @order = 1 THEN EndAt END DESC, 
		CASE WHEN @sortcolumn = 'email' AND @order = 0 THEN Email END ASC,  
		CASE WHEN @sortcolumn = 'email' AND @order = 1 THEN Email END DESC,
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,  
		CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
		CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,  
		CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC,
		StartAt ASC
		offset @offset rows  
		FETCH NEXT @limit rows only
END