ALTER   PROCEDURE [dbo].[P_PaginateAppointments]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @SortColumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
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
	DECLARE @SqlQuery NVARCHAR(MAX)

	SET @SqlQuery = '
	WITH Records AS
    (SELECT  
        ap.*,
		[Customer].Name AS Customer_Name,
		ct.Name as TypeName,
		ct.ShortName as TypeShortName,
		cs.Name as StatusName,
		cs.ShortName as StatusShortName,
		IIF(@statusIds = '''', 0, ct.Id) AS StatusFilter,
		IIF(@typeIds = '''', 0, cs.Id) AS TypeFilter,
		IIF(@orderIds = '''', 0, o.Id) AS OrderFilter,
		IIF(@leadIds = '''', 0, [Lead].Id) AS LeadFilter,
		IIF(@customerIds = '''', 0, apcu.Id) AS CustomerFilter
        FROM Appointment AS ap
		LEFT JOIN [Order] AS o On o.Id = ap.OrderId
		LEFT JOIN [Customer] On Customer.Id = o.CustomerId
		LEFT JOIN [Lead] On [Lead].Id = ap.LeadId
		LEFT JOIN [Customer] AS apcu On apcu.Id = ap.CustomerId
		LEFT JOIN CalendarMeetingType AS ct On ct.Id = ap.[Type]
		LEFT JOIN CalendarMeetingState AS cs On cs.Id = ap.[Status])
	
	SELECT *, 
		count(*) over() as Total From Records WHERE
		(StatusFilter IN (SELECT * FROM [dbo].SplitString(@statusIds, '',''))) 
		AND
		(TypeFilter IN (SELECT * FROM [dbo].SplitString(@typeIds, '',''))) 
		AND
		(OrderFilter IN (SELECT * FROM [dbo].SplitString(@orderIds, '','')))
		AND
		(LeadFilter IN (SELECT * FROM [dbo].SplitString(@leadIds, '',''))) 
		AND
		(CustomerFilter IN (SELECT * FROM [dbo].SplitString(@customerIds, '',''))) 
		AND
		( 
			Id LIKE ''%''+@search+''%''
			OR Name LIKE ''%''+@search+''%''
			OR CONVERT(VARCHAR(25), StartDate, 126) LIKE ''%''+@search+''%''  
			OR Email LIKE ''%''+@search+''%''
			OR Customer_Name LIKE ''%''+@search+''%''
		)
		ORDER BY '+ QUOTENAME(@SortColumn) + N' ' + @sortOrder + N', StartAt ' + @sortOrder + N'
		offset @offset rows  
		FETCH NEXT @limit rows only'

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @leadIds varchar(max), @customerIds varchar(max), @orderIds varchar(max), @typeIds varchar(max), @statusIds varchar(MAX)',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @leadIds, @customerIds, @orderIds, @typeIds, @statusIds
END