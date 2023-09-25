ALTER PROCEDURE [dbo].[P_PaginateOrders]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @customerid int,
    @responsibleid  NVARCHAR(max),
	@projectleadid int,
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
	@myOrderOnly int,
	@projectaddressid int,
	@unAssignedOrderOnly int
AS
BEGIN
		-- Drop the temporary table if it already exists
	IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
		DROP TABLE #IdsArrayForOrder;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #IdsArrayForOrder (id int);
	INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');

    SET NOCOUNT ON;

	IF @sortOrder NOT IN ('ASC', 'DESC')
	BEGIN
		-- Set a default value for @sortOrder if it contains an invalid value
		SET @sortOrder = 'ASC';
	END
	
	 -- Construct the dynamic SQL query
	DECLARE @SqlQuery NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
	DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

	
	SET @CommonSearchQuery_1 = N'
				WHERE
				(@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
				AND (([Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                        ((Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding
                                WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                                IN (Select Building.Id From Building WHERE 
                                        ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom AND TRY_CAST(Building.Zip as int) <= @zipto))
                                        OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) = @zipfrom))
                                        OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) = @zipto))))
                                        
                        
					))))
					OR 
					((@zipfrom = 0 AND @zipto = 0) 
							OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom AND TRY_CAST([Customer].PostCode as int) <= @zipto))
							OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST([Customer].PostCode as int) = @zipfrom))
							OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) = @zipto))))

					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@typeIds = '''' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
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
				(@myOrderOnly = 0 OR Is_My_Order = 1)
				AND (@unAssignedOrderOnly = 0 OR Is_UnAssigned_Order = 1)
				AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, '',''))) OR  (ParticipantCount > 0))
				AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, '','')))
	'

	SET @SqlQuery = N'
			Select *, 
			(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OrderOverview] WHERE Order_Id = OrderRecords_3.Id) AS Total_Ex_Vat,
			(SELECT ISNULL(SUM(Price), 0) FROM  [OrderOverview] WHERE Order_Id = OrderRecords_3.Id) AS Total_Incl_Vat,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = OrderRecords_3.Id) FOR JSON AUTO
			) AS Buildings,
			(SELECT COUNT(*) FROM TripletexSupplierInvoice WHERE 
				TripletexSupplierInvoice.IsImported = 0 AND (TripletexSupplierInvoice.IsDeleted is null OR TripletexSupplierInvoice.IsDeleted = 0)AND (TripletexSupplierInvoice.OrderId = OrderRecords_3.Id)) As NewSupplierInvoicesCount
			FROM 
				(SELECT * FROM 
					(SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM 
						(SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
			CustomerId,
			[Customer].Name AS CustomerName,
			[Order].ProjectLead_Id,
			ProjectLead.Name AS ProjectLead_Name,
            [Order].Responsible_Id,
			Responsible.Initial AS ResponsibleName,
            [Order].SharePoint_Id,
			[Order].Heading,
            [Order].StartDate,
			[Order].EndDate,
			[Order].ProjectAddressId,
			[Order].StartAt,
			[Order].EndAt,
            [Order].Type_Id,
			OrderType.Name AS Type,
			[OrderStandard].Name AS Standard,
			[Order].Description,
			[Order].Tasks_Performed,
			[Order].Participant,
			(Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '','')) FOR JSON AUTO) AS Participant_Name,
			--[Order].OrderTotalExVat AS Total_Ex_Vat,
			--[Order].OrderTotalIncVat AS Total_Incl_Vat,
            [Order].Status,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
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
			-- 1 - My Order
			IIF([Order].Responsible_Id = @user_id OR (sysConfig.Include_ProjectLeader_Also_In_MyOrders = 1 AND [Order].ProjectLead_Id = @user_id), 1, 
						IIF(@user_id IN (Select * from  SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '','')), 1, 0)
					) AS Is_My_Order,
			-- 2 - unAssigned,
			IIF([Order].Responsible_Id > 0 OR (Select COUNT(*) from  SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '','')) > 0, 0, 1) AS Is_UnAssigned_Order,
			[Order].Project_Id,
			[Order].InvoiceReference,
			[Order].Your_Reference,
			Project.Number as ProjectNumber,
			Project.Name as ProjectName,
			(select TOP(1) * FROM SplitString(@responsibleid, '','') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '',''))) AS ParticipantCount,
            IIF(@responsibleid = '''', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			IIF(@status = '''', 0, [Order].Status) AS StatusFilter
			
            FROM [Order]
			RIGHT JOIN #IdsArrayForOrder ON (@ids = '''' OR #IdsArrayForOrder.id = [Order].Id)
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
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
				LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
				LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset))AS OrderRecords_3
			ORDER BY RowNum
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadid int, @typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, @myOrderOnly int, @projectaddressid int, @unAssignedOrderOnly int',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid, @projectleadid, @typeIds, @projectIds, @status, @fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, @myOrderOnly, @projectaddressid, @unAssignedOrderOnly;
	

	EXEC sp_recompile P_PaginateOrders

