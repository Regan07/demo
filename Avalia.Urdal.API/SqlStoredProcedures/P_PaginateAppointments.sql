CREATE OR ALTER PROCEDURE [dbo].[P_PaginateAppointments]
    @offset INT,  
    @limit INT,  
    @search VARCHAR(255), 
    @SortColumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @user_id INT,
    @leadIds VARCHAR(MAX),
    @customerIds VARCHAR(MAX),
    @orderIds VARCHAR(MAX),
    @typeIds VARCHAR(MAX),
    @statusIds VARCHAR(MAX),
    @appointmentForIds VARCHAR(MAX),
    @dateFrom DATETIME,
    @dateTill DATETIME,
    @myAppointmentOnly INT
AS
BEGIN  
    SET NOCOUNT ON;  
    DECLARE @SqlQuery NVARCHAR(MAX);

    -- Validate sort order to ensure it is either ASC or DESC
    SET @sortOrder = CASE WHEN UPPER(@sortOrder) = 'ASC' THEN 'ASC' ELSE 'DESC' END;

    -- Construct the dynamic SQL query
    SET @SqlQuery = N'
    WITH Records AS
    (
        SELECT  
            Appointment.Id,
            Appointment.Name,
            Appointment.Description,
            Appointment.OrderId,
            Appointment.CustomerId,
            Appointment.LeadId,
            Appointment.[Type],
            Appointment.[Status],
            Appointment.AppointmentFor,
            Appointment.Responsible,
			Appointment.StartAt,
			Appointment.EndAt,
            IIF([Order].Id IS NOT NULL, OrderCustomer.Name, [Customer].Name) AS Customer_Name,
            IIF([Order].Id IS NOT NULL, OrderCustomer.Id, Appointment.CustomerId) AS Customer_Id,
            [Order].Name AS Order_Name,
            [Order].Number AS Order_Number,
            [Lead].Name AS Lead_Name,
            ct.Name AS TypeName,
            ct.ShortName AS TypeShortName,
            cs.Name AS StatusName,
            cs.ShortName AS StatusShortName,
            AppointmentFor.Name AS AppointmentForName,
            AppointmentOccurrence.Id AS Occurrence_Id,
            AppointmentOccurrence.Status AS Occurrence_Status,
            COALESCE(AppointmentOccurrence.StartDate, Appointment.StartDate) AS StartDate,
            COALESCE(AppointmentOccurrence.EndDate, Appointment.EndDate) AS EndDate
        FROM Appointment
        LEFT JOIN [Order] ON [Order].Id = Appointment.OrderId
        LEFT JOIN [Customer] ON Customer.Id = Appointment.CustomerId
        LEFT JOIN [Customer] AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
        LEFT JOIN [Lead] ON [Lead].Id = Appointment.LeadId
        LEFT JOIN CalendarMeetingType AS ct ON ct.Id = Appointment.[Type]
        LEFT JOIN CalendarMeetingState AS cs ON cs.Id = Appointment.[Status]
        LEFT JOIN [User] AS AppointmentFor ON AppointmentFor.Id = Appointment.AppointmentFor
        LEFT JOIN AppointmentOccurrence ON AppointmentOccurrence.AppointmentId = Appointment.Id
        WHERE 
            (@statusIds = '''' OR (ISJSON(@statusIds) = 1 AND (Appointment.Status IN (SELECT value FROM OPENJSON(@statusIds)))))  
            AND (@typeIds = '''' OR (ISJSON(@typeIds) = 1 AND (Appointment.Type IN (SELECT value FROM OPENJSON(@typeIds)))))  
            AND (@leadIds = '''' OR (ISJSON(@leadIds) = 1 AND (Appointment.LeadId IN (SELECT value FROM OPENJSON(@leadIds)))))  
            AND (@customerIds = '''' OR (ISJSON(@customerIds) = 1 AND (Appointment.CustomerId IN (SELECT value FROM OPENJSON(@customerIds)))))  
            AND (@orderIds = '''' OR (ISJSON(@orderIds) = 1 AND (Appointment.OrderId IN (SELECT value FROM OPENJSON(@orderIds)))))  
            AND (@appointmentForIds = '''' OR (ISJSON(@appointmentForIds) = 1 AND (Appointment.AppointmentFor IN (SELECT value FROM OPENJSON(@appointmentForIds)))))  
            AND (@dateFrom IS NULL OR COALESCE(AppointmentOccurrence.StartDate, Appointment.StartDate) >= @dateFrom) 
            AND (@dateTill IS NULL OR COALESCE(AppointmentOccurrence.StartDate, Appointment.StartDate) <= @dateTill) 
            AND (@myAppointmentOnly = 0 OR 
                ((@user_id = Appointment.AppointmentFor) 
                OR (Appointment.Responsible IS NOT NULL AND Appointment.Responsible != '''' AND ISJSON(Appointment.Responsible) = 1 AND @user_id IN (SELECT value FROM OPENJSON(Appointment.Responsible))))
            )
    )
    
    SELECT *, 
        COUNT(*) OVER() AS Total 
    FROM Records 
    WHERE
        ( 
            Name LIKE ''%'' + @search + ''%''
            OR CONVERT(VARCHAR(25), StartDate, 126) LIKE ''%'' + @search + ''%''
            OR Customer_Name LIKE ''%'' + @search + ''%''
            OR Order_Name LIKE ''%'' + @search + ''%''
            OR Order_Number LIKE ''%'' + @search + ''%''
            OR Lead_Name LIKE ''%'' + @search + ''%''
            OR TypeShortName LIKE ''%'' + @search + ''%''
            OR TypeName LIKE ''%'' + @search + ''%''
            OR StatusName LIKE ''%'' + @search + ''%''
            OR StatusShortName LIKE ''%'' + @search + ''%''
            OR AppointmentForName LIKE ''%'' + @search + ''%''
            OR COALESCE(FORMAT(StartDate, ''dd.MM.yyyy''), NULL) LIKE ''%'' + @search + ''%''
        )
		';
		-- Append the ORDER BY clause
		SET @SqlQuery = @SqlQuery + N' 
		ORDER BY ' + QUOTENAME(@SortColumn) + N' ' + @sortOrder;

		-- Conditionally append StartDate ordering if not the primary sort column
		IF @SortColumn NOT LIKE 'StartDate'
			SET @SqlQuery = @SqlQuery + N', StartDate ' + @sortOrder;

		-- Append pagination
		SET @SqlQuery = @SqlQuery + N'
		OFFSET ' + CAST(@offset AS NVARCHAR(MAX)) + N' ROWS 
		FETCH NEXT ' + CAST(@limit AS NVARCHAR(MAX)) + N' ROWS ONLY;';

    -- Execute the dynamic SQL query
    EXEC sp_executesql @SqlQuery, 
        N'@offset INT, @limit INT, @search VARCHAR(255), @SortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @user_id INT, @leadIds VARCHAR(MAX), @customerIds VARCHAR(MAX), @orderIds VARCHAR(MAX), @typeIds VARCHAR(MAX), @statusIds VARCHAR(MAX), @appointmentForIds VARCHAR(MAX), @dateFrom DATETIME, @dateTill DATETIME, @myAppointmentOnly INT',
        @offset, @limit, @search, @SortColumn, @sortOrder, @user_id, @leadIds, @customerIds, @orderIds, @typeIds, @statusIds, @appointmentForIds, @dateFrom, @dateTill, @myAppointmentOnly;

    -- Recompile the stored procedure to ensure up-to-date performance optimization
    EXEC sp_recompile P_PaginateAppointments;
END;