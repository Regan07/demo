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
	@enoughStockForPacking int = 0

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

	SET @SqlQuery = @StockCalculationQuery + N'
			Select 
			OrderRecords_4.*,
			((Total_DB * 100) / CASE WHEN Total_Ex_Vat = 0 THEN 1 ELSE Total_Ex_Vat END) AS Total_DG
			from
			(
			Select 
			OrderRecords_3.*, 
			UpcomoingTask.Id as UpcomoingTaskId,
			UpcomoingTask.DueDate as UpcomoingTaskDueDate,
			SmsSentTrack.DateOn As LastSmsSent,
			MailSentHistory.SentOn As LastMailSent,

			(SELECT COUNT(*) FROM  [OrderOverview] 
					WHERE 
						Order_Id = OrderRecords_3.Id 
						AND ([OrderOverview].Invoice_Id is null OR [OrderOverview].Invoice_Id = 0)
						AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
						AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
					) AS Total_UninvoicedRows_Count,

			(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OrderOverview] 
				WHERE Order_Id = OrderRecords_3.Id 
				AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
				AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
				AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
				AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
				AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Ex_Vat,
			
			(SELECT ISNULL(SUM(DB), 0) FROM  [OrderOverview] 
				WHERE Order_Id = OrderRecords_3.Id 
				AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
				AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
				AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
				AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
				AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_DB,
			
			(SELECT ISNULL(SUM(Price), 0) FROM  [OrderOverview] 
				WHERE Order_Id = OrderRecords_3.Id
				AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
				AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
				AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
				AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
				AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Incl_Vat,
			
			(SELECT ISNULL(SUM(Cost), 0) FROM  [OrderOverview] 
				WHERE Order_Id = OrderRecords_3.Id 
				AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
				AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
				AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
				AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
				AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0)) AS Total_Cost,
			
			(SELECT ISNULL(SUM(Cost), 0) FROM  [OrderOverview] 
				WHERE Order_Id = OrderRecords_3.Id
				AND (([OrderOverview].Is_Excluded is null OR [OrderOverview].Is_Excluded = 0) 
				AND ([OrderOverview].Is_Excluded_From_Invoice is null OR [OrderOverview].Is_Excluded_From_Invoice = 0))
				AND ([OrderOverview].Parent_Row is null OR [OrderOverview].Parent_Row = 0) 
				AND ([OrderOverview].PackageId is null OR [OrderOverview].PackageId = 0) 
				AND ([OrderOverview].MainPackageId is null OR [OrderOverview].MainPackageId = 0) 
				AND ([OrderOverview].Invoice_Id is not null OR [OrderOverview].Invoice_Id != 0)) AS Total_Invoiced_Cost,
			
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = OrderRecords_3.Id) FOR JSON AUTO
			) AS Buildings,
			
			'+ @StockSelectQuery + N'

			FROM 
				(SELECT * FROM 
					(SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM 
						(SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
			[Order].CustomerId,
			[Customer].Name AS CustomerName,
			[Contact].FirstName As Contact_FirstName,
			[Contact].LastName As Contact_LastName,
			[Order].ProjectLead_Id,
			ProjectLead.Name AS ProjectLead_Name,
			OurReference.Name as OurReference_Name,
			--ProjectLead.DepartmentIds AS ProjectLead_DepartmentIds,
			[Order].DepartmentId,
            [Order].Responsible_Id,
			Responsible.Initial AS ResponsibleName,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Progress,
            [Order].StartDate,
			[Order].EndDate,
			[Order].ProjectAddressId,
			[Order].ServiceContractId,
			[Order].UnInvoicedRowsCount,
			[Order].StartAt,
			[Order].EndAt,
            [Order].Type_Id,
            [Order].OrderDate,
			[Order].DeliveryDate,
            [Order].DeliveryTime,
            [Order].DeliveryTerm,
            [Order].VismaBusiness_Id,
			[Order].InvoiceCurrencyId,
			OrderType.Name AS Type,
			[OrderStandard].Name AS Standard,
			[Department].Name AS DepartmentName,
			[Order].Description,
			[Order].Tasks_Performed,
			[Order].Internal_Comments,
			[Order].Participant,
			OrdersWithSupplierInoviceCount.TotalCount as NewSupplierInvoicesCount,
			(Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '','')) FOR JSON AUTO) AS Participant_Name,
            [Order].Status,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			(TRY_CAST(ProjectAddress.PostCode as int)) AS ProjectAddress_Zip,
			(SELECT CONCAT_WS('', '', IIF (ProjectAddress.Address1 = '''', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '''', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '''', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '''', NULL, ProjectAddress.PostCode)
								)) AS ProjectAddress_Info,
			Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
			Equipment.Model_Id AS Equipment_Model_Id,
			Equipment.Serial_Number AS Equipment_Serial_Number,
			EF.Name As Equipment_Fabricate_Name,
			EM.Name As Equipment_Model_Name,
			Equipment.Id As Equipment_Id,
			ResponsibleStatus.UserId As ResponsibleStatus_UserId,
			ResponsibleStatus.UserState As ResponsibleStatus_State,
			CurrentUserParticipantStatus.UserId As CurrentUserParticipantStatus_UserId,
			CurrentUserParticipantStatus.UserState As CurrentUserParticipantStatus_State,
			[Order].Project_Id,
			[Order].InvoiceReference,
			[Order].Your_Reference,
			[Order].CustomerPhone_Dialcode,
			[Order].CustomerPhone,
			[Order].CustomerEmail,
			Project.Number as ProjectNumber,
			Project.Name as ProjectName,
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
			IIF(@status = '''', 0, [Order].Status) AS StatusFilter,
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
			LEFT JOIN  [dbo].Equipment ON 
				Equipment.Id = (
					SELECT TOP(1) Equipment_Id 
					FROM OrderEquipment 
					WHERE (@equipmentid = 0 OR OrderEquipment.Equipment_Id = @equipmentid) 
						AND OrderEquipment.Order_Id = [Order].Id
				)
				LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
				LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
				LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = [Order].Responsible_Id
				LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Order].Our_Reference
				LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = [Order].CustomerId
				LEFT JOIN [dbo].[Contact] ON [Contact].Id = [Order].Contact_Id
				LEFT JOIN [dbo].[Department] ON [Department].Id = [Order].DepartmentId
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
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
					WHERE Comments = ''SentConfirmation''
						AND [OrderHistory].OrderId = [Order].Id
				)
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)) AS OrderRecords_3

			LEFT JOIN (
				SELECT RecordId, MAX(Id) AS MaxId
				FROM SmsSentTrack
				WHERE ModuleId = 1
				GROUP BY RecordId
			) AS LastSmsSentActivity ON OrderRecords_3.Id = LastSmsSentActivity.RecordId
			LEFT JOIN SmsSentTrack ON LastSmsSentActivity.MaxId = SmsSentTrack.Id

			LEFT JOIN (
					SELECT RecordId, MAX(Id) AS MaxId
					FROM MailSentHistory
					WHERE ModuleId = 1
					GROUP BY RecordId
			) AS LastMailSentActivity ON OrderRecords_3.Id = LastMailSentActivity.RecordId
			LEFT JOIN MailSentHistory ON LastMailSentActivity.MaxId = MailSentHistory.Id

			LEFT JOIN ToDo as UpcomoingTask ON UpcomoingTask.Id = (
				Select TOP(1) [ToDo].Id FROM [ToDo] 
					WHERE 
						[ToDo].ProjectId = OrderRecords_3.Id
						AND [ToDo].[DueDate] >= CAST(GETDATE() AS DATE)
					Order By [ToDo].[DueDate] ASC
			)
			) As OrderRecords_4 ORDER BY RowNum
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadids NVARCHAR(max), @ourreferenceids NVARCHAR(max), @departmentIds NVARCHAR(max), 
		@typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max),
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, 
		@projectaddressid int, @servicecontractid int, @orderlistType NVARCHAR(50), @canSeeOthersOrder int, @canSeeUnAssigned int, @havingSupplierInvoicesOnly int,
		@bookingsentconfirmation int, @latestbookingstatus varchar(MAX), @showInvoicedStateWithUninvoicedLinesOnly int, @citiesfilter varchar(MAX), @enoughStockForPacking int',

        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid, @projectleadids, @ourreferenceids, @departmentIds,
		@typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id,
		@projectaddressid, @servicecontractid, @orderlistType, @canSeeOthersOrder, @canSeeUnAssigned, @havingSupplierInvoicesOnly,
		@bookingsentconfirmation, @latestbookingstatus, @showInvoicedStateWithUninvoicedLinesOnly, @citiesfilter, @enoughStockForPacking;
	

	EXEC sp_recompile P_PaginateOrders

END