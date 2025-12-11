CREATE OR ALTER PROCEDURE [dbo].[P_GetCustomerPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),  
	@customerTypes NVARCHAR(MAX),
    @status int,
    @customerpriority int,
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
	@ids varchar(MAX),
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
	-- Materialize JSON arrays into temp tables to avoid repeated OPENJSON scans
	IF OBJECT_ID('tempdb..#LatestBookingStatus') IS NOT NULL DROP TABLE #LatestBookingStatus;
	IF OBJECT_ID('tempdb..#Ids') IS NOT NULL DROP TABLE #Ids;
	IF OBJECT_ID('tempdb..#RespIds') IS NOT NULL DROP TABLE #RespIds;
	IF OBJECT_ID('tempdb..#SecRespIds') IS NOT NULL DROP TABLE #SecRespIds;
	IF OBJECT_ID('tempdb..#Cities') IS NOT NULL DROP TABLE #Cities;
	IF OBJECT_ID('tempdb..#CustomerTypes') IS NOT NULL DROP TABLE #CustomerTypes;

	CREATE TABLE #LatestBookingStatus (Id INT PRIMARY KEY);
	CREATE TABLE #Ids (Id INT PRIMARY KEY);
	CREATE TABLE #RespIds (Id INT PRIMARY KEY);
	CREATE TABLE #SecRespIds (Id INT PRIMARY KEY);
	CREATE TABLE #Cities (City NVARCHAR(255) PRIMARY KEY);
	CREATE TABLE #CustomerTypes (Id INT PRIMARY KEY);

	IF (ISNULL(LTRIM(RTRIM(@latestbookingstatus)),'') <> '')
		INSERT INTO #LatestBookingStatus(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@latestbookingstatus) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	IF (@ids <> '')
		INSERT INTO #Ids(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@ids) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	IF (@responsibleIds <> '')
		INSERT INTO #RespIds(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@responsibleIds) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	IF (@secondaryResponsibleIds <> '')
		INSERT INTO #SecRespIds(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@secondaryResponsibleIds) WHERE TRY_CAST([value] AS INT) IS NOT NULL;
	IF (@citiesfilter <> '')
		INSERT INTO #Cities(City)
		SELECT DISTINCT TRY_CAST([value] AS NVARCHAR(255)) FROM OPENJSON(@citiesfilter) WHERE TRY_CAST([value] AS NVARCHAR(255)) IS NOT NULL;
	IF (@customerTypes <> '')
		INSERT INTO #CustomerTypes(Id)
		SELECT DISTINCT TRY_CAST([value] AS INT) FROM OPENJSON(@customerTypes) WHERE TRY_CAST([value] AS INT) IS NOT NULL;

	-- Now execute the count query using temp tables
	SELECT COUNT(1)
	FROM CustomerPaginationView AS C
	WHERE 
		(
			@customerTypes = ''
			OR EXISTS (
				SELECT 1 FROM #CustomerTypes ct
				WHERE (ct.Id = 3 AND C.IsCustomer = 1)
				   OR (ct.Id = 2 AND C.IsSupplier = 1)
				   OR (ct.Id = 1 AND C.IsPrivateCustomer = 1)
			)
		)
		AND ((@status = -1) OR (@status = 1 AND C.IsActive = 1) OR (@status = 0 AND C.IsActive = 0))
		AND (@customerClub = -1 OR (@customerClub = 1 AND C.CustomerClub = 1) OR (@customerClub = 0 AND (C.CustomerClub = 0 OR C.CustomerClub IS NULL) ))
		AND (C.LastNoteAddedAt >= @lastNoteAddedAtFrom OR @lastNoteAddedAtFrom IS NULL)
		AND (C.LastNoteAddedAt <= @lastNoteAddedAtTill OR @lastNoteAddedAtTill IS NULL)
		AND ((@zipfrom = 0 AND @zipto = 0) OR 
				(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(C.PostCode as int) >= @zipfrom AND TRY_CAST(C.PostCode as int) <= @zipto) OR
				(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(C.PostCode as int) >= @zipfrom) OR
				(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(C.PostCode as int) <= @zipto))
		AND 
		(
			(@showOnlyAvailable = 1 AND (C.ResponsibleId IS NULL OR C.ResponsibleId = 0))
			OR
			(@showOnlyAvailable = 0 AND
				(
					(
						@showRecordsByResponsibleFor = 0
						OR
						(@showRecordsByResponsibleFor = 1 AND (C.ResponsibleId = @userId OR C.SecondaryResponsibleId = @userId))
						OR
						(@showRecordsByResponsibleFor = 2 AND C.ResponsibleId = @userId)
						OR
						(@showRecordsByResponsibleFor = 3 AND C.SecondaryResponsibleId = @userId)
					)
					OR 
					(@showAvailable = 1 AND (C.ResponsibleId IS NULL OR C.ResponsibleId = 0))
				)
			)
		)
		AND (@ids = '' OR EXISTS (SELECT 1 FROM #Ids i WHERE i.Id = C.Id))
		AND (@responsibleIds = '' OR EXISTS (SELECT 1 FROM #RespIds r WHERE r.Id = C.ResponsibleId))
		AND (@secondaryResponsibleIds = '' OR EXISTS (SELECT 1 FROM #SecRespIds sr WHERE sr.Id = C.SecondaryResponsibleId))
		AND ((@customerpriority = 0) OR (@customerpriority = C.Priority))
		AND (@meetingstatusid = 0 OR (@meetingstatusid = C.NextAppointmentStatus))
		AND (@meetingtypeid = 0 OR (@meetingtypeid = C.NextAppointmentType))
		AND (@havingWithPastIncompleteAppointment = 0 OR (C.NextAppointmentId is not null AND C.NextAppointmentId > 0))
		AND (
				(@globalsearchcustomername = 0 AND 
					(C.Name LIKE '%' + @search + '%'
					   OR C.Email LIKE '%' + @search + '%'
					   OR C.Custom_Number LIKE '%' + @search + '%'
					   OR C.Phone LIKE '%' + @search + '%'
					   OR C.Website LIKE '%' + @search + '%'
					   OR C.PostCode LIKE '%' + @search + '%'
					   OR C.Address LIKE '%' + @search + '%'
					   OR C.City LIKE '%' + @search + '%'
					   OR C.Country LIKE '%' + @search + '%'
					   OR C.OrganizationNumber LIKE '%' + @search + '%'
					   OR C.Description LIKE '%' + @search + '%'
					   OR C.Industry LIKE '%' + @search + '%'
					   OR C.ResponsibleName LIKE '%' + @search + '%'
					   OR C.SecondaryResponsibleName LIKE '%' + @search + '%'
					   OR COALESCE(FORMAT(C.LastNoteAddedAt, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%')
				) 
				OR
				(
					@globalsearchcustomername = 1 
					AND C.Name LIKE '%' + @search + '%'
				)
		)
		AND (C.NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
		AND (C.NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
		AND ((@lastservicedatefrom = '1950-01-01 00:00:00' AND @lastservicedateto = '9999-01-01 00:00:00') OR (C.LastServiceDate >= CONVERT(DATETIME, @lastservicedatefrom, 102) AND C.LastServiceDate <= CONVERT(DATETIME, @lastservicedateto, 102)))
		AND ((@nextservicedatefrom = '1950-01-01 00:00:00' AND @nextservicedateto = '9999-01-01 00:00:00') OR (C.NextServiceDate >= CONVERT(DATETIME, @nextservicedatefrom, 102) AND C.NextServiceDate <= CONVERT(DATETIME, @nextservicedateto, 102)))
		AND (@latestbookingstatus = '' OR EXISTS (SELECT 1 FROM #LatestBookingStatus lbs WHERE lbs.Id = C.LatestBookingStatus))
		AND ((@lastinvoicedatefrom = '1950-01-01 00:00:00' AND @lastinvoicedateto = '9999-01-01 00:00:00') OR (C.LastInvoiceDate >= CONVERT(DATETIME, @lastinvoicedatefrom, 102) AND C.LastInvoiceDate <= CONVERT(DATETIME, @lastinvoicedateto, 102)))
		AND (@citiesfilter = '' OR EXISTS (SELECT 1 FROM #Cities cc WHERE cc.City = C.City));

	EXEC sp_recompile P_GetCustomerPaginationTotalCount

END