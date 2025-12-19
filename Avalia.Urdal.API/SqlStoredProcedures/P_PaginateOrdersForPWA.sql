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
	@enoughStockForPacking int = 0,
	@customerwantservicecontract int,
	@rentalinvoicetype varchar(30) = NULL
AS
BEGIN
    -- Updated to use OrderPaginationView for improved performance
    SET NOCOUNT ON;

	-- Create temp table for statuses that should be shown on PWA My Order page
	IF OBJECT_ID('tempdb..#ShowInPWAMyOrderStatusIds') IS NOT NULL DROP TABLE #ShowInPWAMyOrderStatusIds;
	CREATE TABLE #ShowInPWAMyOrderStatusIds (Status INT);
	INSERT INTO #ShowInPWAMyOrderStatusIds (Status)
	SELECT Status FROM dbo.OrderStatusList WHERE ShowInPWAMyOrderPage = 1;

	-- Step 1: Precompute order-to-equipment mapping into a temp table
	IF OBJECT_ID('tempdb..#OrderEquipmentTemp') IS NOT NULL DROP TABLE #OrderEquipmentTemp;

	SELECT Order_Id, MIN(Equipment_Id) AS Equipment_Id
		INTO #OrderEquipmentTemp
		FROM OrderEquipment
	WHERE (@equipmentid = 0 OR Equipment_Id = @equipmentid)
	GROUP BY Order_Id;

	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
	CREATE TABLE #CurrentUserOrdersWithParticipantInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;
	CREATE TABLE #CurrentUserOrdersWithResponsibleInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	--
	INSERT INTO #CurrentUserOrdersWithParticipantInfo (OrderId, [Status], UserId, UserState)
	SELECT DISTINCT 
			o.Id as OrderId,
			o.Status as [Status],
			participantInfo.userid as UserId,
			participantInfo.state as UserState
			FROM [Order] o
			CROSS APPLY OPENJSON(o.Participant_Status) AS participants
			CROSS APPLY OPENJSON(participants.value) WITH (userid INT '$.userid', state int '$.state') AS participantInfo
			Where participantInfo.userid = @user_id;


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
			-- Use OrderPaginationView for optimized queries
			(@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
			AND (@customerid = 0 OR @customerid = OrderPaginationView.CustomerId) -- customer filter
			AND (@customerwantservicecontract = 0 OR @customerwantservicecontract = OrderPaginationView.CustomerWantServiceContract)
			AND (@rentalinvoicetype IS NULL OR OrderPaginationView.RentalInvoiceType = @rentalinvoicetype) -- rental invoice type filter
			AND (@citiesfilter = '''' OR EXISTS(SELECT 1 FROM Customer WHERE Customer.Id = OrderPaginationView.CustomerId AND Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
				AND (@projectaddressid = 0 OR @projectaddressid = OrderPaginationView.ProjectAddressId) -- Project Address filter
				AND (@servicecontractid = 0 OR @servicecontractid = OrderPaginationView.ServiceContractId) -- service contract filter
				AND (@projectleadids = '''' OR (OrderPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids)))) -- ProjectLead_Id filter
				AND (@ourreferenceids = '''' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
				AND (@departmentIds = '''' OR (OrderPaginationView.DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
				AND (@typeIds = '''' OR (OrderPaginationView.Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
				AND (@standardIds = '''' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
				AND (@projectIds = '''' OR (OrderPaginationView.Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
				AND (@ids = '''' OR (OrderPaginationView.OrderId IN (SELECT value FROM OPENJSON(@ids))))
				AND (@status = '''' OR (OrderPaginationView.Status IN (SELECT value FROM OPENJSON(@status))))
				AND EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0))
				AND (@havingSupplierInvoicesOnly = 0 or OrderPaginationView.NewSupplierInvoicesCount > 0)
				AND (@bookingsentconfirmation = 0 OR EXISTS(SELECT 1 FROM OrderHistory WHERE OrderHistory.OrderId = OrderPaginationView.OrderId AND OrderHistory.Comments = ''SentConfirmation''))
				AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (OrderPaginationView.Status = 5 AND OrderPaginationView.Total_UninvoicedRows_Count > 0 AND (OrderPaginationView.VismaBusiness_Id is null OR OrderPaginationView.VismaBusiness_Id = '''')))
				AND ((@fromdate = ''1950-01-01 00:00:00'' AND @tilldate = ''9999-01-01 00:00:00'') OR (OrderPaginationView.StartDate >= CONVERT(DATETIME, @fromdate, 102) AND OrderPaginationView.StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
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
				AND (@orderlistType != ''my_order'' OR (
					(@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.OrderId IS NOT NULL AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status = ResponsibleStatus.UserState))
					OR 
					(CurrentUserParticipantStatus.OrderId IS NOT NULL AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status = CurrentUserParticipantStatus.UserState))
				))
				AND (@orderlistType != ''user'' OR (
					@user_id = OrderPaginationView.Responsible_Id
					OR @user_id = OrderPaginationView.ProjectLead_Id
					OR CurrentUserParticipantStatus.OrderId IS NOT NULL
				))
				AND (@orderlistType != ''unassigned'' OR OrderPaginationView.Status = 1)
				AND (@orderlistType != ''all'' OR (
					(
						(@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.OrderId IS NOT NULL AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status = ResponsibleStatus.UserState))
						OR 
						(CurrentUserParticipantStatus.OrderId IS NOT NULL AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status = CurrentUserParticipantStatus.UserState))
					)
					OR (@canSeeUnAssigned = 1 AND @canSeeOthersOrder = 1)
					OR (@canSeeUnAssigned = 1 AND OrderPaginationView.Status = 1)
					OR (@canSeeOthersOrder = 1 AND OrderPaginationView.Status != 1)
				))
				AND
				(
					OrderPaginationView.Number LIKE ''%''+@search+''%''
					OR OrderPaginationView.Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.CustomerName LIKE ''%''+@search+''%''
					OR OrderPaginationView.Heading LIKE ''%''+@search+''%''
					OR OrderPaginationView.Type LIKE ''%''+@search+''%''
					OR Equipment.Serial_Number LIKE ''%''+@search+''%''
					OR EF.Name LIKE ''%''+@search+''%''
					OR EM.Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.Status_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.Description LIKE ''%''+@search+''%''
					OR OrderPaginationView.Tasks_Performed LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectLead_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectNumber LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectName LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectAddress_Info LIKE ''%''+@search+''%''
				)
	'

	SET @CommonSearchQuery_2 = N'
				(@responsibleid = '''' 
					OR Responsible_Id IN (SELECT value FROM OPENJSON(@responsibleid))
					OR (Participant IS NOT NULL AND ISJSON(Participant) = 1 
						AND (SELECT COUNT(*) 
							FROM (SELECT value FROM OPENJSON(@responsibleid)
								INTERSECT 
								SELECT value FROM OPENJSON(Participant)
							) AS common_values) > 0)
				)
				AND (@latestbookingstatus = '''' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
				AND (Status_IsRemovedFromOrderList IS NULL OR Status_IsRemovedFromOrderList = 0)
	'

	SET @SqlQuery = N'
			SELECT OrderRecords_3.*,
			OrderPaginationView.Buildings
			FROM (SELECT * FROM (SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM ( SELECT
            OrderPaginationView.OrderId as Id,
            TRY_CAST(OrderPaginationView.Number AS INT) as Number,
            OrderPaginationView.Name,
			OrderPaginationView.CustomerId,
			OrderPaginationView.CustomerName,
            OrderPaginationView.StartDate,
			OrderPaginationView.EndDate,
			OrderPaginationView.StartAt,
			OrderPaginationView.EndAt,
            OrderPaginationView.Type_Id,
			OrderPaginationView.DepartmentName,
			OrderPaginationView.Type AS Type,
			OrderPaginationView.Description,
			OrderPaginationView.Tasks_Performed,
            OrderPaginationView.Status,
			OrderPaginationView.ProjectAddress_Zip,
			OrderPaginationView.OurReference_Name,
			OrderPaginationView.Status_Name,
			OrderPaginationView.Responsible_Id,
			OrderPaginationView.Participant,
			OrderPaginationView.Status_Color,
			-- Calculate user-specific fields at runtime using @user_id parameter

			IIF((@user_id = OrderPaginationView.Responsible_Id)
						OR (@user_id = OrderPaginationView.ProjectLead_Id)
						OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF((@user_id = OrderPaginationView.Responsible_Id AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status =  ResponsibleStatus.UserState))
						OR (@user_id = CurrentUserParticipantStatus.UserId AND EXISTS(SELECT 1 FROM #ShowInPWAMyOrderStatusIds s WHERE s.Status =  CurrentUserParticipantStatus.UserState)), 1, 0) As IsMyOrder,
			IIF(OrderPaginationView.Status = 1, 1, 0) AS Is_UnAssigned, -- 1 To_be_Assigned 
			Booking.Id As BookingId,
			LastCustomerBooking.Id As CustomerBookingId,
			IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
				Case
					When LastCustomerBooking.Accepted is null Then 1
					When LastCustomerBooking.Accepted = 1 Then 2
					When LastCustomerBooking.Accepted = 0 Then 3
					When LastCustomerBooking.Accepted = 2 Then 4
				End
			), 0) As LatestBookingStatus,
			OrderStatusList.IsRemovedFromOrderList AS Status_IsRemovedFromOrderList,
			OrderPaginationView.CustomerWantServiceContract,
			OrderPaginationView.ServiceContractMonth
			
            FROM OrderPaginationView
			-- Join to get user-specific status information
			LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = OrderPaginationView.OrderId
			LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = OrderPaginationView.OrderId

			
			LEFT JOIN #OrderEquipmentTemp ON #OrderEquipmentTemp.Order_Id = OrderPaginationView.OrderId
			LEFT JOIN Equipment ON Equipment.Id = #OrderEquipmentTemp.Equipment_Id
			LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
			LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id

			LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
				Select TOP(1) [CustomerBooking].Id 
				FROM [CustomerBooking]
				JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
				WHERE [CustomerBooking].RecordId = OrderPaginationView.OrderId
					AND [Booking].ModuleId = 1 -- 1 = Order
					AND [Booking].BookingStatus = 1 -- 1 = Open
					AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
				ORDER BY [CustomerBooking].Id DESC
			)
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = OrderPaginationView.Status
			LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)) AS OrderRecords_3
			LEFT JOIN OrderPaginationView ON OrderPaginationView.OrderId = OrderRecords_3.Id
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadids NVARCHAR(max), @departmentIds NVARCHAR(max),  @ourreferenceids NVARCHAR(max),
		@typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max),
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, 
		@projectaddressid int, @servicecontractid int, @orderlistType NVARCHAR(50), @canSeeOthersOrder int, @canSeeUnAssigned int, @havingSupplierInvoicesOnly int,
		@bookingsentconfirmation int, @latestbookingstatus varchar(MAX), @showInvoicedStateWithUninvoicedLinesOnly int, @citiesfilter varchar(MAX), @customerwantservicecontract int, @rentalinvoicetype varchar(30)',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid, @projectleadids, @departmentIds, @ourreferenceids,
		@typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, 
		@projectaddressid, @servicecontractid, @orderlistType, @canSeeOthersOrder, @canSeeUnAssigned, @havingSupplierInvoicesOnly,
		@bookingsentconfirmation, @latestbookingstatus, @showInvoicedStateWithUninvoicedLinesOnly, @citiesfilter, @customerwantservicecontract, @rentalinvoicetype;
	

	-- Clean up temporary tables
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;
	IF OBJECT_ID('tempdb..#ShowInPWAMyOrderStatusIds') IS NOT NULL DROP TABLE #ShowInPWAMyOrderStatusIds;
	EXEC sp_recompile P_PaginateOrdersForPWA

END