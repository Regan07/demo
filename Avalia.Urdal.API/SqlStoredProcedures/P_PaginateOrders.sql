CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateOrders]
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
	@customerwantservicecontract int

AS
BEGIN

    SET NOCOUNT ON;

	IF OBJECT_ID('tempdb..#OrdersWithSupplierInoviceCount') IS NOT NULL DROP TABLE #OrdersWithSupplierInoviceCount;
	CREATE TABLE #OrdersWithSupplierInoviceCount(OrderId INT, [TotalCount] int);

	INSERT INTO #OrdersWithSupplierInoviceCount (OrderId, TotalCount)
		SELECT 
				OrderId, 
				COUNT(*)  as TotalCount
				FROM TripletexSupplierInvoice 
				WHERE 
				TripletexSupplierInvoice.IsImported = 0 
				AND (TripletexSupplierInvoice.IsDeleted is null OR TripletexSupplierInvoice.IsDeleted = 0)
				AND OrderId > 0
				Group By TripletexSupplierInvoice.OrderId;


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
	DECLARE @StockCalculationQuery NVARCHAR(MAX) = N''
	DECLARE @StockJoinQuery NVARCHAR(MAX) = N''
	DECLARE @StockFilterQuery NVARCHAR(MAX) = N''
	DECLARE @StockSelectQuery NVARCHAR(MAX) = N''
	-- No column references needed with direct subquery approach

	-- Simple approach - no CTEs, no temp tables, just conditional SELECT logic
	SET @StockJoinQuery = N''
	SET @StockCalculationQuery = N''
	
	IF @enoughStockForPacking != 0
	BEGIN
		-- Use a subquery approach that calculates stock status directly in SELECT
		SET @StockSelectQuery = N'
			CASE
				WHEN @enoughStockForPacking = 0 THEN 0
				WHEN OrderRecords_3.Status = 5 THEN 0  -- Exclude invoiced orders
				WHEN EXISTS (SELECT 1 FROM OrderStatusList osl WHERE osl.Status = OrderRecords_3.Status AND osl.IsClosed = 1) THEN 0  -- Exclude closed orders
				-- First check: Are there any unpacked products at all?
				WHEN NOT EXISTS (
						SELECT 1
						FROM [OrderOverview] oo
						INNER JOIN [Product] p ON p.Id = oo.Product_Id
						WHERE oo.Order_Id = OrderRecords_3.Id
								AND oo.Entry_Type IN (1, 4)
								AND p.StockItem = 1
								AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
								AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
								AND (oo.Invoice_Id IS NULL OR oo.Invoice_Id = 0)
								AND oo.Qty > 0
								AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted = 0)
				) THEN 0  -- No unpacked products = not ready for packing
				-- Second check: Do any unpacked products have insufficient stock?
				WHEN EXISTS (
						SELECT 1
						FROM [OrderOverview] oo
						INNER JOIN [Product] p ON p.Id = oo.Product_Id
						LEFT JOIN (
								SELECT
										ProductId,
										WarehouseId,
										LocationId,
										BatchNumber,
										SUM(ReceivedQty + ISNULL(AdjustedQty, 0)) as AvailableStock
								FROM [WarehouseReceivedOrder]
								GROUP BY ProductId, WarehouseId, LocationId, BatchNumber
						) stock ON stock.ProductId = oo.Product_Id 
								AND stock.WarehouseId = oo.WarehouseId 
								AND stock.LocationId = oo.LocationId
								AND (
									p.BatchRequired = 0
									OR (
										p.BatchRequired = 1
										AND oo.BatchNumber IS NOT NULL
										AND LTRIM(RTRIM(oo.BatchNumber)) <> ''''
										AND ISJSON(oo.BatchNumber) = 1
										AND JSON_VALUE(oo.BatchNumber, ''$[0]'') IS NOT NULL
										AND EXISTS (
											SELECT 1
											FROM (
												SELECT TRY_CONVERT(nvarchar(max), oo.BatchNumber) AS raw
											) AS temp
											CROSS APPLY OPENJSON(temp.raw) AS j
											WHERE LTRIM(RTRIM(j.[value])) = stock.BatchNumber
										)
									)
								)
						WHERE oo.Order_Id = OrderRecords_3.Id
								AND oo.Entry_Type IN (1, 4)
								AND p.StockItem = 1
								AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
								AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
								AND (oo.Invoice_Id IS NULL OR oo.Invoice_Id = 0)
								AND oo.Qty > 0
								AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted = 0)
								AND oo.Qty > ISNULL(stock.AvailableStock, 0)
				) THEN 0  -- Has unpacked products with insufficient stock = not enough
				ELSE 1    -- Has unpacked products AND all have sufficient stock = enough
			END as EnoughStockForPacking'
		SET @StockFilterQuery = N'AND (@enoughStockForPacking = 0 OR (@enoughStockForPacking = 1 AND (
			CASE 
				WHEN OrderRecords.Status = 5 THEN 0
				WHEN EXISTS (SELECT 1 FROM OrderStatusList osl WHERE osl.Status = OrderRecords.Status AND osl.IsClosed = 1) THEN 0
				WHEN NOT EXISTS (
						SELECT 1
						FROM [OrderOverview] oo
						INNER JOIN [Product] p ON p.Id = oo.Product_Id
						WHERE oo.Order_Id = OrderRecords.Id
								AND oo.Entry_Type IN (1, 4)
								AND p.StockItem = 1
								AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
								AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
								AND (oo.Invoice_Id IS NULL OR oo.Invoice_Id = 0)
								AND oo.Qty > 0
								AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted = 0)
				) THEN 0  -- No unpacked products = not ready for packing
				-- Second check: Do any unpacked products have insufficient stock?
				WHEN EXISTS (
						SELECT 1
						FROM [OrderOverview] oo
						INNER JOIN [Product] p ON p.Id = oo.Product_Id
						LEFT JOIN (
								SELECT
										ProductId,
										WarehouseId,
										LocationId,
										BatchNumber,
										SUM(ReceivedQty + ISNULL(AdjustedQty, 0)) as AvailableStock
								FROM [WarehouseReceivedOrder]
								GROUP BY ProductId, WarehouseId, LocationId, BatchNumber
						) stock ON stock.ProductId = oo.Product_Id 
								AND stock.WarehouseId = oo.WarehouseId 
								AND stock.LocationId = oo.LocationId
								AND (
									p.BatchRequired = 0
									OR (
										p.BatchRequired = 1
										AND oo.BatchNumber IS NOT NULL
										AND LTRIM(RTRIM(oo.BatchNumber)) <> ''''
										AND ISJSON(oo.BatchNumber) = 1
										AND JSON_VALUE(oo.BatchNumber, ''$[0]'') IS NOT NULL
										AND EXISTS (
											SELECT 1
											FROM (
												SELECT TRY_CONVERT(nvarchar(max), oo.BatchNumber) AS raw
											) AS temp
											CROSS APPLY OPENJSON(temp.raw) AS j
											WHERE LTRIM(RTRIM(j.[value])) = stock.BatchNumber
										)
									)
								)
						WHERE oo.Order_Id = OrderRecords.Id
								AND oo.Entry_Type IN (1, 4)
								AND p.StockItem = 1
								AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
								AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
								AND (oo.Invoice_Id IS NULL OR oo.Invoice_Id = 0)
								AND oo.Qty > 0
								AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted = 0)
								AND oo.Qty > ISNULL(stock.AvailableStock, 0)
				) THEN 0  -- Has unpacked products with insufficient stock = not enough
				ELSE 1
			END
		) = 1))'
	END
	ELSE
	BEGIN
		SET @StockSelectQuery = N'0 AS EnoughStockForPacking'
		SET @StockFilterQuery = N''
	END

	
	SET @CommonSearchQuery_1 = N'
				WHERE
				(@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
				AND (([Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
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
					AND (@havingSupplierInvoicesOnly = 0 or OrdersWithSupplierInoviceCount.TotalCount > 0)
					AND (@bookingsentconfirmation = 0 OR (@bookingsentconfirmation = 1 AND OrderHistoryConfirmation.Id > 0))
					AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (@showInvoicedStateWithUninvoicedLinesOnly = 1 AND [Order].Status = 5 AND [Order].[UnInvoicedRowsCount] > 0 AND ([Order].VismaBusiness_Id is null OR [Order].VismaBusiness_Id = '''') ))
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@customerwantservicecontract = 0 OR @customerwantservicecontract = [Order].CustomerWantServiceContract)
					AND (@citiesfilter = '''' OR ([Customer].City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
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
						OR [OrderStandard].Name LIKE ''%''+@search+''%''
						OR Responsible.Initial LIKE ''%''+@search+''%''
						OR Equipment.Serial_Number LIKE ''%''+@search+''%''
						OR EF.Name LIKE ''%''+@search+''%''
						OR EM.Name LIKE ''%''+@search+''%''
						OR ProjectLead.Name LIKE ''%''+@search+''%''
						OR OrderType.Name LIKE ''%''+@search+''%''
						OR Your_Reference LIKE ''%''+@search+''%''
						OR InvoiceReference LIKE ''%''+@search+''%''
						OR OrderStatusList.Name LIKE ''%''+@search+''%''
						OR [Order].Description LIKE ''%''+@search+''%''
						OR [Order].CustomerEmail LIKE ''%''+@search+''%''
						OR [Order].CustomerPhone LIKE ''%''+@search+''%''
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
								-- 20233 my order should return only ongoing (stateId: 2) orders
								AND (@orderlistType != ''user'' OR (@orderlistType = ''user'' AND IsUserIncluded = 1))
								AND (@orderlistType != ''my_order'' OR (@orderlistType = ''my_order'' AND IsMyOrder = 1))
								AND (@orderlistType != ''unassigned'' OR (@orderlistType = ''unassigned'' AND Status = 1))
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
								'+ @StockFilterQuery + N'  -- stock availability filter
							'

	-- Use OrderPaginationView for optimized performance
	SET @SqlQuery = N'SELECT * FROM 
					(SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM 
						(SELECT
            OrderPaginationView.OrderId as Id,
            OrderPaginationView.Number,
            OrderPaginationView.Name,
			OrderPaginationView.CustomerId,
			OrderPaginationView.CustomerName,
			OrderPaginationView.Contact_FirstName,
			OrderPaginationView.Contact_LastName,
			OrderPaginationView.ProjectLead_Id,
			OrderPaginationView.ProjectLead_Name,
			OrderPaginationView.OurReference_Name,
			OrderPaginationView.DepartmentId,
            OrderPaginationView.Responsible_Id,
			OrderPaginationView.ResponsibleName,
            OrderPaginationView.SharePoint_Id,
			OrderPaginationView.Heading,
			OrderPaginationView.Progress,
            OrderPaginationView.StartDate,
			OrderPaginationView.EndDate,
			OrderPaginationView.ProjectAddressId,
			OrderPaginationView.ServiceContractId,
			OrderPaginationView.UnInvoicedRowsCount,
			OrderPaginationView.StartAt,
			OrderPaginationView.EndAt,
            OrderPaginationView.Type_Id,
            OrderPaginationView.OrderDate,
			OrderPaginationView.DeliveryDate,
            OrderPaginationView.DeliveryTime,
            OrderPaginationView.DeliveryTerm,
            OrderPaginationView.VismaBusiness_Id,
			OrderPaginationView.InvoiceCurrencyId,
			OrderPaginationView.Type,
			OrderPaginationView.Standard,
			OrderPaginationView.DepartmentName,
			OrderPaginationView.Description,
			OrderPaginationView.Tasks_Performed,
			OrderPaginationView.Internal_Comments,
			OrderPaginationView.Participant,
			OrderPaginationView.NewSupplierInvoicesCount,
			OrderPaginationView.Participant_Name,
            OrderPaginationView.Status,
			OrderPaginationView.Status_Name,
			OrderPaginationView.Status_Color,
			OrderPaginationView.ProjectAddress_Zip,
			OrderPaginationView.ProjectAddress_Info,
			OrderPaginationView.Equipment_Fabricate_Id,
			OrderPaginationView.Equipment_Model_Id,
			OrderPaginationView.Equipment_Serial_Number,
			OrderPaginationView.Equipment_Fabricate_Name,
			OrderPaginationView.Equipment_Model_Name,
			OrderPaginationView.Equipment_Id,
			-- Calculate user-specific fields at runtime using @user_id parameter
			ResponsibleStatus.UserId As ResponsibleStatus_UserId,
			ResponsibleStatus.UserState As ResponsibleStatus_State,
			CurrentUserParticipantStatus.UserId As CurrentUserParticipantStatus_UserId,
			CurrentUserParticipantStatus.UserState As CurrentUserParticipantStatus_State,
			OrderPaginationView.Project_Id,
			OrderPaginationView.InvoiceReference,
			OrderPaginationView.Your_Reference,
			OrderPaginationView.CustomerPhone_Dialcode,
			OrderPaginationView.CustomerPhone,
			OrderPaginationView.CustomerEmail,
			OrderPaginationView.ProjectNumber,
			OrderPaginationView.ProjectName,
			-- Calculate user-specific flags at runtime
			IIF((@user_id = OrderPaginationView.Responsible_Id)
						OR (@user_id = OrderPaginationView.ProjectLead_Id)
						OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
						OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
			OrderPaginationView.Is_UnAssigned,
			-- Calculate ParticipantCount dynamically from Participant field 
			(select COUNT(*) FROM SplitString(SUBSTRING(o.Participant, 2, LEN(o.Participant) - 2), '','')) AS ParticipantCount,
            OrderPaginationView.ResponsibleFilter,
			OrderPaginationView.StatusFilter,
			OrderPaginationView.BookingId,
			OrderPaginationView.CustomerBookingId,
			OrderPaginationView.LatestBookingStatus,
			-- Include pre-calculated financial totals from materialized view
			OrderPaginationView.Total_UninvoicedRows_Count,
			OrderPaginationView.Total_Ex_Vat,
			OrderPaginationView.Total_DB,
			OrderPaginationView.Total_Incl_Vat,
			OrderPaginationView.Total_Cost,
			OrderPaginationView.Total_DG,
			OrderPaginationView.Total_Invoiced_Cost,
			OrderPaginationView.Buildings,
			OrderPaginationView.UpcomoingTaskId,
			OrderPaginationView.UpcomoingTaskDueDate,
			OrderPaginationView.LastSmsSent,
			OrderPaginationView.LastMailSent,
			OrderStatusList.IsRemovedFromOrderList AS Status_IsRemovedFromOrderList,
			OrderPaginationView.CustomerWantServiceContract,
			OrderPaginationView.ServiceContractMonth
			
            FROM OrderPaginationView
			-- Join to get user-specific status information
			LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = OrderPaginationView.OrderId
			LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = OrderPaginationView.OrderId
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = OrderPaginationView.Status
			-- Join to Order table to get Participant field for count calculation
			LEFT JOIN [Order] o ON o.Id = OrderPaginationView.OrderId
				WHERE
				(@equipmentid = 0 OR @equipmentid = OrderPaginationView.Equipment_Id) -- equipment filter
				AND (@customerid = 0 OR @customerid = OrderPaginationView.CustomerId) -- customer filter
				AND (@customerwantservicecontract = 0 OR @customerwantservicecontract = OrderPaginationView.CustomerWantServiceContract)
				AND (@citiesfilter = '''' OR EXISTS(SELECT 1 FROM Customer WHERE Customer.Id = OrderPaginationView.CustomerId AND Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
				AND (@projectaddressid = 0 OR @projectaddressid = OrderPaginationView.ProjectAddressId) -- Project Address filter
				AND (@servicecontractid = 0 OR @servicecontractid = OrderPaginationView.ServiceContractId) -- service contract filter
				AND (@projectleadids = '''' OR (OrderPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids)))) -- ProjectLead_Id filter
				AND (@ourreferenceids = '''' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
				AND (@departmentIds = '''' OR (OrderPaginationView.DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
				AND (@typeIds = '''' OR (OrderPaginationView.Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
				AND (@standardIds = '''' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                AND (@projectIds = '''' OR (OrderPaginationView.Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
				AND (@ids = '''' OR (OrderPaginationView.OrderId IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
				AND (@status = '''' OR (OrderPaginationView.Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
				AND (@havingSupplierInvoicesOnly = 0 or OrderPaginationView.NewSupplierInvoicesCount > 0)
				AND (@bookingsentconfirmation = 0 OR EXISTS(SELECT 1 FROM OrderHistory WHERE OrderHistory.OrderId = OrderPaginationView.OrderId AND OrderHistory.Comments = ''SentConfirmation''))
				AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (OrderPaginationView.Status = 5 AND OrderPaginationView.UnInvoicedRowsCount > 0 AND (OrderPaginationView.VismaBusiness_Id is null OR OrderPaginationView.VismaBusiness_Id = '''')))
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
				AND
				(
					OrderPaginationView.Number LIKE ''%''+@search+''%''
					OR OrderPaginationView.Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.CustomerName LIKE ''%''+@search+''%''
					OR OrderPaginationView.Heading LIKE ''%''+@search+''%''
					OR OrderPaginationView.Standard LIKE ''%''+@search+''%''
					OR OrderPaginationView.ResponsibleName LIKE ''%''+@search+''%''
					OR OrderPaginationView.Equipment_Serial_Number LIKE ''%''+@search+''%''
					OR OrderPaginationView.Equipment_Fabricate_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.Equipment_Model_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectLead_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.Type LIKE ''%''+@search+''%''
					OR OrderPaginationView.Your_Reference LIKE ''%''+@search+''%''
					OR OrderPaginationView.InvoiceReference LIKE ''%''+@search+''%''
					OR OrderPaginationView.Status_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.Description LIKE ''%''+@search+''%''
					OR OrderPaginationView.CustomerEmail LIKE ''%''+@search+''%''
					OR OrderPaginationView.CustomerPhone LIKE ''%''+@search+''%''
					OR OrderPaginationView.Tasks_Performed LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectLead_Name LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectNumber LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectName LIKE ''%''+@search+''%''
					OR OrderPaginationView.ProjectAddress_Info LIKE ''%''+@search+''%''

					OR (OrderPaginationView.OrderId IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
								(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE ''%''+@search+''%'' OR Equipment.Serial_Number LIKE ''%''+@search+''%'' OR Equipment.Barcode LIKE ''%''+@search+''%'')))
				)
			
			) AS OrderRecords --just adding some content here
			WHERE ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, '','')) AND @responsibleid != '''') OR (ParticipantCount > 0) OR @responsibleid = '''')
								-- 20233 my order should return only ongoing (stateId: 2) orders
								AND (@orderlistType != ''user'' OR (@orderlistType = ''user'' AND IsUserIncluded = 1))
								AND (@orderlistType != ''my_order'' OR (@orderlistType = ''my_order'' AND IsMyOrder = 1))
								AND (@orderlistType != ''unassigned'' OR (@orderlistType = ''unassigned'' AND Status = 1))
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
								AND (Status_IsRemovedFromOrderList IS NULL OR Status_IsRemovedFromOrderList = 0)
							) AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'

		SET @SqlQuery = @SqlQuery + N'
			
			'	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @customerid int, @responsibleid NVARCHAR(max), @projectleadids NVARCHAR(max), @ourreferenceids NVARCHAR(max), @departmentIds NVARCHAR(max), 
		@typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max),
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, 
		@projectaddressid int, @servicecontractid int, @orderlistType NVARCHAR(50), @canSeeOthersOrder int, @canSeeUnAssigned int, @havingSupplierInvoicesOnly int,
		@bookingsentconfirmation int, @latestbookingstatus varchar(MAX), @showInvoicedStateWithUninvoicedLinesOnly int, @citiesfilter varchar(MAX), @enoughStockForPacking int, @customerwantservicecontract int',

        @offset, @limit, @search, @sortcolumn, @sortOrder, @customerid, @responsibleid, @projectleadids, @ourreferenceids, @departmentIds,
		@typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id,
		@projectaddressid, @servicecontractid, @orderlistType, @canSeeOthersOrder, @canSeeUnAssigned, @havingSupplierInvoicesOnly,
		@bookingsentconfirmation, @latestbookingstatus, @showInvoicedStateWithUninvoicedLinesOnly, @citiesfilter, @enoughStockForPacking, @customerwantservicecontract;
	

	EXEC sp_recompile P_PaginateOrders

END