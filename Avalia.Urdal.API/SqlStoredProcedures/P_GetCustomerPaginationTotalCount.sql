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


	IF OBJECT_ID('tempdb..#NextAppointments') IS NOT NULL
		DROP TABLE #NextAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #NextAppointments (CustomerId INT, [Date] DATE);
	INSERT INTO #NextAppointments (CustomerId, [Date])
		SELECT
			Customer.Id,
			MIN(Appointment.StartDate) AS [Date]
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate >= CAST(GETDATE() AS Date)
			AND AppointmentStatus.WillCalculateNextVisit = 1
		GROUP BY
			Customer.Id;

	IF OBJECT_ID('tempdb..#UpcomingAppointments') IS NOT NULL
		DROP TABLE #UpcomingAppointments;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #UpcomingAppointments (CustomerId INT, [Date] DATE, Id INT, [Status] int, [Type] int, StartAt varchar(100), EndAt varchar(100), [Name] varchar(255));
	INSERT INTO #UpcomingAppointments (CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name])
	Select CustomerId, [Date], Id, [Status], [Type], StartAt, EndAt, [Name] from (SELECT
			Customer.Id AS CustomerId,
			Appointment.Id AS Id,
			Appointment.Status AS [Status],
			Appointment.Type AS [Type],
			Appointment.StartAt AS StartAt,
			Appointment.EndAt AS EndAt,
			Appointment.StartDate AS [Date],
			Appointment.Name AS [Name],
			ROW_NUMBER() OVER (PARTITION BY Customer.Id ORDER BY Appointment.StartDate ASC) AS rn
		FROM
			Customer
		LEFT JOIN 
			Appointment ON Appointment.CustomerId = Customer.Id
		LEFT JOIN 
			CalendarMeetingState AS AppointmentStatus ON AppointmentStatus.Id = Appointment.Status
		WHERE 
			Appointment.StartDate IS NOT NULL
			AND (AppointmentStatus.IsClosed IS NULL OR AppointmentStatus.IsClosed != 1)) as results WHERE results.rn = 1;

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	SELECT count(*) FROM (SELECT  Customer.*,
							CustomerLastNote.CreatedOn As LastNoteAddedAt,
							U.Name as ResponsibleName,
							IIF(((DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] IS NULL, NULL, lad.[Date]))) >  CAST(GETDATE() AS Date)),
								 (DATEADD(WEEK, Customer.IntervalVisit, IIF(lad.[Date] IS NULL, NULL, lad.[Date]))),
								NULL) as NextVisitDate,
							-- DATEADD(MONTH, Customer.IntervalVisit, IIF(lad.[Date] is null, NULL, lad.[Date])) as NextVisitDate
							Booking.Id As BookingId,
							LastCustomerBooking.Id As CustomerBookingId,
							LastInvoice.Invoice_Date As LastInvoiceDate,
							IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
								Case
									When LastCustomerBooking.Accepted is null Then 1
									When LastCustomerBooking.Accepted = 1 Then 2
									When LastCustomerBooking.Accepted = 0 Then 3
									When LastCustomerBooking.Accepted = 2 Then 4
								End
							), 0) As LatestBookingStatus
							FROM [dbo].[Customer] AS Customer
							LEFT JOIN #NextAppointments as lad ON lad.CustomerId = Customer.Id
							LEFT JOIN [dbo].[User] AS U ON Customer.ResponsibleId = U.Id
							LEFT JOIN [dbo].[User] AS secondaryResponsible ON Customer.SecondaryResponsibleId = secondaryResponsible.Id
							LEFT JOIN #UpcomingAppointments as UpcomingAppointment ON UpcomingAppointment.CustomerId = Customer.Id
							LEFT JOIN (SELECT Note.CustomerId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.CustomerId) AS CustomerLastNote ON Customer.Id = CustomerLastNote.CustomerId
							LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
								Select TOP(1) [CustomerBooking].Id 
								FROM [CustomerBooking]
								JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
								WHERE [CustomerBooking].RecordId = [Customer].Id
									AND [Booking].ModuleId = 2 -- 2 = Customer
									AND [Booking].BookingStatus = 1 -- 1 = Open
									AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
								ORDER BY [CustomerBooking].Id DESC
							)
							LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
							OUTER APPLY (
								SELECT TOP(1) O_Invoice.Invoice_Date
								FROM Invoice AS O_Invoice
								WHERE O_Invoice.OrderCustomer_Id = Customer.Id
									AND O_Invoice.Status = 'completed'
								ORDER BY O_Invoice.Invoice_Date DESC
							) AS LastInvoice
							WHERE 
									
							(
								@customerTypes = ''
								OR (
									(3 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsCustomer = 1)
									OR (2 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsSupplier = 1)
									OR (1 IN (SELECT value FROM OPENJSON(@customerTypes)) AND Customer.IsPrivateCustomer = 1)
								)
							)
							AND ((@status = -1) OR (@status = 1 AND Customer.IsActive = 1) OR (@status = 0 AND Customer.IsActive = 0))
							AND (@customerClub = -1 OR (@customerClub = 1 AND Customer.CustomerClub = 1) OR (@customerClub = 0 AND (Customer.CustomerClub = 0 OR Customer.CustomerClub IS NULL) ))
							AND (CustomerLastNote.CreatedOn >= @lastNoteAddedAtFrom OR @lastNoteAddedAtFrom IS NULL)
							AND (CustomerLastNote.CreatedOn <= @lastNoteAddedAtTill OR @lastNoteAddedAtTill IS NULL)
							AND ((@zipfrom = 0 AND @zipto = 0) OR 
									(@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer.PostCode as int) >= @zipfrom AND TRY_CAST(Customer.PostCode as int) <= @zipto) OR
									(@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer.PostCode as int) >= @zipfrom) OR
									(@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer.PostCode as int) <= @zipto))
							AND 
							(
								(@showOnlyAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
								OR
								(@showOnlyAvailable = 0 AND
									(
										(
											@showRecordsByResponsibleFor = 0
											OR
											(@showRecordsByResponsibleFor = 1 AND (Customer.ResponsibleId = @userId OR Customer.SecondaryResponsibleId = @userId))
											OR
											(@showRecordsByResponsibleFor = 2 AND Customer.ResponsibleId = @userId)
											OR
											(@showRecordsByResponsibleFor = 3 AND Customer.SecondaryResponsibleId = @userId)
										)
										OR 
										(@showAvailable = 1 AND (Customer.ResponsibleId IS NULL OR Customer.ResponsibleId = 0))
									)
								)
							)
							AND (@ids = '' OR (Customer.Id IN (SELECT value FROM OPENJSON(@ids)))) -- primary responsible filter
							AND (@responsibleIds = '' OR (Customer.ResponsibleId IN (SELECT value FROM OPENJSON(@responsibleIds)))) -- primary responsible filter
							AND (@secondaryResponsibleIds = '' OR (Customer.SecondaryResponsibleId IN (SELECT value FROM OPENJSON(@secondaryResponsibleIds)))) -- secondary responsible filter
							AND ((@customerpriority = 0) OR (@customerpriority = Customer.Priority))
							AND (@meetingstatusid = 0 OR (@meetingstatusid = UpcomingAppointment.[Status]))
							AND (@meetingtypeid = 0 OR (@meetingtypeid = UpcomingAppointment.Type))
							AND (@havingWithPastIncompleteAppointment = 0 OR (UpcomingAppointment.Id is not null AND UpcomingAppointment.Id > 0))
							AND (
									(@globalsearchcustomername = 0 AND 
										(Customer.Name LIKE '%' + @search + '%'
										   OR Customer.Email LIKE '%' + @search + '%'
										   OR Customer.Custom_Number LIKE '%' + @search + '%'
										   OR Customer.Phone LIKE '%' + @search + '%'
										   OR Customer.Website LIKE '%' + @search + '%'
										   OR Customer.PostCode LIKE '%' + @search + '%'
										   OR Customer.Address LIKE '%' + @search + '%'
										   OR Customer.City LIKE '%' + @search + '%'
										   OR Customer.Country LIKE '%' + @search + '%'
										   OR Customer.OrganizationNumber LIKE '%' + @search + '%'
										   OR Customer.Description LIKE '%' + @search + '%'
										   OR Customer.Industry LIKE '%' + @search + '%'
										   OR U.Name LIKE '%' + @search + '%'
										   OR secondaryResponsible.Name LIKE '%' + @search + '%'
										   OR COALESCE(FORMAT(CustomerLastNote.CreatedOn, 'dd.MM.yyyy HH:mm:ss'), null) LIKE '%' + @search + '%')
									) 
									OR
									(
										@globalsearchcustomername = 1 
										AND Customer.Name LIKE '%' + @search + '%'
									)
							)
							AND ((@lastservicedatefrom = '1950-01-01 00:00:00' AND @lastservicedateto = '9999-01-01 00:00:00') OR (Customer.LastServiceDate >= CONVERT(DATETIME, @lastservicedatefrom, 102) AND Customer.LastServiceDate <= CONVERT(DATETIME, @lastservicedateto, 102)))
							AND ((@nextservicedatefrom = '1950-01-01 00:00:00' AND @nextservicedateto = '9999-01-01 00:00:00') OR (Customer.NextServiceDate >= CONVERT(DATETIME, @nextservicedatefrom, 102) AND Customer.NextServiceDate <= CONVERT(DATETIME, @nextservicedateto, 102)))
							AND (@citiesfilter = '' OR (Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter))))
           -- Add additional fields as needed
    ) AS CustomersWithRowNumbers
	WHERE (NextVisitDate >= @nextVisitFrom OR @nextVisitFrom IS NULL)
							AND (NextVisitDate <= @nextVisitTill OR @nextVisitTill IS NULL)
		AND (@latestbookingstatus = '' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
		AND ((@lastinvoicedatefrom = '1950-01-01 00:00:00' AND @lastinvoicedateto = '9999-01-01 00:00:00') OR (LastInvoiceDate >= CONVERT(DATETIME, @lastinvoicedatefrom, 102) AND LastInvoiceDate <= CONVERT(DATETIME, @lastinvoicedateto, 102)))
		
	EXEC sp_recompile P_GetCustomerPaginationTotalCount

END