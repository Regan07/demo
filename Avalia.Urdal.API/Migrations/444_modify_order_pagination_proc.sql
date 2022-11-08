ALTER PROCEDURE [dbo].[P_PaginateOrders]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @customerid int,
    @responsibleid  varchar(max),
	@projectleadid int,
    @typeid int,
	@status varchar(MAX),
	@fromdate varchar(50),
    @tilldate varchar(50),
	@zipfrom int,
	@zipto int,
	@ids varchar(MAX)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
	DECLARE @IdsArray AS TABLE (id int);
	Insert into @IdsArray(id) (SELECT * FROM [dbo].SplitString(@ids, ','))

    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
            [Order].Type_Id,
            StartDate,
			CustomerId,
            CP.Name AS CustomerName,
            US.Initial AS ResponsibleName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
            [Order].Responsible_Id,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Description,
			[Order].Project_Id,
			Tasks_Performed,
            OT.Name AS Type,
            OS.Name AS Standard,
            [Order].Status,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			Participant,
			[Order].EndDate,
			[Order].StartAt,
			[Order].EndAt,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = [Order].Id) FOR JSON AUTO
			) AS Buildings,
			(SELECT COUNT(*) FROM TripletexSupplierInvoice WHERE 
				TripletexSupplierInvoice.IsImported = 0 AND (TripletexSupplierInvoice.IsDeleted is null OR TripletexSupplierInvoice.IsDeleted = 0)AND (TripletexSupplierInvoice.OrderId = [Order].Id)) As NewSupplierInvoicesCount,
            IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
             IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
            IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, [Order].Status) AS StatusFilter,
			IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), [Order].StartDate) AS DateFilter
            FROM [Order]
			RIGHT JOIN @IdsArray On ([@IdsArray].id = '') OR [@IdsArray].id = [Order].Id
            LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
            LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
            LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
            LEFT JOIN [dbo].[OrderStandard] OS ON OS.Id = Standard_Id
			WHERE
                [Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                    IIF(@zipfrom > 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip >= @zipfrom AND Building.Zip <= @zipto)),
                    IIF(@zipfrom > 0 AND @zipto = 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipfrom)),
                    IIF(@zipfrom = 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipto)),
                    0)))))

					AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00')
					 OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)))
    )
    SELECT
        Id,
        Number,
        Name,
        Type_Id,
		CustomerId,
        CustomerName,
        ResponsibleName,
		ProjectLead_Name,
		ProjectLead_Id,
        Responsible_Id,
        SharePoint_Id,
		Heading,
        StartDate,
		EndDate,
		StartAt,
		EndAt,
        Type,
        Standard,
        Status,
		Description,
		Buildings,
		Tasks_Performed,
		Participant,
		Participant_Name,
		Status_Name,
        Status_Color,
		Project_Id,
		NewSupplierInvoicesCount,
		count(Id) over() as Total
    FROM Records
    WHERE
    CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
	AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
    AND TypeFilter = @typeid
    AND
        (
        Number LIKE '%'+@search+'%'
        OR Name LIKE '%'+@search+'%'
        OR CustomerName LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
        OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
        OR Type LIKE '%'+@search+'%'
        OR Status_Name LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
        OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
        )
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))) 
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC,
	CASE WHEN @sortcolumn = 'participant_name' AND @order = 0 THEN Participant_Name END ASC,
    CASE WHEN @sortcolumn = 'participant_name' AND @order = 1 THEN Participant_Name END DESC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,
    CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
    CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status_Name END ASC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status_Name END DESC,
    CASE WHEN @sortcolumn = 'standard' AND @order = 0 THEN Standard END ASC,
    CASE WHEN @sortcolumn = 'standard' AND @order = 1 THEN Standard END DESC,
	CASE WHEN @sortcolumn = 'heading' AND @order = 0 THEN Heading END ASC,
    CASE WHEN @sortcolumn = 'heading' AND @order = 1 THEN Heading END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 0 THEN Tasks_Performed END ASC,
    CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 1 THEN Tasks_Performed END DESC,
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END

GO