END

GO

ALTER PROCEDURE [dbo].[P_GetOrderPaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
	@search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @customerid int,
    @responsibleid  NVARCHAR(max),
	@projectleadid int,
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
	@myOrderOnly int,
	@projectaddressid int,
	@unAssignedOrderOnly int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
		DROP TABLE #IdsArrayForOrder;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #IdsArrayForOrder (id int);
	INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');
	
	SELECT COUNT(*) AS Total FROM ( SELECT
			-- 1 - My Order
			IIF([Order].Responsible_Id = @user_id OR [Order].ProjectLead_Id = @user_id, 1, 
						IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)
					) AS Is_My_Order,
			-- 2 - unAssigned,
			IIF([Order].Responsible_Id > 0 OR (Select COUNT(*) from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')) > 0, 0, 1) AS Is_UnAssigned_Order,
			(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
            IIF(@responsibleid = '', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			IIF(@status = '', 0, [Order].Status) AS StatusFilter
            FROM [Order]
			RIGHT JOIN #IdsArrayForOrder ON (@ids = '' OR #IdsArrayForOrder.id = [Order].Id)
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
				WHERE
				(@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
				AND (([Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                        ((Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding
                                WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                                IN (Select Building.Id From Building WHERE 
                                        ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom AND TRY_CAST(Building.Zip as int) <= @zipto))
                                        OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) = @zipfrom))
                                        OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) = @zipto))))
                                        
                        
					))))
					OR 
					((@zipfrom = 0 AND @zipto = 0) 
							OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom AND TRY_CAST([Customer].PostCode as int) <= @zipto))
							OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST([Customer].PostCode as int) = @zipfrom))
							OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) = @zipto))))

					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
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
						OR (CONCAT_WS(', ', IIF (ProjectAddress.Address1 = '', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '', NULL, ProjectAddress.PostCode)
								)) LIKE '%'+@search+'%'
						OR ([Order].Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
									(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
					)
			
			) AS OrderRecords --just adding some content here
			WHERE 
			(@myOrderOnly = 0 OR Is_My_Order = 1)
				AND (@unAssignedOrderOnly = 0 OR Is_UnAssigned_Order = 1)
				AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
				AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))

			EXEC sp_recompile P_GetOrderPaginationTotalCount
END

GO

ALTER PROCEDURE [dbo].[P_PaginateOrdersForPWA]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @customerid int,
    @responsibleid  NVARCHAR(max),
	@projectleadid int,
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
	@myOrderOnly int,
	@projectaddressid int,
	@unAssignedOrderOnly int
