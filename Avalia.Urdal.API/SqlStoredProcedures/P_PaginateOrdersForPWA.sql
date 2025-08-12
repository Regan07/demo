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
            AND (@enoughStockForPacking = 0 OR (@enoughStockForPacking = 1 AND (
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
            ) = 1))  -- stock availability filter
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

	EXEC sp_recompile P_PaginateOrdersForPWA

END