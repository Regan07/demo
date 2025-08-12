CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateOrdersForPWA]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
	@search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @customerid int,
    @responsibleid  NVARCHAR(max),
	@departmentIds NVARCHAR(max),
    @standardIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
	@projectleadids NVARCHAR(max),
	@ourreferenceids NVARCHAR(max),
    @typeIds NVARCHAR(max),
    @projectIds NVARCHAR(max),
	@status NVARCHAR(MAX),
	@fromdate NVARCHAR(50),
    @tilldate NVARCHAR(50),
    @equipmentid int,
	@zipfrom int,
	@zipto int,
	@ids NVARCHAR(MAX),
	@user_id int,
	@projectaddressid int,
	@servicecontractid int,

	@orderlistType NVARCHAR(50),
	@canSeeOthersOrder int,
	@canSeeUnAssigned int,
	
	@havingSupplierInvoicesOnly int,
	@bookingsentconfirmation int,
	@showInvoicedStateWithUninvoicedLinesOnly int,
	@latestbookingstatus varchar(MAX),
	@citiesfilter varchar(MAX) = '',
	@enoughStockForPacking int = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Create temporary tables for user-specific data
    IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
    CREATE TABLE #CurrentUserOrdersWithParticipantInfo (OrderId INT, [Status] int, UserId int, UserState int);
    
    IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;
    CREATE TABLE #CurrentUserOrdersWithResponsibleInfo (OrderId INT, [Status] int, UserId int, UserState int);
    
    -- Get user-specific participant information
    INSERT INTO #CurrentUserOrdersWithParticipantInfo (OrderId, [Status], UserId, UserState)
    SELECT DISTINCT 
        o.Id as OrderId,
        o.Status as [Status],
        participantInfo.userid as UserId,
        participantInfo.state as UserState
    FROM [Order] o
    CROSS APPLY OPENJSON(o.Participant_Status) AS participants
    CROSS APPLY OPENJSON(participants.value) WITH (userid INT '$.userid', state int '$.state') AS participantInfo
    WHERE participantInfo.userid = @user_id;

    -- Get user-specific responsible information
    INSERT INTO #CurrentUserOrdersWithResponsibleInfo (OrderId, [Status], UserId, UserState)
    SELECT DISTINCT 
        o.Id as OrderId,
        o.Status as [Status],
        responsibleInfo.userid as UserId,
        responsibleInfo.state as UserState
    FROM [Order] o
    CROSS APPLY OPENJSON(o.Responsible_status) WITH (userid INT '$.userid', state INT '$.state') AS responsibleInfo
    WHERE responsibleInfo.userid = @user_id;

    -- Use OrderPaginationView for optimized performance
    WITH OrderRecords AS (
        SELECT
            OrderPaginationView.OrderId as Id,
            OrderPaginationView.Number,
            OrderPaginationView.Name,
            OrderPaginationView.CustomerId,
            OrderPaginationView.CustomerName,
            OrderPaginationView.StartDate,
            OrderPaginationView.EndDate,
            OrderPaginationView.StartAt,
            OrderPaginationView.EndAt,
            OrderPaginationView.Type_Id,
            OrderPaginationView.DepartmentName,
            OrderPaginationView.Type,
            OrderPaginationView.Description,
            OrderPaginationView.Tasks_Performed,
            OrderPaginationView.Status,
            OrderPaginationView.ProjectAddress_Zip,
            OrderPaginationView.OurReference_Name,
            OrderPaginationView.Status_Name,
            OrderPaginationView.Status_Color,
            OrderPaginationView.LatestBookingStatus,
            -- Calculate user-specific fields at runtime using @user_id parameter
            IIF((@user_id = OrderPaginationView.Responsible_Id)
                OR (@user_id = OrderPaginationView.ProjectLead_Id)
                OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
            IIF((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
                OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
            IIF(OrderPaginationView.Status = 1, 1, 0) AS Is_UnAssigned,
            -- Calculate ParticipantCount dynamically from Participant field 
            (select COUNT(*) FROM SplitString(SUBSTRING(o.Participant, 2, LEN(o.Participant) - 2), ',')) AS ParticipantCount,
            OrderPaginationView.ResponsibleFilter
        FROM OrderPaginationView
        -- Join to get user-specific status information
        LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = OrderPaginationView.OrderId
        LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = OrderPaginationView.OrderId
        -- Join to Order table to get Participant field for count calculation
        LEFT JOIN [Order] o ON o.Id = OrderPaginationView.OrderId
        WHERE
            -- All filters using pre-calculated fields from OrderPaginationView
            (@customerid = 0 OR @customerid = OrderPaginationView.CustomerId)
            AND (@citiesfilter = '' OR EXISTS(SELECT 1 FROM Customer WHERE Customer.Id = OrderPaginationView.CustomerId AND Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter))))
            AND (@projectaddressid = 0 OR @projectaddressid = OrderPaginationView.ProjectAddressId)
            AND (@servicecontractid = 0 OR @servicecontractid = OrderPaginationView.ServiceContractId)
            AND (@projectleadids = '' OR (OrderPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids))))
            AND (@ourreferenceids = '' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
            AND (@departmentIds = '' OR (OrderPaginationView.DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds))))
            AND (@typeIds = '' OR (OrderPaginationView.Type_Id IN (SELECT value FROM OPENJSON(@typeIds))))
            AND (@standardIds = '' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds))))
            AND (@projectIds = '' OR (OrderPaginationView.Project_Id IN (SELECT value FROM OPENJSON(@projectIds))))
            AND (@ids = '' OR (OrderPaginationView.OrderId IN (SELECT value FROM OPENJSON(@ids))))
            AND (@status = '' OR (OrderPaginationView.Status IN (SELECT value FROM OPENJSON(@status))))
            AND (@bookingsentconfirmation = 0 OR EXISTS(SELECT 1 FROM OrderHistory WHERE OrderHistory.OrderId = OrderPaginationView.OrderId AND OrderHistory.Comments = 'SentConfirmation'))
            AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (OrderPaginationView.Status = 5 AND OrderPaginationView.UnInvoicedRowsCount > 0 AND (OrderPaginationView.VismaBusiness_Id is null OR OrderPaginationView.VismaBusiness_Id = '')))
            AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR (OrderPaginationView.StartDate >= CONVERT(DATETIME, @fromdate, 102) AND OrderPaginationView.StartDate <= CONVERT(DATETIME, @tilldate, 102)))
            AND (@zipfrom = 0 AND @zipto = 0 OR (
                (@zipfrom = 0 AND @zipto = 0) 
                OR ((@zipfrom > 0 AND @zipto > 0) AND (OrderPaginationView.ProjectAddress_Zip >= @zipfrom AND OrderPaginationView.ProjectAddress_Zip <= @zipto))
                OR ((@zipfrom > 0 AND @zipto = 0) AND (OrderPaginationView.ProjectAddress_Zip >= @zipfrom))
                OR ((@zipfrom = 0 AND @zipto > 0) AND (OrderPaginationView.ProjectAddress_Zip <= @zipto))
                OR EXISTS(SELECT 1 FROM Customer WHERE Customer.Id = OrderPaginationView.CustomerId AND (
                    ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Customer.PostCode as int) >= @zipfrom AND TRY_CAST(Customer.PostCode as int) <= @zipto))
                    OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Customer.PostCode as int) >= @zipfrom))
                    OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Customer.PostCode as int) <= @zipto))
                ))
            ))
            AND (
                OrderPaginationView.Number LIKE '%'+@search+'%'
                OR OrderPaginationView.Name LIKE '%'+@search+'%'
                OR OrderPaginationView.CustomerName LIKE '%'+@search+'%'
                OR OrderPaginationView.Heading LIKE '%'+@search+'%'
                OR OrderPaginationView.Type LIKE '%'+@search+'%'
                OR OrderPaginationView.Status_Name LIKE '%'+@search+'%'
                OR OrderPaginationView.Description LIKE '%'+@search+'%'
                OR OrderPaginationView.Tasks_Performed LIKE '%'+@search+'%'
                OR OrderPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
                OR OrderPaginationView.ProjectNumber LIKE '%'+@search+'%'
                OR OrderPaginationView.ProjectName LIKE '%'+@search+'%'
                OR OrderPaginationView.ProjectAddress_Info LIKE '%'+@search+'%'
                OR OrderPaginationView.OurReference_Name LIKE '%'+@search+'%'
                OR OrderPaginationView.DepartmentName LIKE '%'+@search+'%'
                OR (OrderPaginationView.OrderId IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
            )
    ),
    FilteredRecords AS (
        SELECT *
        FROM OrderRecords
        WHERE ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ',')) AND @responsibleid != '') OR (ParticipantCount > 0) OR @responsibleid = '')
            AND (@orderlistType != 'user' OR (@orderlistType = 'user' AND IsUserIncluded = 1))
            AND (@orderlistType != 'my_order' OR (@orderlistType = 'my_order' AND IsMyOrder = 1))
            AND (@orderlistType != 'unassigned' OR (@orderlistType = 'unassigned' AND Status = 1))
            AND (
                @orderlistType != 'all'
                OR (@orderlistType = 'all'
                    AND (
                        (IsMyOrder = 1)
                        OR (@canSeeUnAssigned = 1 and @canSeeOthersOrder = 1)
                        or (@canSeeUnAssigned = 1 and (Status = 1))
                        or (@canSeeOthersOrder = 1 and (Status != 1 ))
                    )
                )
            )
            AND (@latestbookingstatus = '' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))
    ),
    PaginatedRecords AS (
        SELECT *, 
               ROW_NUMBER() OVER (
                   ORDER BY 
                   CASE WHEN @sortcolumn = 'Id' AND @sortOrder = 'ASC' THEN Id END ASC,
                   CASE WHEN @sortcolumn = 'Id' AND @sortOrder = 'DESC' THEN Id END DESC,
                   CASE WHEN @sortcolumn = 'Number' AND @sortOrder = 'ASC' THEN Number END ASC,
                   CASE WHEN @sortcolumn = 'Number' AND @sortOrder = 'DESC' THEN Number END DESC,
                   CASE WHEN @sortcolumn = 'Name' AND @sortOrder = 'ASC' THEN Name END ASC,
                   CASE WHEN @sortcolumn = 'Name' AND @sortOrder = 'DESC' THEN Name END DESC,
                   CASE WHEN @sortcolumn = 'CustomerName' AND @sortOrder = 'ASC' THEN CustomerName END ASC,
                   CASE WHEN @sortcolumn = 'CustomerName' AND @sortOrder = 'DESC' THEN CustomerName END DESC,
                   CASE WHEN @sortcolumn = 'StartDate' AND @sortOrder = 'ASC' THEN StartDate END ASC,
                   CASE WHEN @sortcolumn = 'StartDate' AND @sortOrder = 'DESC' THEN StartDate END DESC,
                   CASE WHEN @sortcolumn = 'Type' AND @sortOrder = 'ASC' THEN Type END ASC,
                   CASE WHEN @sortcolumn = 'Type' AND @sortOrder = 'DESC' THEN Type END DESC,
                   CASE WHEN @sortcolumn = 'Status' AND @sortOrder = 'ASC' THEN Status END ASC,
                   CASE WHEN @sortcolumn = 'Status' AND @sortOrder = 'DESC' THEN Status END DESC,
                   CASE WHEN @sortcolumn = 'DepartmentName' AND @sortOrder = 'ASC' THEN DepartmentName END ASC,
                   CASE WHEN @sortcolumn = 'DepartmentName' AND @sortOrder = 'DESC' THEN DepartmentName END DESC,
                   Id -- Default fallback
               ) AS RowNum
        FROM FilteredRecords
    )
    SELECT 
        PR.*,
        ( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
            IN (Select TOP 1 OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = PR.Id) FOR JSON AUTO
        ) AS Buildings
    FROM PaginatedRecords PR
    WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset);

    -- Clean up temporary tables
    IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
    IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;

	-- Create the temporary table to hold the Ids
	INSERT INTO #CurrentUserOrdersWithResponsibleInfo (OrderId, [Status], UserId, UserState)
	SELECT DISTINCT 
			o.Id as OrderId,
			o.Status as [Status],
			responsibleInfo.userid as UserId,
			responsibleInfo.state as UserState
			FROM [Order] o
			CROSS APPLY OPENJSON(o.Responsible_status) WITH (userid INT '$.userid', state INT '$.state') AS responsibleInfo
			Where responsibleInfo.userid = @user_id;
	
	 -- Construct the dynamic SQL query
	DECLARE @SqlQuery NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

	
	SET @CommonSearchQuery_1 = N'
				WHERE
				-- (@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
				(([Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                        ((Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding
                                WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                                IN (Select Building.Id From Building WHERE 
                                        ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom AND TRY_CAST(Building.Zip as int) <= @zipto))
                                        OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom))
                                        OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) <= @zipto))))
                                        
                        
					))))
					OR 
					((@zipfrom = 0 AND @zipto = 0) 
							OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom AND TRY_CAST([Customer].PostCode as int) <= @zipto))
							OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom))
							OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) <= @zipto))))
					
					AND (@ids = '''' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
					AND (@status = '''' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@citiesfilter = '''' OR ([Customer].City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
					AND (@bookingsentconfirmation = 0 OR (@bookingsentconfirmation = 1 AND OrderHistoryConfirmation.Id > 0))
					AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (@showInvoicedStateWithUninvoicedLinesOnly = 1 AND [Order].Status = 5 AND [Order].[UnInvoicedRowsCount] > 0))
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@servicecontractid = 0 OR @servicecontractid = [Order].ServiceContractId) -- service contract filter
					AND (@projectleadids = '''' OR ([Order].ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids)))) -- ProjectLead_Id filter
					AND (@ourreferenceids = '''' OR ([Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
					AND (@departmentIds = '''' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
					--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					--			INTERSECT 
					--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
					AND (@typeIds = '''' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@standardIds = '''' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                    AND (@projectIds = '''' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = ''1950-01-01 00:00:00'' AND @tilldate = ''9999-01-01 00:00:00'') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					AND
					(
						[Order].Number LIKE ''%''+@search+''%''
						OR [Order].Name LIKE ''%''+@search+''%''
						OR [Customer].Name LIKE ''%''+@search+''%''
						OR [Order].Heading LIKE ''%''+@search+''%''
						OR OrderType.Name LIKE ''%''+@search+''%''
						OR OrderStatusList.Name LIKE ''%''+@search+''%''
						OR [Order].Description LIKE ''%''+@search+''%''
						OR Tasks_Performed LIKE ''%''+@search+''%''
						OR ProjectLead.Name LIKE ''%''+@search+''%''
						OR Project.Number LIKE ''%''+@search+''%''
						OR Project.Name LIKE ''%''+@search+''%''

						OR (CONCAT_WS('', '', IIF (ProjectAddress.Address1 = '''', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '''', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '''', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '''', NULL, ProjectAddress.PostCode)
								)) LIKE ''%''+@search+''%''

						OR ([Order].Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
									(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE ''%''+@search+''%'' OR Equipment.Serial_Number LIKE ''%''+@search+''%'' OR Equipment.Barcode LIKE ''%''+@search+''%'')))
					)
	'

	SET @CommonSearchQuery_2 = N'
				((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, '',''))) OR  (ParticipantCount > 0))
				AND (@orderlistType != ''user'' OR (@orderlistType = ''user'' AND IsUserIncluded = 1))
				AND (@orderlistType != ''my_order'' OR (@orderlistType = ''my_order'' AND IsMyOrder = 1))
				AND (@orderlistType != ''unassigned'' OR (@orderlistType = ''unassigned'' AND (Status = 1 OR ResponsibleOrParticipantExists = 0)))
				AND (
						@orderlistType != ''all''
						OR  (@orderlistType = ''all''
							AND (
									(IsMyOrder = 1)
								OR (@canSeeUnAssigned = 1 and @canSeeOthersOrder = 1)
								or (@canSeeUnAssigned = 1 and (Status = 1))
								or (@canSeeOthersOrder = 1 and (Status != 1 ))
								)
							)
					)
				AND (@latestbookingstatus = '''' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
	'

	SET @SqlQuery = N'
			SELECT OrderRecords_3.*,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select TOP 1 OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = OrderRecords_3.Id) FOR JSON AUTO
			) AS Buildings
			FROM (SELECT * FROM (SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM ( SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
			[Order].CustomerId,
			[Customer].Name AS CustomerName,
            [Order].StartDate,
			[Order].EndDate,
			[Order].StartAt,
			[Order].EndAt,
            [Order].Type_Id,
			[Department].Name AS DepartmentName,
			OrderType.Name AS Type,
			[Order].Description,
			[Order].Tasks_Performed,
            [Order].Status,
			(TRY_CAST(ProjectAddress.PostCode as int)) AS ProjectAddress_Zip,
			OurReference.Name as OurReference_Name,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			IIF((@user_id = [Order].Responsible_Id)
							OR (@user_id = [Order].ProjectLead_Id)
							OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF((@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
							OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
			IIF([Order].Status = 1, 1, 0) AS Is_UnAssigned, -- 1 To_be_Assigned 
			(select TOP(1) * FROM SplitString(@responsibleid, '','') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '',''))) AS ParticipantCount,
            IIF(@responsibleid = '''', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			CASE 
				WHEN ISJSON([Order].Responsible_Status) = 1
						OR (ISJSON([Order].Participant_Status) = 1 AND EXISTS (SELECT 1  FROM OPENJSON([Order].Participant_Status)))
				THEN 1
				ELSE 0
			END AS ResponsibleOrParticipantExists,
			Booking.Id As BookingId,
			LastCustomerBooking.Id As CustomerBookingId,
			IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
				Case
					When LastCustomerBooking.Accepted is null Then 1
					When LastCustomerBooking.Accepted = 1 Then 2
					When LastCustomerBooking.Accepted = 0 Then 3
					When LastCustomerBooking.Accepted = 2 Then 4
				End
			), 0) As LatestBookingStatus
			
            FROM [Order]
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = [Order].CustomerId
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Order].Our_Reference
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
				LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[Department] ON [Department].Id = [Order].DepartmentId
				LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
				LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = [Order].Id
				LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = [Order].Id
				LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
					Select TOP(1) [CustomerBooking].Id 
					FROM [CustomerBooking]
					JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
					WHERE [CustomerBooking].RecordId = [Order].Id
						AND [Booking].ModuleId = 1 -- 1 = Order
						AND [Booking].BookingStatus = 1 -- 1 = Open
						AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
					ORDER BY [CustomerBooking].Id DESC
				)
				LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
				LEFT JOIN OrderHistory as OrderHistoryConfirmation ON OrderHistoryConfirmation.Id = (
					SELECT TOP(1) [OrderHistory].Id
					FROM  [OrderHistory]
					WHERE Comments = ''SentConfirmation''
						AND [OrderHistory].OrderId = [Order].Id
				)
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)) AS OrderRecords_3
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadids NVARCHAR(max), @departmentIds NVARCHAR(max),  @ourreferenceids NVARCHAR(max),
		@typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max),
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, 
		@projectaddressid int, @servicecontractid int, @orderlistType NVARCHAR(50), @canSeeOthersOrder int, @canSeeUnAssigned int, @havingSupplierInvoicesOnly int,
		@bookingsentconfirmation int, @latestbookingstatus varchar(MAX), @showInvoicedStateWithUninvoicedLinesOnly int, @citiesfilter varchar(MAX)',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid, @projectleadids, @departmentIds, @ourreferenceids,
		@typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, 
		@projectaddressid, @servicecontractid, @orderlistType, @canSeeOthersOrder, @canSeeUnAssigned, @havingSupplierInvoicesOnly,
		@bookingsentconfirmation, @latestbookingstatus, @showInvoicedStateWithUninvoicedLinesOnly, @citiesfilter;
	

	EXEC sp_recompile P_PaginateOrdersForPWA

END