AS
BEGIN
		-- Drop the temporary table if it already exists
	IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
		DROP TABLE #IdsArrayForOrder;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #IdsArrayForOrder (id int);
	INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');

    SET NOCOUNT ON;

	IF @sortOrder NOT IN ('ASC', 'DESC')
	BEGIN
		-- Set a default value for @sortOrder if it contains an invalid value
		SET @sortOrder = 'ASC';
	END
	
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
                                        OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) = @zipfrom))
                                        OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) = @zipto))))
                                        
                        
					))))
					OR 
					((@zipfrom = 0 AND @zipto = 0) 
							OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom AND TRY_CAST([Customer].PostCode as int) <= @zipto))
							OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST([Customer].PostCode as int) = @zipfrom))
							OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) = @zipto))))

					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@typeIds = '''' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@projectIds = '''' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = ''1950-01-01 00:00:00'' AND @tilldate = ''9999-01-01 00:00:00'') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					AND
					(
						[Order].Number LIKE ''%''+@search+''%''
						OR [Order].Name LIKE ''%''+@search+''%''
						OR [Customer].Name LIKE ''%''+@search+''%''
						OR [Order].Heading LIKE ''%''+@search+''%''
						OR OrderType.Name LIKE ''%''+@search+''%''
						-- OR [OrderStandard].Name LIKE ''%''+@search+''%''
						-- OR Responsible.Initial LIKE ''%''+@search+''%''
						-- OR Equipment.Serial_Number LIKE ''%''+@search+''%''
						-- OR EF.Name LIKE ''%''+@search+''%''
						-- OR EM.Name LIKE ''%''+@search+''%''
						-- OR ProjectLead.Name LIKE ''%''+@search+''%''
						-- OR Your_Reference LIKE ''%''+@search+''%''
						-- OR InvoiceReference LIKE ''%''+@search+''%''
						OR OrderStatusList.Name LIKE ''%''+@search+''%''
						OR [Order].Description LIKE ''%''+@search+''%''
						OR Tasks_Performed LIKE ''%''+@search+''%''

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
				(@myOrderOnly = 0 OR Is_My_Order = 1)
				AND (@unAssignedOrderOnly = 0 OR Is_UnAssigned_Order = 1)
				AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, '',''))) OR  (ParticipantCount > 0))
				AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, '','')))  
	'

	SET @SqlQuery = N'SELECT * FROM (SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM ( SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
			CustomerId,
			[Customer].Name AS CustomerName,
			-- [Order].ProjectLead_Id,
			-- ProjectLead.Name AS ProjectLead_Name,
            -- [Order].Responsible_Id,
			-- Responsible.Initial AS ResponsibleName,
            -- [Order].SharePoint_Id,
			-- [Order].Heading,
            [Order].StartDate,
			[Order].EndDate,
			-- [Order].ProjectAddressId,
			[Order].StartAt,
			[Order].EndAt,
            [Order].Type_Id,
			OrderType.Name AS Type,
			-- [OrderStandard].Name AS Standard,
			[Order].Description,
			[Order].Tasks_Performed,
			-- [Order].Participant,
			-- (Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), '','')) FOR JSON AUTO) AS Participant_Name,
			-- [Order].OrderTotalExVat AS Total_Ex_Vat,
			-- [Order].OrderTotalIncVat AS Total_Incl_Vat,
            [Order].Status,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			-- 1 - My Order
			IIF([Order].Responsible_Id = @user_id OR (sysConfig.Include_ProjectLeader_Also_In_MyOrders = 1 AND [Order].ProjectLead_Id = @user_id), 1, 
						IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), '','')), 1, 0)
					) AS Is_My_Order,
			-- 2 - unAssigned,
			IIF([Order].Responsible_Id > 0 OR (Select COUNT(*) from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), '','')) > 0, 0, 1) AS Is_UnAssigned_Order,
			-- [Order].Project_Id,
			-- [Order].InvoiceReference,
			-- [Order].Your_Reference,
			(select TOP(1) * FROM SplitString(@responsibleid, '','') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), '',''))) AS ParticipantCount,
            IIF(@responsibleid = '''', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			IIF(@status = '''', 0, [Order].Status) AS StatusFilter
			
            FROM [Order]
			RIGHT JOIN #IdsArrayForOrder ON (@ids = '''' OR #IdsArrayForOrder.id = [Order].Id)
			--LEFT JOIN 
			--	[dbo].Equipment 
			--ON 
			--	Equipment.Id = (
			--		SELECT TOP(1) Equipment_Id 
			--		FROM OrderEquipment 
			--		WHERE (@equipmentid = 0 OR OrderEquipment.Equipment_Id = @equipmentid) 
			--			AND OrderEquipment.Order_Id = [Order].Id
			--	)
			--	LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
			--	LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
			--	LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = [Order].Responsible_Id
			--	LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
			--	LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(50), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadid int, @typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, @myOrderOnly int, @projectaddressid int, @unAssignedOrderOnly int',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid, @projectleadid, @typeIds, @projectIds, @status, @fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, @myOrderOnly, @projectaddressid, @unAssignedOrderOnly;
	

	EXEC sp_recompile P_PaginateOrdersForPWA

END

GO

ALTER PROCEDURE [dbo].[P_GetOrderPaginationTotalCountForPWA]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
	@search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @customerid int,
    @responsibleid  NVARCHAR(max),
	@projectleadid int,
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
	@myOrderOnly int,
	@projectaddressid int,
	@unAssignedOrderOnly int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	SET NOCOUNT ON;

	IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
		DROP TABLE #IdsArrayForOrder;

	-- Create the temporary table to hold the Ids
	CREATE TABLE #IdsArrayForOrder (id int);
	INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');

	-- interfering with SELECT statements.


	SELECT COUNT(*) AS Total FROM ( SELECT
			-- 1 - My Order
		IIF([Order].Responsible_Id = @user_id OR [Order].ProjectLead_Id = @user_id, 1, 
					IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)
				) AS Is_My_Order,
		-- 2 - unAssigned,
		IIF([Order].Responsible_Id > 0 OR (Select COUNT(*) from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')) > 0, 0, 1) AS Is_UnAssigned_Order,
		(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
		IIF(@responsibleid = '', 0, [Order].Responsible_Id) AS ResponsibleFilter,
		IIF(@status = '', 0, [Order].Status) AS StatusFilter
		FROM [Order]
		RIGHT JOIN #IdsArrayForOrder ON (@ids = '' OR #IdsArrayForOrder.id = [Order].Id)
		--LEFT JOIN 
		--	[dbo].Equipment 
		--ON 
		--	Equipment.Id = (
		--		SELECT TOP(1) Equipment_Id 
		--		FROM OrderEquipment 
		--		WHERE (@equipmentid = 0 OR OrderEquipment.Equipment_Id = @equipmentid) 
		--			AND OrderEquipment.Order_Id = [Order].Id
		--	)
		--	LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
		--	LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
		--	LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = [Order].Responsible_Id
		--	LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
			LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
			LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
			LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
		--	LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
			WHERE
			-- (@equipmentid = 0 OR @equipmentid = Equipment.Id) -- equipment filter
				(([Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                        ((Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding
                                WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                                IN (Select Building.Id From Building WHERE 
                                        ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) >= @zipfrom AND TRY_CAST(Building.Zip as int) <= @zipto))
                                        OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST(Building.Zip as int) = @zipfrom))
                                        OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST(Building.Zip as int) = @zipto))))
                                        
                        
					))))
					OR 
					((@zipfrom = 0 AND @zipto = 0) 
							OR ((@zipfrom > 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) >= @zipfrom AND TRY_CAST([Customer].PostCode as int) <= @zipto))
							OR ((@zipfrom > 0 AND @zipto = 0) AND (TRY_CAST([Customer].PostCode as int) = @zipfrom))
							OR ((@zipfrom = 0 AND @zipto > 0) AND (TRY_CAST([Customer].PostCode as int) = @zipto))))

				AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
				AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
				AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
				AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
				AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
				AND (@projectIds = '' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
				AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
				AND
				(
					[Order].Number LIKE '%'+@search+'%'
					OR [Order].Name LIKE '%'+@search+'%'
					OR [Customer].Name LIKE '%'+@search+'%'
					OR [Order].Heading LIKE '%'+@search+'%'
					OR OrderType.Name LIKE '%'+@search+'%'
					-- OR [OrderStandard].Name LIKE ''%''+@search+''%''
					-- OR Responsible.Initial LIKE ''%''+@search+''%''
					-- OR Equipment.Serial_Number LIKE ''%''+@search+''%''
					-- OR EF.Name LIKE ''%''+@search+''%''
					-- OR EM.Name LIKE ''%''+@search+''%''
					-- OR ProjectLead.Name LIKE ''%''+@search+''%''
					-- OR ProjectLead.Name LIKE '%'+@search+'%'
					-- OR Your_Reference LIKE '%'+@search+'%'
					-- OR InvoiceReference LIKE '%'+@search+'%'
					OR OrderStatusList.Name LIKE '%'+@search+'%'
					OR [Order].Description LIKE '%'+@search+'%'
					OR Tasks_Performed LIKE '%'+@search+'%'
					OR (CONCAT_WS(', ', IIF (ProjectAddress.Address1 = '', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '', NULL, ProjectAddress.PostCode)
								)) LIKE '%'+@search+'%'
					OR ([Order].Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
								(Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
				)
			
		) AS OrderRecords --just adding some content here
		WHERE 
		(@myOrderOnly = 0 OR Is_My_Order = 1)
			AND (@unAssignedOrderOnly = 0 OR Is_UnAssigned_Order = 1)
			AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
			AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))

	EXEC sp_recompile P_GetOrderPaginationTotalCountForPWA
END