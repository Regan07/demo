CREATE OR ALTER  PROCEDURE [dbo].[P_PaginateCustomers]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @customerTypes NVARCHAR(MAX),
    @status int,
    @customerpriority int,
	@ids varchar(MAX),
	@responsibleIds varchar(MAX),
	@secondaryResponsibleIds varchar(MAX),
	@nextVisitFrom datetime,
	@nextVisitTill datetime,
	@meetingstatusid int,
	@meetingtypeid int,
	@lastNoteAddedAtFrom datetime,
	@lastNoteAddedAtTill datetime,
	@zipfrom int,
	@zipto int,
	@havingWithPastIncompleteAppointment int,
	@showRecordsByResponsibleFor int, -- 1-Primary or Secondary; 2-Primary; 3-Secondary
	@showAvailable bit, -- Show available - consider primary responsible alone
	@userId int,
	@showOnlyAvailable bit,
	@customerClub int,
	@globalsearchcustomername bit,
	@lastinvoicedatefrom varchar(50),
	@lastinvoicedateto varchar(50),
	@lastservicedatefrom varchar(50),
	@lastservicedateto varchar(50),
	@nextservicedatefrom varchar(50),
	@nextservicedateto varchar(50),
	@latestbookingstatus varchar(MAX),
	@citiesfilter varchar(MAX) = ''
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery NVARCHAR(MAX)
	DECLARE @NextVisitFilterQuery NVARCHAR(MAX)

	-- Precompute latest booking status list into a temp table to avoid per-row OPENJSON evaluation
	IF OBJECT_ID('tempdb..#LatestBookingStatus') IS NOT NULL DROP TABLE #LatestBookingStatus;
	CREATE TABLE #LatestBookingStatus (StatusId INT NOT NULL PRIMARY KEY);
	IF (ISNULL(LTRIM(RTRIM(@latestbookingstatus)),'') <> '')
	BEGIN
		INSERT INTO #LatestBookingStatus(StatusId)
		SELECT DISTINCT TRY_CAST([value] AS INT)
		FROM OPENJSON(@latestbookingstatus)
		WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	END

	-- Materialize other JSON list parameters to avoid repeated OPENJSON scans inside dynamic SQL
	IF OBJECT_ID('tempdb..#CustomerTypes') IS NOT NULL DROP TABLE #CustomerTypes;
	CREATE TABLE #CustomerTypes (Id INT NOT NULL PRIMARY KEY);
	IF (@customerTypes <> '')
	BEGIN
		INSERT INTO #CustomerTypes(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@customerTypes) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	END

	IF OBJECT_ID('tempdb..#RespIds') IS NOT NULL DROP TABLE #RespIds;
	CREATE TABLE #RespIds (Id INT NOT NULL PRIMARY KEY);
	IF (@responsibleIds <> '')
	BEGIN
		INSERT INTO #RespIds(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@responsibleIds) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	END

	IF OBJECT_ID('tempdb..#SecRespIds') IS NOT NULL DROP TABLE #SecRespIds;
	CREATE TABLE #SecRespIds (Id INT NOT NULL PRIMARY KEY);
	IF (@secondaryResponsibleIds <> '')
	BEGIN
		INSERT INTO #SecRespIds(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@secondaryResponsibleIds) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	END

	IF OBJECT_ID('tempdb..#Cities') IS NOT NULL DROP TABLE #Cities;
	CREATE TABLE #Cities (City NVARCHAR(255) NOT NULL PRIMARY KEY);
	IF (@citiesfilter <> '')
	BEGIN
		INSERT INTO #Cities(City)
		SELECT DISTINCT TRY_CAST([value] AS NVARCHAR(255)) FROM OPENJSON(@citiesfilter) WHERE TRY_CAST([value] AS NVARCHAR(255)) IS NOT NULL;
	END

	IF OBJECT_ID('tempdb..#Ids') IS NOT NULL DROP TABLE #Ids;
	CREATE TABLE #Ids (Id INT NOT NULL PRIMARY KEY);
	IF (@ids <> '')
	BEGIN
		INSERT INTO #Ids(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@ids) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	END

    -- COMMON SEARCH QUERY
	SET @CommonSearchQuery = '
	WHERE 
		(
			@customerTypes = ''''
			OR EXISTS (
				SELECT 1 FROM #CustomerTypes ct
				WHERE (ct.Id = 3 AND IsCustomer = 1)
				   OR (ct.Id = 2 AND IsSupplier = 1)
				   OR (ct.Id = 1 AND IsPrivateCustomer = 1)
			)
		)
		AND (@status = -1 OR (@status = 1 AND IsActive = 1) OR (@status = 0 AND IsActive = 0))
		AND (@customerClub = -1 OR (@customerClub = 1 AND CustomerClub = 1) OR (@customerClub = 0 AND CustomerClub != 1))
		AND (LastNoteAddedAt >= @lastNoteAddedAtFrom OR @lastNoteAddedAtFrom IS NULL)
		AND (LastNoteAddedAt <= @lastNoteAddedAtTill OR @lastNoteAddedAtTill IS NULL)
		AND ((@zipfrom = 0 AND @zipto = 0) OR 
				(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(PostCode as int) >= @zipfrom AND TRY_CAST(PostCode as int) <= @zipto) OR
				(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(PostCode as int) >= @zipfrom) OR
				(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(PostCode as int) <= @zipto))
		AND 
		(
			(@showOnlyAvailable = 1 AND (ResponsibleId IS NULL OR ResponsibleId = 0))
			OR
			(@showOnlyAvailable = 0 AND
				(
					(
						@showRecordsByResponsibleFor = 0
						OR
						(@showRecordsByResponsibleFor = 1 AND (ResponsibleId = @userId OR SecondaryResponsibleId = @userId))
						OR
						(@showRecordsByResponsibleFor = 2 AND ResponsibleId = @userId)
						OR
						(@showRecordsByResponsibleFor = 3 AND SecondaryResponsibleId = @userId)
					)
					OR 
					(@showAvailable = 1 AND (ResponsibleId IS NULL OR ResponsibleId = 0))
				)
			)
		)
		AND (@ids = '''' OR EXISTS (SELECT 1 FROM #Ids i WHERE i.Id = CustomerPaginationView.Id))
		AND (@responsibleIds = '''' OR EXISTS (SELECT 1 FROM #RespIds r WHERE r.Id = CustomerPaginationView.ResponsibleId)) -- primary responsible filter
		AND (@secondaryResponsibleIds = '''' OR EXISTS (SELECT 1 FROM #SecRespIds sr WHERE sr.Id = CustomerPaginationView.SecondaryResponsibleId)) -- secondary responsible filter
		AND (@customerpriority = 0 OR (@customerpriority = Priority))
		AND (@meetingstatusid = 0 OR (@meetingstatusid = NextAppointmentStatus))
		AND (@meetingtypeid = 0 OR (@meetingtypeid = NextAppointmentType))
		AND (@havingWithPastIncompleteAppointment = 0 OR (NextAppointmentId is not null AND NextAppointmentId > 0))
		AND (
				(@globalsearchcustomername = 0 AND 
					(Name LIKE ''%'' + @search + ''%''
					   OR Email LIKE ''%'' + @search + ''%''
					   OR Custom_Number LIKE ''%'' + @search + ''%''
					   OR Phone LIKE ''%'' + @search + ''%''
					   OR Website LIKE ''%'' + @search + ''%''
					   OR PostCode LIKE ''%'' + @search + ''%''
					   OR CustomerPaginationView.Address LIKE ''%'' + @search + ''%''
					   OR CustomerPaginationView.City LIKE ''%'' + @search + ''%''
					   OR CustomerPaginationView.Country LIKE ''%'' + @search + ''%''
					   OR OrganizationNumber LIKE ''%'' + @search + ''%''
					   OR Description LIKE ''%'' + @search + ''%''
					   OR Industry LIKE ''%'' + @search + ''%''
					   OR ResponsibleName LIKE ''%'' + @search + ''%''
					   OR SecondaryResponsibleName LIKE ''%'' + @search + ''%''
					   OR COALESCE(FORMAT(LastNoteAddedAt, ''dd.MM.yyyy HH:mm:ss''), null) LIKE ''%'' + @search + ''%'')
				) 
				OR
				(
					@globalsearchcustomername = 1 
					AND Name LIKE ''%'' + @search + ''%''
				)
		)
		AND ((@lastservicedatefrom = ''1950-01-01 00:00:00'' AND @lastservicedateto = ''9999-01-01 00:00:00'') OR (LastServiceDate >= CONVERT(DATETIME, @lastservicedatefrom, 102) AND LastServiceDate <= CONVERT(DATETIME, @lastservicedateto, 102)))
		AND ((@nextservicedatefrom = ''1950-01-01 00:00:00'' AND @nextservicedateto = ''9999-01-01 00:00:00'') OR (NextServiceDate >= CONVERT(DATETIME, @nextservicedatefrom, 102) AND NextServiceDate <= CONVERT(DATETIME, @nextservicedateto, 102)))
		AND (@citiesfilter = '''' OR EXISTS (SELECT 1 FROM #Cities c WHERE c.City = CustomerPaginationView.City))
	'
	-- NEXT VISIT FILTER

	
	 SET @NextVisitFilterQuery = IIF (@nextVisitFrom is not null or @nextVisitTill is not null, ' 
					   AND (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
							', '');
							

    -- QUERY TO RETURN RECORDS (simplified: single CTE, no extra wrapping SELECT)
	SET @SqlQuery = '
	WITH CTE AS (
		SELECT CustomerPaginationView.*, ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum,
		Building.Id AS Default_Building_Id,
		Building.Address AS Default_Building_Address,
		Building.Zip AS Default_Building_Zip,
		Building.City AS Default_Building_City
		FROM CustomerPaginationView
		LEFT JOIN (
			SELECT 
				cb.Customer_Id,
				cb.Building_Id,
				ROW_NUMBER() OVER (
					PARTITION BY cb.Customer_Id 
					ORDER BY 
						CASE WHEN cb.IsMainBuilding = 1 THEN 0 ELSE 1 END,
						cb.Building_Id
				) AS rn
			FROM CustomerBuilding cb
			WHERE cb.Building_Id > 0
		) TopCustomerBuilding ON TopCustomerBuilding.Customer_Id = CustomerPaginationView.Id AND TopCustomerBuilding.rn = 1
		LEFT JOIN Building ON Building.Id = TopCustomerBuilding.Building_Id
			' + @CommonSearchQuery + '
			AND ( @latestbookingstatus = '''' OR EXISTS (SELECT 1 FROM #LatestBookingStatus lbs WHERE lbs.StatusId = LatestBookingStatus) )
			AND ((@lastinvoicedatefrom = ''1950-01-01 00:00:00'' AND @lastinvoicedateto = ''9999-01-01 00:00:00'') OR (LastInvoiceDate >= CONVERT(DATETIME, @lastinvoicedatefrom, 102) AND LastInvoiceDate <= CONVERT(DATETIME, @lastinvoicedateto, 102)))
			'+ @NextVisitFilterQuery +'
	)
	SELECT *
	FROM CTE
	WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	ORDER BY RowNum'

	EXEC sp_executesql @SqlQuery, N'@offset INT, @limit INT, @search varchar(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerTypes NVARCHAR(MAX), @status INT, @responsibleIds varchar(MAX), 
									@customerpriority INT, @nextVisitFrom datetime, @nextVisitTill datetime, @meetingstatusid int, @meetingtypeid int, @havingWithPastIncompleteAppointment int, 
									@secondaryResponsibleIds varchar(MAX), @showRecordsByResponsibleFor int, @showAvailable bit, @userId int, @showOnlyAvailable bit, @customerClub int, @globalsearchcustomername int,
									@lastNoteAddedAtFrom datetime, @lastNoteAddedAtTill datetime, @zipfrom int, @zipto int, @ids varchar(MAX), @lastinvoicedatefrom varchar(50), @lastinvoicedateto varchar(50), @lastservicedatefrom varchar(50),
									@lastservicedateto varchar(50), @nextservicedatefrom varchar(50), @nextservicedateto varchar(50), @latestbookingstatus varchar(MAX), @citiesfilter varchar(MAX)',
                                    @offset, @limit, @search, @SortColumn, @sortOrder, @customerTypes, @status, @responsibleIds,
									@customerpriority, @nextVisitFrom, @nextVisitTill, @meetingstatusid, @meetingtypeid, @havingWithPastIncompleteAppointment, 
									@secondaryResponsibleIds, @showRecordsByResponsibleFor, @showAvailable, @userId, @showOnlyAvailable, @customerClub, @globalsearchcustomername,
									@lastNoteAddedAtFrom, @lastNoteAddedAtTill, @zipfrom, @zipto, @ids, @lastinvoicedatefrom, @lastinvoicedateto, @lastservicedatefrom, @lastservicedateto, @nextservicedatefrom,
									@nextservicedateto, @latestbookingstatus, @citiesfilter


    EXEC sp_recompile P_PaginateCustomers
END