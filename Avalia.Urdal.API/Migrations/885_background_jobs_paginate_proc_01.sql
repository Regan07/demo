CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateBackgroundJobs]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255), 
    @SortColumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
	@action varchar(max),
	@status varchar(max),
	@createdByIds varchar(MAX),
	@createdDateFrom datetime,
	@createdDateTill datetime
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
	DECLARE @SqlQuery NVARCHAR(MAX)
	
	SET @SqlQuery = '
    SELECT  
        BackgroundJob.*,
		'''' as Model,
		CreatedBy.Name As CreatedBy_Name, 
		count(*) over() as Total 
        FROM BackgroundJob
		LEFT JOIN [User] AS CreatedBy On CreatedBy.Id = BackgroundJob.CreatedBy
		WHERE 
		(@status = '''' OR (BackgroundJob.Status IN (SELECT value FROM OPENJSON(@status)))) -- status filter
		AND (@action = '''' OR (BackgroundJob.Action IN (SELECT value FROM OPENJSON(@action)))) -- type filter
		AND (@createdByIds = '''' OR (BackgroundJob.CreatedBy IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
		AND (@createdDateFrom IS NULL OR BackgroundJob.CreatedAt >= @createdDateFrom)
		AND (@createdDateTill IS NULL OR BackgroundJob.CreatedAt <= @createdDateTill)
		AND ( 
			Action LIKE ''%''+@search+''%''
			OR Status LIKE ''%''+@search+''%''
			OR CONVERT(VARCHAR(25), CreatedAt, 126) LIKE ''%''+@search+''%''  
			OR CreatedBy.Name LIKE ''%''+@search+''%''
		)

		ORDER BY '+ QUOTENAME(@SortColumn) + N' ' + @sortOrder + N'
		offset @offset rows  
		FETCH NEXT @limit rows only'

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @action varchar(max), @status varchar(max), @createdByIds varchar(MAX), @createdDateFrom datetime, @createdDateTill datetime',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @action, @status, @createdByIds, @createdDateFrom, @createdDateTill

	EXEC sp_recompile P_PaginateBackgroundJobs
END