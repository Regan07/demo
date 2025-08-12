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
	@enoughStockForPacking int = 0
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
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

	
	SELECT COUNT(*) AS Total FROM ( SELECT
			-- 1 - My Order
			[Order].Status,
			IIF((@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
								OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2), 1, 0) As IsMyOrder,
			(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), ','))) AS ParticipantCount,
            IIF(@responsibleid = '', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			CASE 
				WHEN ISJSON([Order].Responsible_Status) = 1
						OR (ISJSON([Order].Participant_Status) = 1 AND EXISTS (SELECT 1  FROM OPENJSON([Order].Participant_Status)))
				THEN 1
				ELSE 0
			END AS ResponsibleOrParticipantExists,
			IIF((@user_id = [Order].Responsible_Id)
							OR (@user_id = [Order].ProjectLead_Id)
							OR (@user_id = CurrentUserParticipantStatus.UserId), 1, 0) As IsUserIncluded,
			IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
				Case
					When LastCustomerBooking.Accepted is null Then 1
					When LastCustomerBooking.Accepted = 1 Then 2
					When LastCustomerBooking.Accepted = 0 Then 3
					When LastCustomerBooking.Accepted = 2 Then 4
				End
			), 0) As LatestBookingStatus
            FROM [Order]
			LEFT JOIN 
				[dbo].Equipment 
			ON 
				Equipment.Id = (
					SELECT TOP(1) Equipment_Id 
					FROM OrderEquipment 
					WHERE (@equipmentid = 0 OR OrderEquipment.Equipment_Id = @equipmentid) 
						AND OrderEquipment.Order_Id = [Order].Id
				)
				LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
				LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
				LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = [Order].Responsible_Id
				LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
				LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
				LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
				LEFT JOIN #OrdersWithSupplierInoviceCount as OrdersWithSupplierInoviceCount ON OrdersWithSupplierInoviceCount.OrderId = [Order].Id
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
					WHERE Comments = 'SentConfirmation'
						AND [OrderHistory].OrderId = LastCustomerBooking.RecordId
				)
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

					AND (@ids = '' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
					AND (@status = '' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@havingSupplierInvoicesOnly = 0 or OrdersWithSupplierInoviceCount.TotalCount > 0)
					AND (@bookingsentconfirmation = 0 OR (@bookingsentconfirmation = 1 AND OrderHistoryConfirmation.Id > 0))
					AND (@showInvoicedStateWithUninvoicedLinesOnly = 0 OR (@showInvoicedStateWithUninvoicedLinesOnly = 1 AND [Order].Status = 5 AND [Order].[UnInvoicedRowsCount] > 0))
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@citiesfilter = '' OR ([Customer].City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
					AND (@servicecontractid = 0 OR @servicecontractid = [Order].ServiceContractId) -- service contract filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadids = '' OR ([Order].ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectleadids)))) -- ProjectLead_Id filter
					AND (@ourreferenceids = '' OR ([Order].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
					AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
					--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					--			INTERSECT 
					--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
					AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@standardIds = '' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                    AND (@projectIds = '' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					AND
					(
						[Order].Number LIKE '%'+@search+'%'
						OR [Order].Name LIKE '%'+@search+'%'
						OR [Customer].Name LIKE '%'+@search+'%'
						OR [Order].Heading LIKE '%'+@search+'%'
						OR [OrderStandard].Name LIKE '%'+@search+'%'
						OR Responsible.Initial LIKE '%'+@search+'%'
						OR Equipment.Serial_Number LIKE '%'+@search+'%'
						OR EF.Name LIKE '%'+@search+'%'
						OR EM.Name LIKE '%'+@search+'%'
						OR ProjectLead.Name LIKE '%'+@search+'%'
						OR OrderType.Name LIKE '%'+@search+'%'
						OR Your_Reference LIKE '%'+@search+'%'
						OR InvoiceReference LIKE '%'+@search+'%'
						OR OrderStatusList.Name LIKE '%'+@search+'%'
						OR [Order].Description LIKE '%'+@search+'%'
						OR Tasks_Performed LIKE '%'+@search+'%'
						OR ProjectLead.Name LIKE '%'+@search+'%'
						OR Project.Number LIKE '%'+@search+'%'
						OR Project.Name LIKE '%'+@search+'%'
						OR (CONCAT_WS(', ', IIF (ProjectAddress.Address1 = '', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '', NULL, ProjectAddress.PostCode)
								)) LIKE '%'+@search+'%'
						OR ([Order].Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
									(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
					)
					-- Optimized stock availability filter - same logic as P_PaginateOrders
					AND (@enoughStockForPacking = 0 OR (@enoughStockForPacking = 1 AND (
						CASE
							WHEN [Order].Status = 5 THEN 0
							WHEN EXISTS (SELECT 1 FROM OrderStatusList osl WHERE osl.Status = [Order].Status AND osl.IsClosed = 1) THEN 0
							-- First check: Are there any unpacked products at all?
							WHEN NOT EXISTS (
								SELECT 1
								FROM [OrderOverview] oo
								INNER JOIN [Product] p ON p.Id = oo.Product_Id
								WHERE oo.Order_Id = [Order].Id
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
								WHERE oo.Order_Id = [Order].Id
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

			) AS OrderRecords --just adding some content here
			WHERE
				((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
				-- 20233 my order should return only ongoing (stateId: 2) orders
				AND (@orderlistType != 'user' OR (@orderlistType = 'user' AND IsUserIncluded = 1))
				AND (@orderlistType != 'my_order' OR (@orderlistType = 'my_order' AND IsMyOrder = 1))
				AND (@orderlistType != 'unassigned' OR (@orderlistType = 'unassigned' AND (Status = 1 OR ResponsibleOrParticipantExists = 0)))
				AND (@latestbookingstatus = '' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
				AND (
					@orderlistType != 'all'
					OR  (@orderlistType = 'all'
						AND  (
								(IsMyOrder = 1)
								OR (@canSeeUnAssigned = 1 and @canSeeOthersOrder = 1)
								or (@canSeeUnAssigned = 1 and (Status = 1))
								or (@canSeeOthersOrder = 1 and (Status != 1 ))
							)
						)
					)

			EXEC sp_recompile P_GetOrderPaginationTotalCount
END