ALTER PROCEDURE [dbo].[P_PaginateOrdersForPWA]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
    @customerid int,
    @responsibleid varchar(max),
	@projectleadid int,
    @typeid int,
	@status varchar(MAX),
	@fromdate varchar(50),
    @tilldate varchar(50),
	@zipfrom int,
	@zipto int,
	@ids varchar(MAX),
	@user_id int
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
	DECLARE @IdsArray AS TABLE (id int);
	Insert into @IdsArray(id) (SELECT * FROM [dbo].SplitString(@ids, ','))

    SET NOCOUNT ON;
    WITH Records AS
    (
        SELECT
            [Order].Id,
            [Order].Number,
            [Order].Name,
            [Order].Type_Id,
            StartDate,
			CustomerId,
            CP.Name AS CustomerName,
            US.Initial AS ResponsibleName,
			Emp.Name AS ProjectLead_Name,
			[Order].ProjectLead_Id,
            [Order].Responsible_Id,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Description,
			[Order].Project_Id,
			Tasks_Performed,
            OT.Name AS Type,
            [Order].Status,
			OrderStatusList.Name AS Status_Name,
			OrderStatusList.Color AS Status_Color,
			Participant,
			[Order].EndDate,
			[Order].StartAt,
			[Order].EndAt,
			IIF([Order].Status = 1, 2, 
					IIF([Order].Responsible_Id = @user_id, 1, 
							IIF([Order].ProjectLead_Id = @user_id, 1,
								IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)))
							) AS Is_My_Order_Or_UnAssigned,
			(Select [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
						FOR JSON AUTO) AS Participant_Name,
			( Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = [Order].Id) FOR JSON AUTO
			) AS Buildings,
            IIF(@customerid = 0, @customerid, CustomerId) AS CustomerFilter,
            IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			(select TOP(1)* FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
			IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,
            IIF(@typeid = 0, @typeid, Type_Id) AS TypeFilter,
			IIF(@status = '', 0, [Order].Status) AS StatusFilter,
			IIF(@status = '', 0, (select JSON_VALUE (Responsible_Status, '$.state'))) AS Responsible_StatusFilter,
			IIF(@fromdate = '1950-01-01 00:00:00', CONVERT(DATETIME, '1950-01-01 00:00:00'), [Order].StartDate) AS DateFilter,
			IIF(@status = '', 0, (Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Order].Id AND OrderParticipantStatus.UserId = @user_id)) AS Participant_StatusFilter
            FROM [Order]
			RIGHT JOIN @IdsArray On ([@IdsArray].id = '') OR [@IdsArray].id = [Order].Id
            LEFT JOIN [dbo].[Customer] CP ON CP.Id = CustomerId
            LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id
			LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
            LEFT JOIN [dbo].[OrderType] OT ON OT.Id = Type_Id
			LEFT JOIN OrderStatusList ON OrderStatusList.Status = [Order].Status
			WHERE
			(@user_id IN (select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))
				OR [Order].Responsible_Id = @user_id 
				OR [Order].ProjectLead_Id = @user_id)
			AND [Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,	
                    IIF(@zipfrom > 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip >= @zipfrom AND Building.Zip <= @zipto)),
                    IIF(@zipfrom > 0 AND @zipto = 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipfrom)),
                    IIF(@zipfrom = 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipto)),
                    0)))))
					AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00')
					 OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)))
    )
    SELECT
        Id,
        Number,
        Name,
        Type_Id,
		CustomerId,
        CustomerName,
        ResponsibleName,
		ProjectLead_Name,
		ProjectLead_Id,
        Responsible_Id,
        SharePoint_Id,
		Heading,
        StartDate,
		EndDate,
		StartAt,
		EndAt,
        Type,
        Status,
		Status_Name,
        Status_Color,
		Description,
		Buildings,
		Tasks_Performed,
		Participant,
		Participant_Name,
		Project_Id,
		Is_My_Order_Or_UnAssigned,
		count(Id) over() as Total
    FROM Records
    WHERE
    CustomerFilter = @customerid
	AND ProjectLeadFilter = @projectleadid
    AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
    AND TypeFilter = @typeid
    AND
        (
        Number LIKE '%'+@search+'%'
        OR Name LIKE '%'+@search+'%'
        OR CustomerName LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
        OR ResponsibleName LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR ProjectLead_Name LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
        OR Type LIKE '%'+@search+'%'
        OR Status_Name LIKE '%'+@search+'%'
		OR Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
        OR (Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
        )
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))
	AND (Responsible_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))
			OR Participant_StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))
	
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC,
	CASE WHEN @sortcolumn = 'participant_name' AND @order = 0 THEN Participant_Name END ASC,
    CASE WHEN @sortcolumn = 'participant_name' AND @order = 1 THEN Participant_Name END DESC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,
    CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN Type END ASC,
    CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN Type END DESC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status_Name END ASC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status_Name END DESC,
	CASE WHEN @sortcolumn = 'heading' AND @order = 0 THEN Heading END ASC,
    CASE WHEN @sortcolumn = 'heading' AND @order = 1 THEN Heading END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,
	CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 0 THEN Tasks_Performed END ASC,
    CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 1 THEN Tasks_Performed END DESC,
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
END