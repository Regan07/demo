CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateEvents]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@type int,
	@projectid int,
	@ids varchar(max),
	@statusIds varchar(max),
	@locationIds varchar(max),
	@categoryIds varchar(max),
	@severityIds varchar(max),
	@responsibleIds varchar(max),
	@buildingId int,
	@customerId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @SqlQuery NVARCHAR(MAX);
    DECLARE @CountQuery NVARCHAR(MAX);
    DECLARE @CommonSearchQuery NVARCHAR(MAX);

	-- COMMON SEARCH QUERY
    SET @CommonSearchQuery = '
    WHERE
		(@type = 0 OR (@type = [Event].Type))
		AND (@buildingId = 0 OR (@buildingId = [Event].BuildingId))
		AND (@customerId = 0 OR (@customerId = [Event].CustomerId))
		AND (@projectid = 0 OR (@projectid = [Event].ProjectId))
		AND (@ids = '''' OR ([Event].Id IN (SELECT value FROM OPENJSON(@ids))))
		AND (@statusIds = '''' OR ([Event].Status IN (SELECT value FROM OPENJSON(@statusIds))))
		AND (@locationIds = '''' OR ([Event].LocationId IN (SELECT value FROM OPENJSON(@locationIds))))
		AND (@categoryIds = '''' OR ([Event].CategoryId IN (SELECT value FROM OPENJSON(@categoryIds))))
		AND (@severityIds = '''' OR ([Event].Severity IN (SELECT value FROM OPENJSON(@severityIds))))
		AND (@responsibleIds = '''' OR ([Event].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds))))
		AND 
			(
			[Event].Title LIKE ''%''+@search+''%''
			OR [Event].Number LIKE ''%''+@search+''%''
			OR [Event].EstCost LIKE ''%''+@search+''%''
			OR [EventLocation].Name LIKE ''%''+@search+''%''
			OR [EventCategory].Name LIKE ''%''+@search+''%''
			OR [EventType].Name LIKE ''%''+@search+''%''
			OR [EventStatusList].Name LIKE ''%''+@search+''%''
			OR [Order].Number LIKE ''%''+@search+''%''
			OR COALESCE(FORMAT([Event].Deadline, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
			OR COALESCE(FORMAT([Event].Date, ''dd.MM.yyyy''), null) LIKE ''%'' + @search + ''%''
			)
    '

	-- QUERY TO RETURN RECORDS
    SET @SqlQuery = '
		SELECT *
			FROM  ( SELECT *, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM (
			Select [Event].*,
				  [Order].Number as Order_Number,
				  [Order].Name as Order_Name,
				  EventLocation.Name as Location_Name,
				  EventCategory.Name as Category_Name,
				  EventType.Name as Type_Name,
				  EventStatusList.Name as Status_Name,
				  Responsible.Name as ResponsibleName,
				  Customer.Name as CustomerName
				  FROM [Event]
				  LEFT JOIN [Order] ON [Order].Id = [Event].ProjectId
				  LEFT JOIN EventLocation ON EventLocation.Id = [Event].LocationId
				  LEFT JOIN EventCategory ON EventCategory.Id = [Event].CategoryId
				  LEFT JOIN EventType ON EventType.Id = [Event].Type
				  LEFT JOIN EventStatusList ON EventStatusList.Id = [Event].Status
				  LEFT JOIN [User] Responsible ON Responsible.Id = [Event].Responsible
				  LEFT JOIN Customer ON Customer.Id = [Event].CustomerId
			' + @CommonSearchQuery + '
			   -- Add additional fields as needed
		) AS RecordsWithRowNumbers) AS RecordsWithRowNumbers_2
		WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	'

    SET @SqlQuery = @SqlQuery + '; '
	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @type INT, @projectid int, @ids varchar(max), @statusIds varchar(max),
									@locationIds  varchar(max), @categoryIds varchar(max), @severityIds varchar(max), @responsibleIds varchar(max), @buildingId int, @customerId int',
									@offset, @limit, @search, @SortColumn, @sortOrder, @type, @projectid, @ids, @statusIds, @locationIds, @categoryIds,@severityIds, @responsibleIds, @buildingId, @customerId

	EXEC sp_recompile P_PaginateEvents
END