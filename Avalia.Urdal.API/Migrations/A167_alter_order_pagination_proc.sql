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
    @standardIds NVARCHAR(max),
    @projectIds NVARCHAR(max),
	@departmentIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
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
	@unAssignedOrderOnly int,
	@havingSupplierInvoicesOnly int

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
	
	IF (@myOrderOnly = 1 and @user_id > 0)
	BEGIN
		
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

					AND (@ids = '''' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
					AND (@status = '''' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@havingSupplierInvoicesOnly = 0 or OrdersWithSupplierInoviceCount.TotalCount > 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@departmentIds = '''' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
					--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 

					--			INTERSECT 

					--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
					AND (@typeIds = '''' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@standardIds = '''' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                    AND (@projectIds = '''' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = ''1950-01-01 00:00:00'' AND @tilldate = ''9999-01-01 00:00:00'') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					-- 20233 my order should return only ongoing (stateId: 2) orders
					AND (@myOrderOnly = 0 
							OR (@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
							OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2)
							)
					--  to_be_assigned status id : 1
					AND (@unAssignedOrderOnly = 0 OR [Order].Status = 1)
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
								((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, '',''))) OR  (ParticipantCount > 0))
							'

	SET @SqlQuery = N'
			Select  
			OrderRecords_3.*, 
			UpcomoingTask.Id as UpcomoingTaskId,
			UpcomoingTask.DueDate as UpcomoingTaskDueDate,
			(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OrderOverview] WHERE Order_Id = OrderRecords_3.Id) AS Total_Ex_Vat,
			(SELECT ISNULL(SUM(Price), 0) FROM  [OrderOverview] WHERE Order_Id = OrderRecords_3.Id) AS Total_Incl_Vat,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = OrderRecords_3.Id) FOR JSON AUTO
			) AS Buildings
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
			--ProjectLead.DepartmentIds AS ProjectLead_DepartmentIds,
			[Order].DepartmentId,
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
            [Order].OrderDate,
            [Order].DeliveryTime,
            [Order].DeliveryTerm,
			OrderType.Name AS Type,
			[OrderStandard].Name AS Standard,
			[Department].Name AS DepartmentName,
			[Order].Description,
			[Order].Tasks_Performed,
			[Order].Participant,
			OrdersWithSupplierInoviceCount.TotalCount as NewSupplierInvoicesCount,
			(Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '','')) FOR JSON AUTO) AS Participant_Name,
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
			ResponsibleStatus.UserId As ResponsibleStatus_UserId,
			ResponsibleStatus.UserState As ResponsibleStatus_State,
			CurrentUserParticipantStatus.UserId As CurrentUserParticipantStatus_UserId,
			CurrentUserParticipantStatus.UserState As CurrentUserParticipantStatus_State,
			[Order].Project_Id,
			[Order].InvoiceReference,
			[Order].Your_Reference,
			Project.Number as ProjectNumber,
			Project.Name as ProjectName,
			(select TOP(1) * FROM SplitString(@responsibleid, '','') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '',''))) AS ParticipantCount,
            IIF(@responsibleid = '''', 0, [Order].Responsible_Id) AS ResponsibleFilter,
			IIF(@status = '''', 0, [Order].Status) AS StatusFilter
			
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
				LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
				LEFT JOIN [dbo].[Department] ON [Department].Id = [Order].DepartmentId
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
				LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = [Order].Standard_Id
				LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
				LEFT JOIN #OrdersWithSupplierInoviceCount as OrdersWithSupplierInoviceCount ON OrdersWithSupplierInoviceCount.OrderId = [Order].Id
				LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = [Order].Id
				LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = [Order].Id
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)) AS OrderRecords_3

			LEFT JOIN ToDo as UpcomoingTask ON UpcomoingTask.Id = (
				Select TOP(1) [ToDo].Id FROM [ToDo] 
					WHERE 
						[ToDo].ProjectId = OrderRecords_3.Id
						AND [ToDo].[DueDate] >= CAST(GETDATE() AS DATE)
					Order By [ToDo].[DueDate] ASC
			)
			ORDER BY RowNum
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max),
         @projectleadid int,  @departmentIds NVARCHAR(max), @typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max), 
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, @myOrderOnly int, @projectaddressid int, @unAssignedOrderOnly int, @havingSupplierInvoicesOnly int',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid,
		@projectleadid, @departmentIds, @typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, @myOrderOnly, @projectaddressid, @unAssignedOrderOnly, @havingSupplierInvoicesOnly;
	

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
	@departmentIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
    @typeIds NVARCHAR(max),
    @standardIds NVARCHAR(max),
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
	@unAssignedOrderOnly int,
	@havingSupplierInvoicesOnly int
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
	
	IF (@myOrderOnly = 1 and @user_id > 0)
	BEGIN
		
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
	END

	
	SELECT COUNT(*) AS Total FROM ( SELECT
			-- 1 - My Order
			(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), ','))) AS ParticipantCount,
            IIF(@responsibleid = '', 0, [Order].Responsible_Id) AS ResponsibleFilter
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

					AND (@ids = '' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
					AND (@status = '' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@havingSupplierInvoicesOnly = 0 or OrdersWithSupplierInoviceCount.TotalCount > 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
					--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					--			INTERSECT 
					--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
					AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@standardIds = '' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                    AND (@projectIds = '' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					-- 20233 my order should return only ongoing (stateId: 2) orders
					AND (@myOrderOnly = 0 
							OR (@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
							OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2)
							)
					--  to_be_assigned status id : 1
					AND (@unAssignedOrderOnly = 0 OR [Order].Status = 1)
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
			
			) AS OrderRecords --just adding some content here
			WHERE 
				((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))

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
	@departmentIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
    @typeIds NVARCHAR(max),
    @standardIds NVARCHAR(max),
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
	@unAssignedOrderOnly int,
	@havingSupplierInvoicesOnly int
AS
BEGIN

    SET NOCOUNT ON;

	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
	CREATE TABLE #CurrentUserOrdersWithParticipantInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;
	CREATE TABLE #CurrentUserOrdersWithResponsibleInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	IF (@myOrderOnly = 1 and @user_id > 0)
	BEGIN
		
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
					
					AND (@ids = '''' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
					AND (@status = '''' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
					AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@departmentIds = '''' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
					--AND (@ProjectLeadDepartmentIds = '''' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
					--			INTERSECT 
					--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
					AND (@typeIds = '''' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@standardIds = '''' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                    AND (@projectIds = '''' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = ''1950-01-01 00:00:00'' AND @tilldate = ''9999-01-01 00:00:00'') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
					-- 20233 my order should return only ongoing (stateId: 2) orders
					AND (@myOrderOnly = 0 
							OR (@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
							OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2)
							)
					--  to_be_assigned status id : 1
					AND (@unAssignedOrderOnly = 0 OR [Order].Status = 1)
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
	'

	SET @SqlQuery = N'SELECT * FROM (SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM ( SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
			CustomerId,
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
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			(select TOP(1) * FROM SplitString(@responsibleid, '','') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), '',''))) AS ParticipantCount,
            IIF(@responsibleid = '''', 0, [Order].Responsible_Id) AS ResponsibleFilter
			
            FROM [Order]
				LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
				LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
				LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
				LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
				LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
				LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
				LEFT JOIN [dbo].[Department] ON [Department].Id = [Order].DepartmentId
				LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
				LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = [Order].Id
				LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = [Order].Id
				'+ @CommonSearchQuery_1 + N'
			
			) AS OrderRecords --just adding some content here
			WHERE '+ @CommonSearchQuery_2 + N') AS OrderRecords_2
			WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
			'

	EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search NVARCHAR(255), @sortColumn NVARCHAR(MAX), @sortOrder NVARCHAR(4), @customerid int, @responsibleid NVARCHAR(max), @projectleadid int, @departmentIds NVARCHAR(max), @typeIds NVARCHAR(max), @projectIds NVARCHAR(max), @status NVARCHAR(MAX), @standardIds NVARCHAR(max),
		@fromdate NVARCHAR(50), @tilldate NVARCHAR(50), @equipmentid int, @zipfrom int, @zipto int, @ids NVARCHAR(MAX), @user_id int, @myOrderOnly int, @projectaddressid int, @unAssignedOrderOnly int, @havingSupplierInvoicesOnly int',
        @offset, @limit, @search, @sortColumn, @sortOrder, @customerid, @responsibleid,
		@projectleadid, @departmentIds, @typeIds, @projectIds, @status, @standardIds,
		@fromdate, @tilldate, @equipmentid, @zipfrom, @zipto, @ids, @user_id, @myOrderOnly, @projectaddressid, @unAssignedOrderOnly, @havingSupplierInvoicesOnly;
	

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
	@departmentIds NVARCHAR(max),
    @standardIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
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
	@unAssignedOrderOnly int,
	@havingSupplierInvoicesOnly int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	SET NOCOUNT ON;


	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithParticipantInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithParticipantInfo;
	CREATE TABLE #CurrentUserOrdersWithParticipantInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	IF OBJECT_ID('tempdb..#CurrentUserOrdersWithResponsibleInfo') IS NOT NULL DROP TABLE #CurrentUserOrdersWithResponsibleInfo;
	CREATE TABLE #CurrentUserOrdersWithResponsibleInfo (OrderId INT, [Status] int, UserId int, UserState int);
	
	IF (@myOrderOnly = 1 and @user_id > 0)
	BEGIN
		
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
	END

	-- interfering with SELECT statements.


	SELECT COUNT(*) AS Total FROM (
		SELECT
		(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING([Order].Participant, 2, LEN([Order].Participant) - 2), ','))) AS ParticipantCount,
		IIF(@responsibleid = '', 0, [Order].Responsible_Id) AS ResponsibleFilter
		FROM [Order]
			LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = [Order].Type_Id
			LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
			LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
			LEFT JOIN [dbo].CustomerAddress As ProjectAddress ON ProjectAddress.Id = [Order].ProjectAddressId
			LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
			LEFT JOIN [dbo].Project ON Project.Id = [Order].Project_Id
			LEFT JOIN #CurrentUserOrdersWithResponsibleInfo as ResponsibleStatus ON ResponsibleStatus.OrderId = [Order].Id
			LEFT JOIN #CurrentUserOrdersWithParticipantInfo as CurrentUserParticipantStatus ON CurrentUserParticipantStatus.OrderId = [Order].Id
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

				AND (@ids = '' OR ([Order].Id IN (SELECT value FROM OPENJSON(@ids)))) -- type filter
				AND (@status = '' OR ([Order].Status IN (SELECT value FROM OPENJSON(@status)))) -- type filter
				AND ([Order].PcKasse_Id is null or [Order].PcKasse_Id = 0)
				AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
				AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
				AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
				AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
				--AND (@ProjectLeadDepartmentIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
				--				INTERSECT 
				--				SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
				AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
				AND (@standardIds = '' OR ([Order].Standard_Id IN (SELECT value FROM OPENJSON(@standardIds)))) -- standard filter
                AND (@projectIds = '' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
				AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
				-- 20233 my order should return only ongoing (stateId: 2) orders
				AND (@myOrderOnly = 0 
						OR (@user_id = [Order].Responsible_Id AND ResponsibleStatus.UserState = 2)
						OR (@user_id = CurrentUserParticipantStatus.UserId AND CurrentUserParticipantStatus.UserState = 2)
						)
				--  to_be_assigned status id : 1
				AND (@unAssignedOrderOnly = 0 OR [Order].Status = 1)
				AND
				(
					[Order].Number LIKE '%'+@search+'%'
					OR [Order].Name LIKE '%'+@search+'%'
					OR [Customer].Name LIKE '%'+@search+'%'
					OR [Order].Heading LIKE '%'+@search+'%'
					OR OrderType.Name LIKE '%'+@search+'%'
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
			
		) AS OrderRecords --just adding some content here
		WHERE 
		((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))

	EXEC sp_recompile P_GetOrderPaginationTotalCountForPWA
END

GO