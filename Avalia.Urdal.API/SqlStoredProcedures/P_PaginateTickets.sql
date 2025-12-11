CREATE OR ALTER PROCEDURE [dbo].[P_PaginateTickets]
    @mailboxId INT = 0,
    @assignedTo INT = 0,
    @priority INT = 0,
    @status NVARCHAR(1000) = '',
    @categoryId INT = 0,
    @unread INT = 0,
    @type INT = 0,
    @search NVARCHAR(255) = '',
    @sortBy NVARCHAR(50) = 'modified_at',
    @sortOrder INT = 0,
    @offset INT = 0,
    @limit INT = 25,
    @customerIds NVARCHAR(1000) = ''
AS
BEGIN
    SET NOCOUNT ON;

    -- Whitelist sortBy to prevent injection
    IF @sortBy NOT IN ('modified_at', 'created_at', 'number', 'status', 'totalcommentscount',
                       'subject', 'assignedto', 'priority', 'type', 'lastrepliedon',
                       'modified_name', 'mailbox', 'mailfrom', 'customername')
    BEGIN
        SET @sortBy = 'modified_at'
    END

    DECLARE @sortDir NVARCHAR(4) = CASE WHEN @sortOrder = 1 THEN 'DESC' ELSE 'ASC' END

    DECLARE @sql NVARCHAR(MAX) = N''
    DECLARE @orderExpr NVARCHAR(100)

    SET @orderExpr = 
        CASE 
            WHEN @sortBy = 'assignedto' THEN 'assignedUser.Name'
            WHEN @sortBy = 'status' THEN 'ts.Name'
            WHEN @sortBy = 'priority' THEN 'tp.Name'
            WHEN @sortBy = 'type' THEN 'tc.Name'
            WHEN @sortBy = 'modified_name' THEN 'modifiedUser.Name'
            WHEN @sortBy = 'mailbox' THEN 'm.Name'
            WHEN @sortBy = 'mailfrom' THEN 't.FromEmail'
            WHEN @sortBy = 'customername' THEN '[Customer].Name'
            ELSE 't.' + QUOTENAME(@sortBy)
        END

    SET @sql = '
    ;WITH FilteredTickets AS (
        SELECT t.*, CommentsCount.TotalCommentsCount
        FROM Ticket t
        OUTER APPLY (
            SELECT COUNT(*) AS TotalCommentsCount
            FROM TicketComment tcmt
            WHERE tcmt.Ticket_Id = t.Id
        ) AS CommentsCount
        WHERE
            (@type = 0 OR
             (@type = 1 AND (t.Is_Task IS NULL OR t.Is_Task = 0)) OR
             (@type = 2 AND t.Is_Task = 1))
            
			AND (@assignedTo = 0 
				OR (@assignedTo = -1 AND t.AssignedTo IS NULL) 
				 OR t.AssignedTo = @assignedTo)
            
			AND (@mailboxId = 0 OR t.MailboxId = @mailboxId)
            
			AND (@priority = 0 OR t.Priority = @priority)
            
			AND (@status = '''' OR (t.Status IN (SELECT value FROM OPENJSON(@status))))
            
			AND (@categoryId = 0 OR t.Category_Id = @categoryId)
            
			AND (@customerIds = '''' OR (t.Customer_Id IN (SELECT value FROM OPENJSON(@customerIds))))
            
			AND (@unread = 0 OR t.HasUnread = 1)
            
			AND (
                @search = '''' OR @search IS NULL OR
                LOWER(t.Subject) LIKE ''%'' + LOWER(@search) + ''%'' OR
                LOWER(t.FromEmail) LIKE ''%'' + LOWER(@search) + ''%'' OR
                LOWER(t.ToEmail) LIKE ''%'' + LOWER(@search) + ''%'' OR
                LOWER(t.MailBody) LIKE ''%'' + LOWER(@search) + ''%'' OR
                CAST(t.Number AS NVARCHAR) = @search OR
                CAST(t.Number AS NVARCHAR) LIKE @search + ''%''
            )
    )
    SELECT
        t.Id,
        t.Number,
        t.MailId,
        t.MailboxId,
        m.Name AS MailboxName,
        m.UserName AS MailboxAddress,
        t.Subject,
        t.FromEmail AS MailFrom,
        t.AssignedTo,
        assignedUser.Name AS AssignedToName,
        [Customer].Id AS CustomerId,
        [Customer].Name AS CustomerName,
        t.AssignedTo_Group,
        '''' AS AssignedTo_Group_Name,
        t.Status,
        ts.Name AS StatusName,
        ts.Color AS StatusColor,
        t.Category_Id,
        tc.Name AS CategoryName,
        t.Priority,
        tp.Name AS PriorityName,
        tp.Color AS PriorityColor,
        t.Tags,
        t.MailBody,
        t.MailBoxEmail,
        t.HasAttachments,
        t.OutlookConversationId,
        t.ToEmail,
        t.Created_At,
        t.LastRepliedOn,
        t.Modified_At,
        t.ModifiedBy,
        modifiedUser.Name AS ModifiedByName,
        t.HasUnread,
        t.LastMailFromCustomer,
        t.TotalCommentsCount,
        t.Is_Task,
        COUNT(*) OVER() AS TotalTicketsCount
    FROM FilteredTickets t
    LEFT JOIN MailConfiguration m ON t.MailboxId = m.Id
    LEFT JOIN [User] assignedUser ON t.AssignedTo = assignedUser.Id
    LEFT JOIN [User] modifiedUser ON t.ModifiedBy = modifiedUser.Id
    LEFT JOIN [Customer] ON TRY_CAST(t.Customer_Id AS INT) = [Customer].Id
    LEFT JOIN TicketStatus ts ON TRY_CAST(t.Status AS INT) = ts.Id
    LEFT JOIN TicketCategory tc ON TRY_CAST(t.Category_Id AS INT) = tc.Id
    LEFT JOIN TicketPriority tp ON TRY_CAST(t.Priority AS INT) = tp.Id
    ORDER BY ' + @orderExpr + ' ' + @sortDir + '
    OFFSET ' + CAST(@offset AS NVARCHAR) + ' ROWS FETCH NEXT ' + CAST(@limit AS NVARCHAR) + ' ROWS ONLY;'

    EXEC sp_executesql @sql,
        N'@mailboxId INT, @assignedTo INT, @priority INT, @status NVARCHAR(1000),
          @categoryId INT, @unread BIT, @type INT, @search NVARCHAR(255),
          @offset INT, @limit INT, @sortBy NVARCHAR(50), @sortOrder INT, @customerIds NVARCHAR(1000)',
        @mailboxId, @assignedTo, @priority, @status,
        @categoryId, @unread, @type, @search,
        @offset, @limit, @sortBy, @sortOrder, @customerIds
END