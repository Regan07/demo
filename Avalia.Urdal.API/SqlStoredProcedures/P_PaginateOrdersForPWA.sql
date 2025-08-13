CREATE OR ALTER PROCEDURE [dbo].[P_PaginateOrdersForPWA]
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
	@citiesfilter varchar(MAX) = ''
AS
BEGIN

    SET NOCOUNT ON;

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

	-- Use OrderPaginationView for optimized performance with CTE approach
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
			OrderPaginationView.Type_Name AS Type,
			OrderPaginationView.Description,
			OrderPaginationView.Tasks_Performed,
			OrderPaginationView.Status,
			OrderPaginationView.ProjectAddress_Zip,
			OrderPaginationView.OurReference_Name,
			OrderPaginationView.Status_Name,
			OrderPaginationView.Status_Color,
			IIF((@user_id = OrderPaginationView.Responsible_Id)
						OR (@user_id = OrderPaginationView.ProjectLead_Id)
						OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
						OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
			IIF(OrderPaginationView.Status = 1, 1, 0) AS Is_UnAssigned, -- 1 To_be_Assigned 
			(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(OrderPaginationView.Participant, 2, LEN(OrderPaginationView.Participant) - 2), ','))) AS ParticipantCount,
			IIF(@responsibleid = '', 0, OrderPaginationView.Responsible_Id) AS ResponsibleFilter,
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
		FROM OrderPaginationView
		LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = OrderPaginationView.OrderId
		LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = OrderPaginationView.OrderId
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
		LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
		LEFT JOIN OrderHistory as OrderHistoryConfirmation ON OrderHistoryConfirmation.Id = (
			SELECT TOP(1) [OrderHistory].Id
			FROM  [OrderHistory]
			WHERE Comments = 'SentConfirmation'
				AND [OrderHistory].OrderId = OrderPaginationView.OrderId
		)
		WHERE
			-- Zip code filtering using materialized view data
			((OrderPaginationView.OrderId = (Select IIF(@zipfrom = 0 AND @zipto = 0, OrderPaginationView.OrderId,
                    ((Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding
                            WHERE OrderBuilding.Order_Id = OrderPaginationView.OrderId AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE 
                                    ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom AND TRY_CAST(Building.Zip as int) <= @zipto))
                                    OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom))
                                    OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) <= @zipto))))
                                    
                    
				))))
				OR 
				((@zipfrom = 0 AND @zipto = 0) 
						OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(OrderPaginationView.Customer_PostCode as int) >= @zipfrom AND TRY_CAST(OrderPaginationView.Customer_PostCode as int) <= @zipto))
						OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(OrderPaginationView.Customer_PostCode as int) >= @zipfrom))
						OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(OrderPaginationView.Customer_PostCode as int) <= @zipto))))
				
			AND (@ids = '' OR (OrderPaginationView.OrderId IN (SELECT value FROM OPENJSON(@ids))))
			AND (@status = '' OR (OrderPaginationView.Status IN (SELECT value FROM OPENJSON(@status))))
			AND (OrderPaginationView.PcKasse_Id is null or OrderPaginationView.PcKasse_Id = 0)
			AND (@customerid = 0 OR @customerid = OrderPaginationView.CustomerId)
			AND (@citiesfilter = '' OR (OrderPaginationView.Customer_City IN (SELECT value FROM OPENJSON(@citiesfilter))))
			AND (@bookingsentconfirmation = 0 OR (@bookingsentconfirmation = 1 AND OrderHistoryConfirmation.Id > 0))
			AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (@showInvoicedStateWithUninvoicedLinesOnly = 1 AND OrderPaginationView.Status = 5 AND OrderPaginationView.UnInvoicedRowsCount > 0))
			AND (@projectaddressid = 0 OR @projectaddressid = OrderPaginationView.ProjectAddressId)
			AND (@servicecontractid = 0 OR @servicecontractid = OrderPaginationView.ServiceContractId)
			AND (@projectleadids = '' OR (OrderPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids))))
			AND (@ourreferenceids = '' OR (OrderPaginationView.Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
			AND (@departmentIds = '' OR (OrderPaginationView.DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds))))
			AND (@typeIds = '' OR (OrderPaginationView.Type_Id IN (SELECT value FROM OPENJSON(@typeIds))))
			AND (@standardIds = '' OR (OrderPaginationView.Standard_Id IN (SELECT value FROM OPENJSON(@standardIds))))
			AND (@projectIds = '' OR (OrderPaginationView.Project_Id IN (SELECT value FROM OPENJSON(@projectIds))))
			AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR (OrderPaginationView.StartDate >= CONVERT(DATETIME, @fromdate, 102) AND OrderPaginationView.StartDate <= CONVERT(DATETIME, @tilldate, 102)))
			AND (
				OrderPaginationView.Number LIKE '%'+@search+'%'
				OR OrderPaginationView.Name LIKE '%'+@search+'%'
				OR OrderPaginationView.CustomerName LIKE '%'+@search+'%'
				OR OrderPaginationView.Heading LIKE '%'+@search+'%'
				OR OrderPaginationView.Type_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.Status_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.Description LIKE '%'+@search+'%'
				OR OrderPaginationView.Tasks_Performed LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.Project_Number LIKE '%'+@search+'%'
				OR OrderPaginationView.Project_Name LIKE '%'+@search+'%'
				OR (CONCAT_WS(', ', IIF (OrderPaginationView.ProjectAddress_Address1 = '', NULL, OrderPaginationView.ProjectAddress_Address1), 
						IIF (OrderPaginationView.ProjectAddress_Address2 = '', NULL, OrderPaginationView.ProjectAddress_Address2), 
						IIF (OrderPaginationView.ProjectAddress_City = '', NULL, OrderPaginationView.ProjectAddress_City),
						IIF (OrderPaginationView.ProjectAddress_PostCode = '', NULL, OrderPaginationView.ProjectAddress_PostCode)
						)) LIKE '%'+@search+'%'
				OR (OrderPaginationView.OrderId IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
							(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
			)
	),
	FilteredRecords AS (
		SELECT *
		FROM OrderRecords
		WHERE
			((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
			AND (@orderlistType != 'user' OR (@orderlistType = 'user' AND IsUserIncluded = 1))
			AND (@orderlistType != 'my_order' OR (@orderlistType = 'my_order' AND IsMyOrder = 1))
			AND (@orderlistType != 'unassigned' OR (@orderlistType = 'unassigned' AND Status = 1))
			AND (
					@orderlistType != 'all'
					OR  (@orderlistType = 'all'
						AND (
								(IsMyOrder = 1)
							OR (@canSeeUnAssigned = 1 and @canSeeOthersOrder = 1)
							or (@canSeeUnAssigned = 1 and (Status = 1))
							or (@canSeeOthersOrder = 1 and (Status != 1 ))
							)
						)
				)
			AND (@latestbookingstatus = '' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))
	)

	-- Dynamic SQL for sorting to maintain original approach
	DECLARE @SqlQuery NVARCHAR(MAX);
	
	SET @SqlQuery = 'SELECT 
		Results.*,
		( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
			IN (Select TOP 1 OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = Results.Id) FOR JSON AUTO
		) AS Buildings
	FROM (
		SELECT *, 
			ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum,
			count(Id) over() as Total
		FROM FilteredRecords
	) AS Results
	WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	ORDER BY RowNum';

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerid int, @responsibleid NVARCHAR(max), @projectleadids NVARCHAR(max), @departmentIds NVARCHAR(max),  @ourreferenceids NVARCHAR(max),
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
	

	EXEC sp_recompile P_PaginateOrdersForPWA

END