 CREATE OR ALTER PROCEDURE [dbo].[P_PaginateInspections]
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),
    @order int,
	
	@status varchar(2000),
	@equipmentId int,
	
	@nextInspectionDateFrom datetime,
	@nextInspectionDateTill datetime,
	@inspectionDateFrom datetime,
	@inspectionDateTill datetime,

	@orderDateFrom datetime,
	@orderDateTill datetime,
	@havingOrderFilter int,
	
	@customerId int,
	@orderDepartmentIds varchar(255),
	@orderId int,
	
	@withoutOrderOnly int,
	@inspectedBy int,
	@equipmentareaid int,
	@typeId int,
	@workTypeId int = 0
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
    SELECT  
            Inspection.Id,    
			Inspection.[Name],
			Inspection.[Date],
			Inspection.[ControlNumber],
			Inspection.InspectedBy,
			Inspection.EquipmentId,
			Inspection.CustomerId,
			Inspection.OrderId,
			Inspection.LastInspected,
			Inspection.NextInspection,
			Inspection.IsHidden,
			Inspection.TimeInterval,
			Inspection.ContactId,
			Inspection.[Status],
			Inspection.[TypeId],
			Inspection.CreatedBy,
			Inspection.ModifiedBy,
			Inspection.CreatedAt,
			Inspection.ModifiedAt,
			Inspection.LastMailSent,
			Inspection.IsCorrectedInspection,
			Equipment.Number as Equipment_Number,
			Equipment.Serial_Number as Equipment_Serial_Number,
			Equipment.Machine as Equipment_Name,
			EquipmentFabricate.Name as EquipmentFabricate_Name,
			EquipmentModel.Name as EquipmentModel_Name,
			[User].Name as InspectedBy_Name,
			[Order].Name as OrderName,
			[Order].StartDate as OrderStartDate,
			[Order].DepartmentId as Order_DepartmentId,
			[Department].Name as Order_DepartmentName,
			[Order].Number as OrderNumber,
			Customer.Name as Customer_Name,
			[InspectionWorkType].Name as WorkTypeName,
			[InspectionControlType].Name as TypeName
			FROM [Inspection]
		LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
		LEFT JOIN EquipmentFabricate ON EquipmentFabricate.Id = Equipment.Fabricate_Id
		LEFT JOIN EquipmentModel ON EquipmentModel.Id = Equipment.Model_Id
		LEFT JOIN [User] ON [User].Id = Inspection.InspectedBy
		LEFT JOIN [Order] ON [Order].Id = Inspection.OrderId
		LEFT JOIN [Department] ON [Department].Id = [Order].[DepartmentId]
		LEFT JOIN [Customer] ON Customer.Id = Inspection.CustomerId
		LEFT JOIN [InspectionControlType] ON InspectionControlType.Id = Inspection.TypeId
		LEFT JOIN [InspectionWorkType] ON InspectionWorkType.Id = Inspection.WorkTypeId

		WHERE 
		(@equipmentId = 0 OR (@equipmentId = [Inspection].EquipmentId))
		AND (@equipmentareaid = 0 OR (@equipmentareaid = [Equipment].EquipmentAreaId))
		
		AND ([Inspection].IsHidden is null Or [Inspection].IsHidden = 0)
		
		AND (@customerId = 0 OR @customerId = [Inspection].CustomerId)
		AND (@orderId = 0 OR @orderId = [Inspection].OrderId)
		AND (@typeId = 0 OR @typeId = [Inspection].TypeId)

		AND (@workTypeId = 0 OR @workTypeId = [Inspection].WorkTypeId)
		
		AND (@inspectedBy = 0 OR @inspectedBy = [Inspection].InspectedBy)
		AND (@orderDepartmentIds = '' OR ([Order].DepartmentId IN (SELECT value FROM OPENJSON(@orderDepartmentIds))))
		AND (@status = '' OR ([Inspection].Status IN (SELECT value FROM OPENJSON(@status))))
		-- AND (@withoutOrderOnly = 0 OR (Records.OrderId Is NUll Or Records.OrderId = 0))
		
		AND (@havingOrderFilter = -1 
			OR (@havingOrderFilter = 1 AND [Inspection].OrderId IS NOT NULL AND [Inspection].OrderId > 0)
			OR (@havingOrderFilter = 2 AND ([Inspection].OrderId IS NULL OR [Inspection].OrderId = 0)))

		AND (@nextInspectionDateFrom IS NULL OR [Inspection].NextInspection >= @nextInspectionDateFrom)
		AND (@nextInspectionDateTill IS NULL OR [Inspection].NextInspection <= @nextInspectionDateTill)

		AND (@inspectionDateFrom IS NULL OR [Inspection].Date >= @inspectionDateFrom)
		AND (@inspectionDateTill IS NULL OR [Inspection].Date <= @inspectionDateTill)

		AND (@orderDateFrom IS NULL OR [Order].StartDate >= @orderDateFrom)
		AND (@orderDateTill IS NULL OR [Order].StartDate <= @orderDateTill)

    )  
	Select 
		Results2.*,
		MailSentHistory.SentOn As LastMailSentAt,
		MailSentHistory.SentBy As LastMailSentBy,
		MailSentHistory.MailStatus As LastMailSentStatus,
		MailSentHistory.Smtp2GoMessage As LastMailSentSmtp2GoMessage,
		LastMailSentBy.Initial As LastMailSentByInitial
		from
    (SELECT  
        Id,  
        [Name],
		[Date],
		ControlNumber,
		InspectedBy,
		EquipmentId,
		CustomerId,
		OrderId,
		ContactId,
		LastInspected,
		NextInspection,
		TimeInterval,
		[Status],
		[TypeId],
		CreatedBy,
		ModifiedBy,
		CreatedAt,
		ModifiedAt,
		LastMailSent,
		IsCorrectedInspection,
		Equipment_Name,
		Equipment_Number,
		Equipment_Serial_Number,
		InspectedBy_Name,
		Customer_Name,
		EquipmentFabricate_Name,
		EquipmentModel_Name,
		OrderName,
		OrderNumber,
		OrderStartDate,
		Order_DepartmentName,
		Order_DepartmentId,
		WorkTypeName,
		TypeName,
		count(Id) over() as Total
    FROM Records  
    WHERE 
	(
		[ControlNumber] LIKE '%'+@search+'%'
        OR [Name] LIKE '%'+@search+'%'
        OR Equipment_Name LIKE '%'+@search+'%'
        OR Equipment_Number LIKE '%'+@search+'%'
        OR Equipment_Serial_Number LIKE '%'+@search+'%'
        OR InspectedBy_Name LIKE '%'+@search+'%'
        OR TimeInterval LIKE '%'+@search+'%'
        OR [Status] LIKE '%'+@search+'%'
        OR Customer_Name LIKE '%'+@search+'%'
    ) 
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	
	CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN [Name] END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN [Name] END DESC,
	
	CASE WHEN @sortcolumn = 'date' AND @order = 0 THEN [Date] END ASC,
    CASE WHEN @sortcolumn = 'date' AND @order = 1 THEN [Date] END DESC,
	
	CASE WHEN @sortcolumn = 'controlnumber' AND @order = 0 THEN ControlNumber END ASC,
    CASE WHEN @sortcolumn = 'controlnumber' AND @order = 1 THEN ControlNumber END DESC,
	
	CASE WHEN @sortcolumn = 'lastinspected' AND @order = 0 THEN LastInspected END ASC,
    CASE WHEN @sortcolumn = 'lastinspected' AND @order = 1 THEN LastInspected END DESC,
	CASE WHEN @sortcolumn = 'nextinspection' AND @order = 0 THEN NextInspection END ASC,
    CASE WHEN @sortcolumn = 'nextinspection' AND @order = 1 THEN NextInspection END DESC,

	CASE WHEN @sortcolumn = 'timeinterval' AND @order = 0 THEN TimeInterval END ASC,
    CASE WHEN @sortcolumn = 'timeinterval' AND @order = 1 THEN TimeInterval END DESC,
	CASE WHEN @sortcolumn = 'order_departmentname' AND @order = 0 THEN Order_DepartmentName END ASC,
    CASE WHEN @sortcolumn = 'order_departmentname' AND @order = 1 THEN Order_DepartmentName END DESC,
	CASE WHEN @sortcolumn = 'orderstartdate' AND @order = 0 THEN OrderStartDate END ASC,
    CASE WHEN @sortcolumn = 'orderstartdate' AND @order = 1 THEN OrderStartDate END DESC,

	CASE WHEN @sortcolumn = 'equipment_number' AND @order = 0 THEN Equipment_Number END ASC,
    CASE WHEN @sortcolumn = 'equipment_number' AND @order = 1 THEN Equipment_Number END DESC,
	CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 0 THEN Equipment_Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 1 THEN Equipment_Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'equipment_name' AND @order = 0 THEN Equipment_Name END ASC,
    CASE WHEN @sortcolumn = 'equipment_name' AND @order = 1 THEN Equipment_Name END DESC,
	
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'equipmentfabricate_name' AND @order = 0 THEN EquipmentFabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'equipmentfabricate_name' AND @order = 1 THEN EquipmentFabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'equipmentmodel_name' AND @order = 0 THEN EquipmentModel_Name END ASC,
    CASE WHEN @sortcolumn = 'equipmentmodel_name' AND @order = 1 THEN EquipmentModel_Name END DESC,
	
	CASE WHEN @sortcolumn = 'order_number' AND @order = 0 THEN OrderNumber END ASC,
    CASE WHEN @sortcolumn = 'order_number' AND @order = 1 THEN OrderNumber END DESC,
	CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 0 THEN InspectedBy_Name END ASC,
    CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 1 THEN InspectedBy_Name END DESC,
	
	CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC

    offset @offset rows  
    FETCH NEXT @limit rows only) As Results2

	LEFT JOIN (
			SELECT RecordId, MAX(Id) AS MaxId
			FROM MailSentHistory
			WHERE ModuleId = 20
			GROUP BY RecordId
	) AS LastMailSentActivity ON Results2.Id = LastMailSentActivity.RecordId
	LEFT JOIN MailSentHistory ON LastMailSentActivity.MaxId = MailSentHistory.Id

	LEFT JOIN [User] As LastMailSentBy ON LastMailSentBy.Id = MailSentHistory.SentBy


   -- #27248 - The ordering in the outer query is to ensure that the order of the paginated results remains consistent
   -- even when there are ties in the sorting column. This is achieved by adding a secondary
   
	ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Results2.Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Results2.Id END DESC,
	
	CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Results2.[Name] END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Results2.[Name] END DESC,
	
	CASE WHEN @sortcolumn = 'date' AND @order = 0 THEN [Date] END ASC,
    CASE WHEN @sortcolumn = 'date' AND @order = 1 THEN [Date] END DESC,
	
	CASE WHEN @sortcolumn = 'controlnumber' AND @order = 0 THEN ControlNumber END ASC,
    CASE WHEN @sortcolumn = 'controlnumber' AND @order = 1 THEN ControlNumber END DESC,
	
	CASE WHEN @sortcolumn = 'lastinspected' AND @order = 0 THEN LastInspected END ASC,
    CASE WHEN @sortcolumn = 'lastinspected' AND @order = 1 THEN LastInspected END DESC,
	CASE WHEN @sortcolumn = 'nextinspection' AND @order = 0 THEN NextInspection END ASC,
    CASE WHEN @sortcolumn = 'nextinspection' AND @order = 1 THEN NextInspection END DESC,

	CASE WHEN @sortcolumn = 'timeinterval' AND @order = 0 THEN TimeInterval END ASC,
    CASE WHEN @sortcolumn = 'timeinterval' AND @order = 1 THEN TimeInterval END DESC,
	CASE WHEN @sortcolumn = 'order_departmentname' AND @order = 0 THEN Order_DepartmentName END ASC,
    CASE WHEN @sortcolumn = 'order_departmentname' AND @order = 1 THEN Order_DepartmentName END DESC,
	CASE WHEN @sortcolumn = 'orderstartdate' AND @order = 0 THEN OrderStartDate END ASC,
    CASE WHEN @sortcolumn = 'orderstartdate' AND @order = 1 THEN OrderStartDate END DESC,

	CASE WHEN @sortcolumn = 'equipment_number' AND @order = 0 THEN Equipment_Number END ASC,
    CASE WHEN @sortcolumn = 'equipment_number' AND @order = 1 THEN Equipment_Number END DESC,
	CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 0 THEN Equipment_Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 1 THEN Equipment_Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'equipment_name' AND @order = 0 THEN Equipment_Name END ASC,
    CASE WHEN @sortcolumn = 'equipment_name' AND @order = 1 THEN Equipment_Name END DESC,
	
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'equipmentfabricate_name' AND @order = 0 THEN EquipmentFabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'equipmentfabricate_name' AND @order = 1 THEN EquipmentFabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'equipmentmodel_name' AND @order = 0 THEN EquipmentModel_Name END ASC,
    CASE WHEN @sortcolumn = 'equipmentmodel_name' AND @order = 1 THEN EquipmentModel_Name END DESC,
	
	CASE WHEN @sortcolumn = 'order_number' AND @order = 0 THEN OrderNumber END ASC,
    CASE WHEN @sortcolumn = 'order_number' AND @order = 1 THEN OrderNumber END DESC,
	CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 0 THEN InspectedBy_Name END ASC,
    CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 1 THEN InspectedBy_Name END DESC,
	CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC,

	CASE WHEN @sortcolumn = 'worktypename' AND @order = 0 THEN WorkTypeName END ASC,
    CASE WHEN @sortcolumn = 'worktypename' AND @order = 1 THEN WorkTypeName END DESC


	EXEC sp_recompile P_PaginateInspections

END