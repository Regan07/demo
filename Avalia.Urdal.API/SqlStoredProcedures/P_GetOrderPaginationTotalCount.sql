CREATE OR ALTER   PROCEDURE [dbo].[P_GetOrderPaginationTotalCount]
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
	@latestbookingstatus NVARCHAR(MAX),
	@citiesfilter varchar(MAX) = '',
	@customerwantservicecontract int,
	@enoughStockForPacking int = 0,
	@rentalinvoicetype varchar(30) = NULL
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Step 1: Precompute order-to-equipment mapping into a temp table (only when equipment filter is applied)
	IF OBJECT_ID('tempdb..#OrderEquipmentTemp') IS NOT NULL DROP TABLE #OrderEquipmentTemp;
	IF OBJECT_ID('tempdb..#EquipmentInfo') IS NOT NULL DROP TABLE #EquipmentInfo;
	
	CREATE TABLE #EquipmentInfo (EquipmentId INT, [Fabricate_Id] INT, [Model_Id] INT, [Fabricate_Name] varchar(250), [Model_Name] varchar(250), [Serial_Number] varchar(250));
	CREATE TABLE #OrderEquipmentTemp (EquipmentId INT, Order_Id INT);

	IF (@equipmentid != 0)
	BEGIN
		INSERT INTO #OrderEquipmentTemp (Order_Id, EquipmentId)
		SELECT Order_Id, @equipmentid AS EquipmentId
		FROM OrderEquipment
		WHERE Equipment_Id = @equipmentid
		GROUP BY Order_Id;

		-- Include equipment details for the specific equipment being filtered
		INSERT INTO #EquipmentInfo (EquipmentId, [Fabricate_Id], [Model_Id], [Fabricate_Name], [Model_Name], [Serial_Number])
		SELECT 
			epv.EquipmentId,
			epv.Fabricate_Id,
			epv.Model_Id,
			epv.Fabricate_Name,
			epv.Model_Name,
			epv.Serial_Number
		FROM EquipmentPaginationView epv 
		WHERE epv.EquipmentId = @equipmentid;
	END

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
	SELECT COUNT(*) AS Total FROM (
		SELECT
			OrderPaginationView.OrderId as Id,
			-- Calculate user-specific fields at runtime using @user_id parameter
			ResponsibleStatus.UserId As ResponsibleStatus_UserId,
			ResponsibleStatus.UserState As ResponsibleStatus_State,
			CurrentUserParticipantStatus.UserId As CurrentUserParticipantStatus_UserId,
			CurrentUserParticipantStatus.UserState As CurrentUserParticipantStatus_State,
			-- Calculate user-specific flags at runtime
			IIF((@user_id = OrderPaginationView.Responsible_Id)
				OR (@user_id = OrderPaginationView.ProjectLead_Id)
				OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
				OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
			-- Calculate ParticipantCount dynamically from Participant field 
			(select COUNT(*) FROM SplitString(SUBSTRING(o.Participant, 2, LEN(o.Participant) - 2), ',')) AS ParticipantCount,
			OrderPaginationView.ResponsibleFilter,
			OrderPaginationView.Status,
			OrderPaginationView.LatestBookingStatus,
			OrderStatusList.IsRemovedFromOrderList
		FROM OrderPaginationView
		-- Join to get user-specific status information
		LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = OrderPaginationView.OrderId
		LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = OrderPaginationView.OrderId
		LEFT JOIN OrderStatusList ON OrderStatusList.Status = OrderPaginationView.Status
		-- Join to Order table to get Participant field for count calculation
		LEFT JOIN [Order] o ON o.Id = OrderPaginationView.OrderId

		LEFT JOIN #OrderEquipmentTemp ON #OrderEquipmentTemp.Order_Id = OrderPaginationView.OrderId
		LEFT JOIN #EquipmentInfo AS EquipmentInfo ON EquipmentInfo.EquipmentId = #OrderEquipmentTemp.EquipmentId

		WHERE
			(@responsibleid = '' 
				OR OrderPaginationView.Responsible_Id IN (SELECT value FROM OPENJSON(@responsibleid))
				OR (OrderPaginationView.Participant IS NOT NULL AND ISJSON(OrderPaginationView.Participant) = 1 
					AND (SELECT COUNT(*) 
						FROM (SELECT value FROM OPENJSON(@responsibleid)
							INTERSECT 
							SELECT value FROM OPENJSON(OrderPaginationView.Participant)
						) AS common_values) > 0)
			)
		AND (@equipmentid = 0 OR (@equipmentid != 0 AND #OrderEquipmentTemp.Order_Id IS NOT NULL)) -- equipment filter
		AND (@customerid = 0 OR @customerid = OrderPaginationView.CustomerId) -- customer filter
		AND (@customerwantservicecontract = 0 OR @customerwantservicecontract = OrderPaginationView.CustomerWantServiceContract)
		AND (@rentalinvoicetype IS NULL OR OrderPaginationView.RentalInvoiceType = @rentalinvoicetype) -- rental invoice type filter
		AND (@citiesfilter = '' OR EXISTS(SELECT 1 FROM Customer WHERE Customer.Id = OrderPaginationView.CustomerId AND Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
			AND (@projectaddressid = 0 OR @projectaddressid = OrderPaginationView.ProjectAddressId) -- Project Address filter
			AND (@servicecontractid = 0 OR @servicecontractid = OrderPaginationView.ServiceContractId) -- service contract filter
			AND (@projectleadids = '' OR (OrderPaginationView.ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids)))) -- ProjectLead_Id filter
			AND (@ourreferenceids = '' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
			AND (@departmentIds = '' OR (OrderPaginationView.DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
			AND (@typeIds = '' OR (OrderPaginationView.Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
			AND (@standardIds = '' OR EXISTS(SELECT 1 FROM [Order] WHERE [Order].Id = OrderPaginationView.OrderId AND [Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
			AND (@projectIds = '' OR (OrderPaginationView.Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
			AND (@ids = '' OR (OrderPaginationView.OrderId IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
			AND (@status = '' OR (OrderPaginationView.Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
			AND (@havingSupplierInvoicesOnly = 0 or OrderPaginationView.NewSupplierInvoicesCount > 0)
			AND (@bookingsentconfirmation = 0 OR EXISTS(SELECT 1 FROM OrderHistory WHERE OrderHistory.OrderId = OrderPaginationView.OrderId AND OrderHistory.Comments = 'SentConfirmation'))
			AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (OrderPaginationView.Status = 5 AND OrderPaginationView.Total_UninvoicedRows_Count > 0 AND (OrderPaginationView.VismaBusiness_Id is null OR OrderPaginationView.VismaBusiness_Id = '')))
			AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR (OrderPaginationView.StartDate >= CONVERT(DATETIME, @fromdate, 102) AND OrderPaginationView.StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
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
				OrderPaginationView.Number LIKE '%'+@search+'%'
				OR OrderPaginationView.Name LIKE '%'+@search+'%'
				OR OrderPaginationView.CustomerName LIKE '%'+@search+'%'
				OR OrderPaginationView.Heading LIKE '%'+@search+'%'
				OR OrderPaginationView.Standard LIKE '%'+@search+'%'
				OR OrderPaginationView.ResponsibleName LIKE '%'+@search+'%'
				OR (CASE WHEN @equipmentid != 0 THEN EquipmentInfo.Serial_Number ELSE OrderPaginationView.Equipment_Serial_Number END) LIKE '%'+@search+'%'
				OR (CASE WHEN @equipmentid != 0 THEN EquipmentInfo.Fabricate_Name ELSE OrderPaginationView.Equipment_Fabricate_Name END) LIKE '%'+@search+'%'
				OR (CASE WHEN @equipmentid != 0 THEN EquipmentInfo.Model_Name ELSE OrderPaginationView.Equipment_Model_Name END) LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.Type LIKE '%'+@search+'%'
				OR OrderPaginationView.Your_Reference LIKE '%'+@search+'%'
				OR OrderPaginationView.InvoiceReference LIKE '%'+@search+'%'
				OR OrderPaginationView.Status_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.Description LIKE '%'+@search+'%'
				OR OrderPaginationView.CustomerEmail LIKE '%'+@search+'%'
				OR OrderPaginationView.CustomerPhone LIKE '%'+@search+'%'
				OR OrderPaginationView.Tasks_Performed LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectLead_Name LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectNumber LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectName LIKE '%'+@search+'%'
				OR OrderPaginationView.ProjectAddress_Info LIKE '%'+@search+'%'
				OR OrderPaginationView.DuettOrderNumber LIKE '%'+@search+'%'

				OR (OrderPaginationView.OrderId IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
							(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
			)
			-- Optimized stock availability filter - same logic as P_PaginateOrders
			AND (@enoughStockForPacking = 0 OR (@enoughStockForPacking = 1 AND (
				CASE
					WHEN OrderPaginationView.Status = 5 THEN 0
					WHEN EXISTS (SELECT 1 FROM OrderStatusList osl WHERE osl.Status = OrderPaginationView.Status AND osl.IsClosed = 1) THEN 0
					-- First check: Are there any unpacked products at all?
					WHEN NOT EXISTS (
						SELECT 1
						FROM [OrderOverview] oo
						INNER JOIN [Product] p ON p.Id = oo.Product_Id
						WHERE oo.Order_Id = OrderPaginationView.OrderId
							AND oo.Entry_Type IN (1, 4)
							AND p.StockItem = 1
							AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
							AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
							AND oo.Invoice_Id IS NULL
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
									AND LTRIM(RTRIM(oo.BatchNumber)) <> ''
									AND ISJSON(oo.BatchNumber) = 1
									AND JSON_VALUE(oo.BatchNumber, '$[0]') IS NOT NULL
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
						WHERE oo.Order_Id = OrderPaginationView.OrderId
							AND oo.Entry_Type IN (1, 4)
							AND p.StockItem = 1
							AND (oo.Is_Excluded IS NULL OR oo.Is_Excluded = 0)
							AND (oo.Is_Excluded_From_Invoice IS NULL OR oo.Is_Excluded_From_Invoice = 0)
							AND oo.Invoice_Id IS NULL
							AND oo.Qty > 0
							AND (oo.IsPackedAndStockAdjusted IS NULL OR oo.IsPackedAndStockAdjusted = 0)
							AND oo.Qty > ISNULL(stock.AvailableStock, 0)
					) THEN 0  -- Has unpacked products with insufficient stock = not enough
					ELSE 1    -- Has unpacked products AND all have sufficient stock = enough
				END
			) = 1))
			-- Move the filtering conditions that reference OrderPaginationView columns here
			AND (@orderlistType != 'user' OR (@orderlistType = 'user' AND ((@user_id = OrderPaginationView.Responsible_Id)
				OR (@user_id = OrderPaginationView.ProjectLead_Id)
				OR (@user_id = CurrentUserParticipantStatus.UserId))))
			AND (@orderlistType != 'my_order' OR (@orderlistType = 'my_order' AND ((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
				OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2))))
			AND (@orderlistType != 'unassigned' OR (@orderlistType = 'unassigned' AND OrderPaginationView.Status = 1))
			AND (
				@orderlistType != 'all'
				OR  (@orderlistType = 'all'
					AND (
						((@user_id = OrderPaginationView.Responsible_Id AND ResponsibleStatus.UserState = 2)
							OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2))
						OR (@canSeeUnAssigned = 1 and @canSeeOthersOrder = 1)
						or (@canSeeUnAssigned = 1 and (OrderPaginationView.Status = 1))
						or (@canSeeOthersOrder = 1 and (OrderPaginationView.Status != 1 ))
					)
				)
			)
			AND (@latestbookingstatus = '' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
			AND (OrderStatusList.IsRemovedFromOrderList IS NULL OR OrderStatusList.IsRemovedFromOrderList = 0)
			AND (@enoughStockForPacking = 0 OR (@enoughStockForPacking = 1 AND (
				CASE 
					WHEN OrderPaginationView.Status = 5 THEN 0
					WHEN EXISTS (SELECT 1 FROM OrderStatusList osl WHERE osl.Status = OrderPaginationView.Status AND osl.IsClosed = 1) THEN 0
					WHEN NOT EXISTS (
							SELECT 1
							FROM [OrderOverview] oo
							INNER JOIN [Product] p ON p.Id = oo.Product_Id
							WHERE oo.Order_Id = OrderPaginationView.OrderId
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
											AND LTRIM(RTRIM(oo.BatchNumber)) <> ''
											AND ISJSON(oo.BatchNumber) = 1
											AND JSON_VALUE(oo.BatchNumber, '$[0]') IS NOT NULL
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
							WHERE oo.Order_Id = OrderPaginationView.OrderId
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
			) = 1))  -- stock availability filter
		) AS OrderRecords
		
	-- Clean up temporary tables
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;

	EXEC sp_recompile P_GetOrderPaginationTotalCount
END;