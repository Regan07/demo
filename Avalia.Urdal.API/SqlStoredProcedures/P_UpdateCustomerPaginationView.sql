CREATE OR ALTER PROCEDURE [dbo].[P_UpdateCustomerPaginationView]
AS
BEGIN
    -- Collect unprocessed changes for customer pagination
    DECLARE @Changes TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    INSERT INTO @Changes
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM ChangeLog
    WHERE Processed = 0 AND Purpose = 'customer_pagination' AND
        (TableName IN (
            'Customer','User','CustomerPriority','Appointment','Note','Invoice','Booking','CustomerBooking','SmsSentTrack','MailSentHistory','SystemConfiguration'
        ));

    UPDATE ChangeLog SET Processed = 1 WHERE Processed = 0 AND Purpose = 'customer_pagination';

    DECLARE @UpdateChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    DECLARE @DeleteChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    INSERT INTO @UpdateChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes WHERE OperationType = 'U' OR OperationType = 'I';

    INSERT INTO @DeleteChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes WHERE OperationType = 'D';

    ;WITH DedupCustomer AS (
        SELECT 
            c.Id,
            c.Name,
            c.Email,
            c.Custom_Number,
            c.Phone,
            c.Website,
            c.PostCode,
            c.Address,
            c.City,
            c.Country,
            c.Language,
            c.OrganizationNumber,
            c.Description,
            c.Industry,
            c.IsCustomer,
            c.IsSupplier,
            c.IsPrivateCustomer,
            c.IsActive,
            c.CustomerClub,
            c.LastServiceDate,
            c.NextServiceDate,
            c.CreatedAt,
            c.UpdatedAt,
            c.ResponsibleId,
            c.SecondaryResponsibleId,
            c.Priority,
            cp.Name AS PriorityName,
            u.Name AS ResponsibleName,
            su.Name AS SecondaryResponsibleName,
            -- Next visit: from last closed appointment + IntervalVisit
            CASE 
                WHEN DATEADD(WEEK, c.IntervalVisit, na.[Date]) > CAST(GETDATE() AS DATE) THEN DATEADD(WEEK, c.IntervalVisit, na.[Date])
                ELSE NULL
            END AS NextVisitDate,
            ln.CreatedOn AS LastNoteAddedAt,
            sms.DateOn AS LastSmsSent,
            mail.SentOn AS LastMailSent,
            li.Invoice_Date AS LastInvoiceDate,
            ISNULL(tsy.TotalSaleThisYear,0) AS TotalSaleThisYear,
            ISNULL(tsl.TotalSaleLastYear,0) AS TotalSaleLastYear,
            -- Booking/appointment derived fields
            ua.Id AS NextAppointmentId,
            ua.[Name] AS NextAppointmentName,
            ua.[Status] AS NextAppointmentStatus,
            ua.[Date] AS NextAppointmentStartDate,
            ua.[Type] AS NextAppointmentType,
            ua.StartAt AS NextAppointmentStartAt,
            ua.EndAt AS NextAppointmentEndAt,
            CASE WHEN ua.[Date] = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS IsAppointmentToday,
            CASE 
                WHEN ua.[Date] = CAST(GETDATE() AS DATE) THEN 'yellow'
                WHEN ua.[Date] < CAST(GETDATE() AS DATE) THEN 'red'
                ELSE ''
            END AS AppointmentColor,
            Booking.Id AS BookingId,
            LastCustomerBooking.Id AS CustomerBookingId,
            IIF(Booking.Id IS NOT NULL AND LastCustomerBooking.Id IS NOT NULL,
                CASE
                    WHEN LastCustomerBooking.Accepted IS NULL THEN 1
                    WHEN LastCustomerBooking.Accepted = 1 THEN 2
                    WHEN LastCustomerBooking.Accepted = 0 THEN 3
                    WHEN LastCustomerBooking.Accepted = 2 THEN 4
                END,
                0) AS LatestBookingStatus,
            'U' AS OperationType,
            ROW_NUMBER() OVER (PARTITION BY c.Id ORDER BY ch.ChangeTimestamp DESC) AS RowNum
        FROM Customer c
        JOIN @UpdateChanges ch ON ch.PrimaryKeyValue = c.Id AND ch.TableName = 'Customer'
        LEFT JOIN [User] u ON u.Id = c.ResponsibleId
        LEFT JOIN [User] su ON su.Id = c.SecondaryResponsibleId
        LEFT JOIN CustomerPriority cp ON cp.Id = c.Priority
                -- Latest booking (open & future) per customer
                LEFT JOIN CustomerBooking AS LastCustomerBooking ON LastCustomerBooking.Id = (
                        SELECT TOP(1) cb.Id
                        FROM CustomerBooking cb
                        JOIN Booking b ON b.Id = cb.MainBookingId
                        WHERE cb.RecordId = c.Id
                            AND b.ModuleId = 2              -- Customer module
                            AND b.BookingStatus = 1         -- Open
                            AND (CAST(b.BookingEnd AS DATETIME) + CAST(b.WorkHoursEnd AS DATETIME)) > GETDATE()
                        ORDER BY cb.Id DESC
                )
                LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
        -- Last closed appointment date per customer (for next visit calc)
        LEFT JOIN (
            SELECT a.CustomerId, MAX(a.StartDate) AS [Date]
            FROM Appointment a
            JOIN CalendarMeetingState s ON s.Id = a.Status
            WHERE a.StartDate IS NOT NULL AND s.WillCalculateNextVisit = 1 AND s.IsClosed = 1
            GROUP BY a.CustomerId
        ) na ON na.CustomerId = c.Id
        -- Upcoming appointment (nearest future or first non-closed)
        OUTER APPLY (
            SELECT TOP(1) a2.Id, a2.[Status], a2.[Type], a2.StartAt, a2.EndAt, a2.StartDate AS [Date], a2.[Name]
            FROM Appointment a2
            LEFT JOIN CalendarMeetingState s2 ON s2.Id = a2.Status
            WHERE a2.CustomerId = c.Id AND a2.StartDate IS NOT NULL AND (s2.IsClosed IS NULL OR s2.IsClosed != 1)
            ORDER BY a2.StartDate ASC
        ) ua
        -- Last note
        LEFT JOIN (
            SELECT n.CustomerId, MAX(n.CreatedOn) AS CreatedOn FROM Note n GROUP BY n.CustomerId
        ) ln ON ln.CustomerId = c.Id
        -- Last invoice per customer
        OUTER APPLY (
            SELECT TOP(1) inv.Invoice_Date
            FROM Invoice inv
            WHERE inv.OrderCustomer_Id = c.Id AND inv.Status = 'completed'
            ORDER BY inv.Invoice_Date DESC
        ) li
        -- Sales aggregates
        OUTER APPLY (
            SELECT SUM(Total_Sum) AS TotalSaleThisYear
            FROM Invoice invy
            WHERE invy.Customer_Id = c.Id AND YEAR(invy.CreatedOn) = YEAR(GETDATE())
        ) tsy
        OUTER APPLY (
            SELECT SUM(Total_Sum) AS TotalSaleLastYear
            FROM Invoice invl
            WHERE invl.Customer_Id = c.Id AND YEAR(invl.CreatedOn) = YEAR(GETDATE()) - 1
        ) tsl
        -- Last Sms/Mail activities
        LEFT JOIN (
            SELECT RecordId, DateOn FROM (
                SELECT RecordId, DateOn, ROW_NUMBER() OVER (PARTITION BY RecordId ORDER BY DateOn DESC) rn
                FROM SmsSentTrack WHERE ModuleId = 2
            ) x WHERE rn = 1
        ) sms ON sms.RecordId = c.Id
        LEFT JOIN (
            SELECT RecordId, SentOn FROM (
                SELECT RecordId, SentOn, ROW_NUMBER() OVER (PARTITION BY RecordId ORDER BY SentOn DESC) rn
                FROM MailSentHistory WHERE ModuleId = 2
            ) x WHERE rn = 1
        ) mail ON mail.RecordId = c.Id
    )
    MERGE CustomerPaginationView AS Target
    USING (
        SELECT * FROM DedupCustomer WHERE RowNum = 1
    ) AS Source
    ON Target.Id = Source.Id
    WHEN MATCHED AND Source.OperationType IN ('U','I') THEN
        UPDATE SET 
            Name = Source.Name,
            Email = Source.Email,
            Custom_Number = Source.Custom_Number,
            Phone = Source.Phone,
            Website = Source.Website,
            PostCode = Source.PostCode,
            Address = Source.Address,
            City = Source.City,
            Country = Source.Country,
            Language = Source.Language,
            OrganizationNumber = Source.OrganizationNumber,
            Description = Source.Description,
            Industry = Source.Industry,
            IsCustomer = Source.IsCustomer,
            IsSupplier = Source.IsSupplier,
            IsPrivateCustomer = Source.IsPrivateCustomer,
            IsActive = Source.IsActive,
            CustomerClub = Source.CustomerClub,
            LastServiceDate = Source.LastServiceDate,
            NextServiceDate = Source.NextServiceDate,
            ResponsibleId = Source.ResponsibleId,
            SecondaryResponsibleId = Source.SecondaryResponsibleId,
            Priority = Source.Priority,
            PriorityName = Source.PriorityName,
            ResponsibleName = Source.ResponsibleName,
            SecondaryResponsibleName = Source.SecondaryResponsibleName,
            NextVisitDate = Source.NextVisitDate,
            LastNoteAddedAt = Source.LastNoteAddedAt,
            LastSmsSent = Source.LastSmsSent,
            LastMailSent = Source.LastMailSent,
            LastInvoiceDate = Source.LastInvoiceDate,
            NextAppointmentId = Source.NextAppointmentId,
            NextAppointmentName = Source.NextAppointmentName,
            NextAppointmentStatus = Source.NextAppointmentStatus,
            NextAppointmentType = Source.NextAppointmentType,
            NextAppointmentStartDate = Source.NextAppointmentStartDate,
            NextAppointmentStartAt = Source.NextAppointmentStartAt,
            NextAppointmentEndAt = Source.NextAppointmentEndAt,
            IsAppointmentToday = Source.IsAppointmentToday,
            AppointmentColor = Source.AppointmentColor,
            TotalSaleThisYear = Source.TotalSaleThisYear,
            TotalSaleLastYear = Source.TotalSaleLastYear,
            BookingId = Source.BookingId,
            CustomerBookingId = Source.CustomerBookingId,
            LatestBookingStatus = Source.LatestBookingStatus,
            UpdatedAt = GETDATE()
    WHEN NOT MATCHED BY TARGET THEN
        INSERT (
            Id, Name, Email, Custom_Number, Phone, Website, PostCode, Address, City, Country,
            Language,
            OrganizationNumber, Description, Industry, IsCustomer, IsSupplier, IsPrivateCustomer, IsActive, CustomerClub,
            LastServiceDate, NextServiceDate,
            ResponsibleId, SecondaryResponsibleId, Priority, PriorityName, ResponsibleName, SecondaryResponsibleName,
            NextVisitDate, LastNoteAddedAt, LastSmsSent, LastMailSent, LastInvoiceDate,
            NextAppointmentId, NextAppointmentName, NextAppointmentStatus, NextAppointmentType, NextAppointmentStartDate, NextAppointmentStartAt, NextAppointmentEndAt,
            IsAppointmentToday, AppointmentColor, TotalSaleThisYear, TotalSaleLastYear, BookingId, CustomerBookingId, LatestBookingStatus, CreatedAt, UpdatedAt
        )
        VALUES (
            Source.Id, Source.Name, Source.Email, Source.Custom_Number, Source.Phone, Source.Website, Source.PostCode, Source.Address, Source.City, Source.Country,
            Source.Language,
            Source.OrganizationNumber, Source.Description, Source.Industry, Source.IsCustomer, Source.IsSupplier, Source.IsPrivateCustomer, Source.IsActive, Source.CustomerClub,
            Source.LastServiceDate, Source.NextServiceDate,
            Source.ResponsibleId, Source.SecondaryResponsibleId, Source.Priority, Source.PriorityName, Source.ResponsibleName, Source.SecondaryResponsibleName,
            Source.NextVisitDate, Source.LastNoteAddedAt, Source.LastSmsSent, Source.LastMailSent, Source.LastInvoiceDate,
            Source.NextAppointmentId, Source.NextAppointmentName, Source.NextAppointmentStatus, Source.NextAppointmentType, Source.NextAppointmentStartDate, Source.NextAppointmentStartAt, Source.NextAppointmentEndAt,
            Source.IsAppointmentToday, Source.AppointmentColor, Source.TotalSaleThisYear, Source.TotalSaleLastYear, Source.BookingId, Source.CustomerBookingId, Source.LatestBookingStatus, Source.CreatedAt, Source.UpdatedAt
        );

    -- Handle Customer deletions
    MERGE CustomerPaginationView AS Target
    USING (
        SELECT cl.PrimaryKeyValue AS Id, cl.OperationType FROM @DeleteChanges cl WHERE cl.TableName = 'Customer'
    ) AS Source
    ON Target.Id = Source.Id
    WHEN MATCHED AND Source.OperationType = 'D' THEN DELETE;

    -- Update from related table changes
    -- User (Responsible and SecondaryResponsible)
    UPDATE tgt SET ResponsibleName = CASE WHEN src.OperationType IN ('U','I') THEN src.Name ELSE '' END
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT u.Id, u.Name, ch.OperationType FROM [User] u JOIN @Changes ch ON ch.PrimaryKeyValue = u.Id WHERE ch.TableName = 'User'
    ) src ON tgt.ResponsibleId = src.Id;

    UPDATE tgt SET SecondaryResponsibleName = CASE WHEN src.OperationType IN ('U','I') THEN src.Name ELSE '' END
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT u.Id, u.Name, ch.OperationType FROM [User] u JOIN @Changes ch ON ch.PrimaryKeyValue = u.Id WHERE ch.TableName = 'User'
    ) src ON tgt.SecondaryResponsibleId = src.Id;

    -- CustomerPriority name
    UPDATE tgt SET PriorityName = CASE WHEN src.OperationType IN ('U','I') THEN src.PriorityName ELSE '' END
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT cp.Id, cp.Name AS PriorityName, ch.OperationType FROM CustomerPriority cp JOIN @Changes ch ON ch.PrimaryKeyValue = cp.Id WHERE ch.TableName = 'CustomerPriority'
    ) src ON tgt.Priority = src.Id;

    -- Last note
    UPDATE tgt SET LastNoteAddedAt = src.LastNoteAddedAt
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT n.CustomerId, MAX(n.CreatedOn) AS LastNoteAddedAt FROM Note n JOIN @Changes ch ON ch.PrimaryKeyValue = n.Id WHERE ch.TableName = 'Note' GROUP BY n.CustomerId
    ) src ON tgt.Id = src.CustomerId;

    -- Last Sms
    UPDATE tgt SET LastSmsSent = src.DateOn
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT s.RecordId, s.DateOn FROM SmsSentTrack s JOIN @Changes ch ON ch.PrimaryKeyValue = s.Id WHERE ch.TableName = 'SmsSentTrack'
    ) src ON tgt.Id = src.RecordId;

    -- Last Mail
    UPDATE tgt SET LastMailSent = src.SentOn
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT m.RecordId, m.SentOn FROM MailSentHistory m JOIN @Changes ch ON ch.PrimaryKeyValue = m.Id WHERE ch.TableName = 'MailSentHistory'
    ) src ON tgt.Id = src.RecordId;

    -- Last invoice date
    UPDATE tgt SET LastInvoiceDate = src.Invoice_Date
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT inv.OrderCustomer_Id AS CustomerId, MAX(inv.Invoice_Date) AS Invoice_Date
        FROM Invoice inv JOIN @Changes ch ON ch.PrimaryKeyValue = inv.Id WHERE ch.TableName = 'Invoice'
        GROUP BY inv.OrderCustomer_Id
    ) src ON tgt.Id = src.CustomerId;

    -- Sales aggregates (annual) when invoices change
    -- Previous logic summed only the invoices included in the change batch, leading to partial totals.
    -- We first identify affected customers, then re-sum ALL their invoices for current and last year.
    ;WITH AffectedCustomers AS (
        SELECT DISTINCT inv.Customer_Id
        FROM Invoice inv
        JOIN @Changes ch ON ch.PrimaryKeyValue = inv.Id AND ch.TableName = 'Invoice'
    ), Sales AS (
        SELECT inv.Customer_Id AS CustomerId,
               SUM(CASE WHEN YEAR(inv.CreatedOn) = YEAR(GETDATE()) THEN inv.Total_Sum ELSE 0 END) AS TotalSaleThisYear,
               SUM(CASE WHEN YEAR(inv.CreatedOn) = YEAR(GETDATE()) - 1 THEN inv.Total_Sum ELSE 0 END) AS TotalSaleLastYear
        FROM Invoice inv
        JOIN AffectedCustomers ac ON ac.Customer_Id = inv.Customer_Id
        GROUP BY inv.Customer_Id
    )
    UPDATE tgt
        SET TotalSaleThisYear = ISNULL(sales.TotalSaleThisYear,0),
            TotalSaleLastYear = ISNULL(sales.TotalSaleLastYear,0)
    FROM CustomerPaginationView tgt
    JOIN Sales sales ON sales.CustomerId = tgt.Id;

    -- Booking related fields recomputation for affected customers (Booking or CustomerBooking changes)
    ;WITH AffectedBookingCustomers AS (
        SELECT DISTINCT cb.RecordId AS CustomerId
        FROM CustomerBooking cb
        JOIN @Changes ch ON ch.PrimaryKeyValue = cb.Id AND ch.TableName = 'CustomerBooking'
        UNION
        SELECT DISTINCT cb2.RecordId
        FROM Booking b
        JOIN @Changes ch2 ON ch2.PrimaryKeyValue = b.Id AND ch2.TableName = 'Booking'
        JOIN CustomerBooking cb2 ON cb2.MainBookingId = b.Id
    ), LatestBooking AS (
        SELECT abc.CustomerId,
               lb.BookingId,
               lb.CustomerBookingId,
               lb.LatestBookingStatus
        FROM AffectedBookingCustomers abc
        OUTER APPLY (
            SELECT TOP(1)
                   b.Id AS BookingId,
                   cb.Id AS CustomerBookingId,
                   CASE
                        WHEN cb.Id IS NOT NULL AND b.Id IS NOT NULL THEN
                            CASE
                                WHEN cb.Accepted IS NULL THEN 1
                                WHEN cb.Accepted = 1 THEN 2
                                WHEN cb.Accepted = 0 THEN 3
                                WHEN cb.Accepted = 2 THEN 4
                            END
                        ELSE 0
                   END AS LatestBookingStatus
            FROM CustomerBooking cb
            JOIN Booking b ON b.Id = cb.MainBookingId
            WHERE cb.RecordId = abc.CustomerId
              AND b.ModuleId = 2
              AND b.BookingStatus = 1
              AND (CAST(b.BookingEnd AS DATETIME) + CAST(b.WorkHoursEnd AS DATETIME)) > GETDATE()
            ORDER BY cb.Id DESC
        ) lb
    )
    UPDATE tgt
        SET tgt.BookingId = LatestBooking.BookingId,
            tgt.CustomerBookingId = LatestBooking.CustomerBookingId,
            tgt.LatestBookingStatus = LatestBooking.LatestBookingStatus
    FROM CustomerPaginationView tgt
    JOIN LatestBooking ON LatestBooking.CustomerId = tgt.Id;

    -- Upcoming appointment info: compute again for customers affected by appointment changes
    UPDATE tgt
    SET 
        NextAppointmentId = src.Id,
        NextAppointmentName = src.[Name],
        NextAppointmentStatus = src.[Status],
        NextAppointmentType = src.[Type],
        NextAppointmentStartDate = src.[Date],
        NextAppointmentStartAt = src.StartAt,
        NextAppointmentEndAt = src.EndAt,
        IsAppointmentToday = CASE WHEN src.[Date] = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END,
        AppointmentColor = CASE WHEN src.[Date] = CAST(GETDATE() AS DATE) THEN 'yellow' WHEN src.[Date] < CAST(GETDATE() AS DATE) THEN 'red' ELSE '' END
    FROM CustomerPaginationView tgt
    JOIN (
        SELECT a.CustomerId, a.Id, a.[Name], a.[Status], a.[Type], a.StartDate AS [Date], a.StartAt, a.EndAt
        FROM Appointment a JOIN @Changes ch ON ch.PrimaryKeyValue = a.Id WHERE ch.TableName = 'Appointment'
    ) src ON tgt.Id = src.CustomerId;

    -- Clean processed entries older than 5 minutes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;
END
