ALTER    PROCEDURE [dbo].[P_GetInvoicePaginationTotalCount]
	-- Add the parameters for the stored procedure here
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @status varchar(255),
	@orderId int,
	@customerId int,
	@parentInvoiceId int,
	@projectId int,
	@projectleadid int,
	@departmentIds NVARCHAR(max),
	--@ProjectLeadDepartmentIds NVARCHAR(max),
	@orderCustomerIds varchar(max),
	@invoiceToIds varchar(max),
	@invoiceDateFrom datetime,
	@invoiceDateTill datetime,
	@dueDateFrom datetime,
	@dueDateTill datetime,
	@totalExVatFrom decimal,
	@totalExVatTo decimal

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	
	SELECT count(*)
        FROM (
        SELECT  Invoice.*,
		[Order].Name As Order_Name,
		[Order].Project_Id As Order_Project_Id,
		[Order].Number As Order_Number,
		CurrentInvoiceActivity.MailId As MailId,
		CurrentInvoiceActivity.MailStatus As MailStatus 
		FROM Invoice
		LEFT JOIN [Order]  ON [Order].Id = Invoice.Order_Id
		LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = [Order].ProjectLead_Id
		LEFT JOIN (
			SELECT Invoice_Id, MAX(Id) AS MaxId
			FROM InvoiceActivity
			GROUP BY Invoice_Id
		) AS LatestInvoiceActivity ON Invoice.Id = LatestInvoiceActivity.Invoice_Id
		LEFT JOIN InvoiceActivity AS CurrentInvoiceActivity ON LatestInvoiceActivity.MaxId = CurrentInvoiceActivity.Id
		where (@status = ''
			OR (@status = 'draft' and Invoice.Status = @status)
			OR (@status = 'completed' and Invoice.Status = @status)
			OR (@status = 'paid' and Invoice.IsPaid = 1)
			OR (@status = 'unpaid' and Invoice.IsPaid != 1)
			OR (@status = 'toBeExported' and (Invoice.Exported_For_Uni = 1 or Invoice.Exported_For_Visma = 1))
			OR (@status = 'exported' and (Invoice.Exported_For_Uni != 1 and Invoice.Exported_For_Visma != 1))
			)
		AND (@orderId = 0  OR (Invoice.Order_Id = @orderId 
								OR  (@parentInvoiceId != 0  AND Invoice.Id = @parentInvoiceId)
								OR [Order].Parent_Invoice_Id IN (SELECT Id FROM Invoice WHERE Order_Id = @orderId)
								))
		AND (@projectId = 0 OR [Order].Project_Id = @projectId)
		AND (@customerId  = 0 OR (Invoice.OrderCustomer_Id = @customerId OR Invoice.Customer_Id = @customerId))
		AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
		AND (@departmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@departmentIds)))) -- type filter
		--AND (@ProjectLeadDepartmentIds = '' OR ((SELECT COUNT(*) FROM (SELECT value FROM OPENJSON(@ProjectLeadDepartmentIds) 
		--			INTERSECT 
		--			SELECT value FROM OPENJSON(ProjectLead.DepartmentIds)) AS common_values) > 0)) -- ProjectLeadDepartment filter
		AND (@orderCustomerIds = '' OR (Invoice.OrderCustomer_Id IN (SELECT value FROM OPENJSON(@orderCustomerIds))))
		AND (@invoiceToIds = '' OR (Invoice.Customer_Id IN (SELECT value FROM OPENJSON(@invoiceToIds))))
		AND (Invoice.Invoice_Date >= @invoiceDateFrom OR @invoiceDateFrom IS NULL)
		AND (Invoice.Invoice_Date <= @invoiceDateTill OR @invoiceDateTill IS NULL)
		AND (Invoice.Due_Date >= @dueDateFrom OR @dueDateFrom IS NULL)
		AND (Invoice.Due_Date <= @dueDateTill OR @dueDateTill IS NULL)
		AND ((@totalExVatFrom > 0 AND @totalExVatTo > 0 AND (Invoice.Total_Sum >= @totalExVatFrom AND Invoice.Total_Sum <= @totalExVatTo))
				OR (@totalExVatFrom > 0 AND @totalExVatTo = 0 AND Invoice.Total_Sum >= @totalExVatFrom)
				OR (@totalExVatTo > 0 AND @totalExVatFrom = 0 AND Invoice.Total_Sum <= @totalExVatTo)
				OR (@totalExVatTo = 0 AND @totalExVatFrom = 0))
        AND ((Invoice.Number LIKE '%' + @search + '%')
				OR (Invoice.CustomerName LIKE '%' + @search + '%')
				OR (Invoice.OrderCustomerName LIKE '%' + @search + '%'))
    ) AS CustomersWithRowNumbers
		
	EXEC sp_recompile P_GetInvoicePaginationTotalCount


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