CREATE OR ALTER PROCEDURE [dbo].[P_GetEventPaginationTotalCount]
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

	SELECT Count(*) FROM (
			Select [Event].Id
			FROM [Event]
			LEFT JOIN [Order] ON [Order].Id = [Event].ProjectId
			LEFT JOIN EventLocation ON EventLocation.Id = [Event].LocationId
			LEFT JOIN EventCategory ON EventCategory.Id = [Event].CategoryId
			LEFT JOIN EventType ON EventType.Id = [Event].Type
			LEFT JOIN EventStatusList ON EventStatusList.Id = [Event].Status
		WHERE
		(@type = 0 OR (@type = [Event].Type))
		AND (@buildingId = 0 OR (@buildingId = [Event].BuildingId))
		AND (@customerId = 0 OR (@customerId = [Event].CustomerId))
		AND (@projectid = 0 OR (@projectid = [Event].ProjectId))
		AND (@ids = '' OR ([Event].Id IN (SELECT value FROM OPENJSON(@ids))))
		AND (@statusIds = '' OR ([Event].Status IN (SELECT value FROM OPENJSON(@statusIds))))
		AND (@locationIds = '' OR ([Event].LocationId IN (SELECT value FROM OPENJSON(@locationIds))))
		AND (@categoryIds = '' OR ([Event].CategoryId IN (SELECT value FROM OPENJSON(@categoryIds))))
		AND (@severityIds = '' OR ([Event].Severity IN (SELECT value FROM OPENJSON(@severityIds))))
		AND (@responsibleIds = '' OR ([Event].Responsible IN (SELECT value FROM OPENJSON(@responsibleIds))))
		AND 
			(
			[Event].Title LIKE '%'+@search+'%'
			OR [Event].Number LIKE '%'+@search+'%'
			OR [Event].EstCost LIKE '%'+@search+'%'
			OR [EventLocation].Name LIKE '%'+@search+'%'
			OR [EventCategory].Name LIKE '%'+@search+'%'
			OR [EventType].Name LIKE '%'+@search+'%'
			OR [EventStatusList].Name LIKE '%'+@search+'%'
			OR [Order].Number LIKE '%'+@search+'%'
			OR COALESCE(FORMAT([Event].Deadline, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
			OR COALESCE(FORMAT([Event].Date, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
			)) As Records 
		
	EXEC sp_recompile P_GetEventPaginationTotalCount

END