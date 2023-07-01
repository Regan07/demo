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
    @typeIds varchar(max),
    @projectIds varchar(max),
	@status varchar(MAX),
	@fromdate varchar(50),
    @tilldate varchar(50),
    @equipmentid int,
	@zipfrom int,
	@zipto int,
	@ids varchar(MAX),
	@user_id int,
	@myOrderOnly int,
	@projectaddressid int,
	@unAssignedOrderOnly int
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
			[Order].ProjectLead_Id,
            [Order].Responsible_Id,
            [Order].SharePoint_Id,
			[Order].Heading,
			[Order].Description,
			[Order].Project_Id,
			Tasks_Performed,
            [Order].Status,
			[Order].Standard_Id,
			Participant,
			[Order].EndDate,
			[Order].Your_Reference,
			[Order].InvoiceReference,
			[Order].ProjectAddressId,
			[Order].StartAt,
			[Order].EndAt,
			(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OrderOverview] WHERE Order_Id = [Order].Id) AS Total_Ex_Vat,
			(SELECT ISNULL(SUM(Price), 0) FROM  [OrderOverview] WHERE Order_Id = [Order].Id) AS Total_Incl_Vat,
			(SELECT TOP(1) Equipment_Id From OrderEquipment WHERE (@equipmentid = 0 OR OrderEquipment.Equipment_Id = @equipmentid) AND OrderEquipment.Order_Id = [Order].Id) AS Equipment_Id,
			(Select TOP(1) [User].Initial FROM [User] WHERE [User].Id IN (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')) FOR JSON AUTO) AS Participant_Name,
			-- 1 - My Order
			IIF([Order].Responsible_Id = @user_id, 1, 
					-- IIF([Order].ProjectLead_Id = @user_id, 1,
						IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)
					) AS Is_My_Order,
			-- 2 - unAssigned,
			IIF([Order].Responsible_Id > 0 OR (Select COUNT(*) from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')) > 0, 0, 1) AS Is_UnAssigned_Order,
			(select TOP(1) * FROM SplitString(@responsibleid, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
            IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,
			IIF(@status = '', 0, [Order].Status) AS StatusFilter
            FROM [Order]
			RIGHT JOIN @IdsArray On ([@IdsArray].id = '') OR [@IdsArray].id = [Order].Id
			WHERE
				

                [Order].Id = (Select IIF(@zipfrom = 0 AND @zipto = 0, [Order].Id,
                    IIF(@zipfrom > 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip >= @zipfrom AND Building.Zip <= @zipto)),
                    IIF(@zipfrom > 0 AND @zipto = 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipfrom)),
                    IIF(@zipfrom = 0 AND @zipto > 0, (Select TOP(1) OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Order_Id = [Order].Id AND OrderBuilding.Building_Id
                            IN (Select Building.Id From Building WHERE Building.Zip = @zipto)),
                    0)))))

					AND (PcKasse_Id is null or PcKasse_Id = 0)
					AND (@customerid = 0 OR @customerid = [Order].CustomerId) -- customer filter
					AND (@projectaddressid = 0 OR @projectaddressid = [Order].ProjectAddressId) -- Project Address filter
					AND (@projectleadid = 0 OR @projectleadid = [Order].ProjectLead_Id) -- ProjectLead filter
					AND (@typeIds = '' OR ([Order].Type_Id IN (SELECT value FROM OPENJSON(@typeIds)))) -- type filter
					AND (@projectIds = '' OR ([Order].Project_Id IN (SELECT value FROM OPENJSON(@projectIds)))) -- project filter
					AND ((@fromdate = '1950-01-01 00:00:00' AND @tilldate = '9999-01-01 00:00:00') OR ([Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102))) -- date filter
    )
    SELECT
        Records.Id,
        Records.Number,
        Records.Name,
		CustomerId,
        [Customer].Name AS CustomerName,
		ProjectLead_Id,
		ProjectLead.Name AS ProjectLead_Name,
        Records.Responsible_Id,
        Responsible.Initial AS ResponsibleName,
        Records.SharePoint_Id,
		Heading,
        StartDate,
		EndDate,
		ProjectAddressId,
		StartAt,
		EndAt,
        Records.Type_Id,
        OrderType.Name AS Type,
        [OrderStandard].Name AS Standard,
		Records.Description,
		Tasks_Performed,
		Participant,
		Participant_Name,
		Total_Ex_Vat,
		Total_Incl_Vat,
        Records.Status,
		OrderStatusList.Name AS Status_Name,
		OrderStatusList.Color AS Status_Color,
		Is_My_Order,
		Is_UnAssigned_Order,
		Project_Id,
		InvoiceReference,
		Your_Reference,
		(SELECT CONCAT_WS(', ', IIF (ProjectAddress.Address1 = '', NULL, ProjectAddress.Address1), 
								IIF (ProjectAddress.Address2 = '', NULL, ProjectAddress.Address2), 
								IIF (ProjectAddress.City = '', NULL, ProjectAddress.City),
								IIF (ProjectAddress.PostCode = '', NULL, ProjectAddress.PostCode)
								)) AS ProjectAddress_Info,
		Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
		Equipment.Model_Id AS Equipment_Model_Id,
		Equipment.Serial_Number AS Equipment_Serial_Number,
		Equipment_Id,
		EF.Name As Equipment_Fabricate_Name,
		EM.Name As Equipment_Model_Name,
		(SELECT COUNT(*) FROM TripletexSupplierInvoice WHERE 
				TripletexSupplierInvoice.IsImported = 0 AND (TripletexSupplierInvoice.IsDeleted is null OR TripletexSupplierInvoice.IsDeleted = 0)AND (TripletexSupplierInvoice.OrderId = Records.Id)) As NewSupplierInvoicesCount,
		(Select Building.Address, Building.Short_Name FROM Building Where Building.Id 
				IN (Select OrderBuilding.Building_Id FROM OrderBuilding Where OrderBuilding.Order_Id = Records.Id) FOR JSON AUTO
			) AS Buildings,
		count(Records.Id) over() as Total
    FROM Records
	LEFT JOIN [dbo].Equipment ON Equipment.Id = Equipment_Id
	LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
	LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
	LEFT JOIN [dbo].[User] Responsible ON Responsible.Id = Records.Responsible_Id
	LEFT JOIN [dbo].[User] ProjectLead ON ProjectLead.Id = ProjectLead_Id
    LEFT JOIN [dbo].[OrderType] ON [OrderType].Id = Records.Type_Id
    LEFT JOIN [dbo].[Customer] ON [Customer].Id = CustomerId
	LEFT JOIN OrderStatusList ON OrderStatusList.Status = Records.Status
	LEFT JOIN CustomerAddress ProjectAddress ON ProjectAddress.Id = Records.ProjectAddressId
	LEFT JOIN [dbo].[OrderStandard] ON [OrderStandard].Id = Records.Standard_Id
    WHERE
	(@equipmentid = 0 OR @equipmentid = Equipment_Id) -- equipment filter
	AND (@myOrderOnly = 0 OR Is_My_Order = 1)
	AND (@unAssignedOrderOnly = 0 OR Is_UnAssigned_Order = 1)
	AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))) OR  (ParticipantCount > 0))
    AND
        (
        Records.Number LIKE '%'+@search+'%'
        OR Records.Name LIKE '%'+@search+'%'
        OR [Customer].Name LIKE '%'+@search+'%'
		OR Heading LIKE '%'+@search+'%'
        OR [OrderStandard].Name LIKE '%'+@search+'%'
        OR Responsible.Initial LIKE '%'+@search+'%'
		OR Participant_Name LIKE '%'+@search+'%'
		OR Equipment.Serial_Number LIKE '%'+@search+'%'
		OR EF.Name LIKE '%'+@search+'%'
		OR EM.Name LIKE '%'+@search+'%'
		OR ProjectLead.Name LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'
        OR OrderType.Name LIKE '%'+@search+'%'
        OR Your_Reference LIKE '%'+@search+'%'
        OR InvoiceReference LIKE '%'+@search+'%'
        OR OrderStatusList.Name LIKE '%'+@search+'%'
		OR Records.Description LIKE '%'+@search+'%'
		OR Tasks_Performed LIKE '%'+@search+'%'
        OR (Records.Id IN (Select OrderEquipment.Order_Id from OrderEquipment WHERE OrderEquipment.Equipment_Id IN
                    (Select Equipment.Id from Equipment WHERE Equipment.Number LIKE '%'+@search+'%' OR Equipment.Serial_Number LIKE '%'+@search+'%' OR Equipment.Barcode LIKE '%'+@search+'%')))
        )
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))) 
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Records.Name END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Records.Name END DESC,
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Records.Name END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Records.Name END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Records.Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Records.Number END DESC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN [Customer].Name END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN [Customer].Name END DESC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN Responsible.Initial END ASC,
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN Responsible.Initial END DESC,
	CASE WHEN @sortcolumn = 'participant_name' AND @order = 0 THEN Participant_Name END ASC,
    CASE WHEN @sortcolumn = 'participant_name' AND @order = 1 THEN Participant_Name END DESC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,
    CASE WHEN @sortcolumn = 'type' AND @order = 0 THEN OrderType.Name END ASC,
    CASE WHEN @sortcolumn = 'type' AND @order = 1 THEN OrderType.Name END DESC,
	CASE WHEN @sortcolumn = 'your_reference' AND @order = 0 THEN Your_Reference END ASC,
    CASE WHEN @sortcolumn = 'your_reference' AND @order = 1 THEN Your_Reference END DESC,
	CASE WHEN @sortcolumn = 'invoicereference' AND @order = 0 THEN InvoiceReference END ASC,
    CASE WHEN @sortcolumn = 'invoicereference' AND @order = 1 THEN InvoiceReference END DESC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN OrderStatusList.Name END ASC,
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN OrderStatusList.Name END DESC,
    CASE WHEN @sortcolumn = 'standard' AND @order = 0 THEN [OrderStandard].Name END ASC,
    CASE WHEN @sortcolumn = 'standard' AND @order = 1 THEN [OrderStandard].Name END DESC,
	CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 0 THEN Total_Incl_Vat END ASC,
    CASE WHEN @sortcolumn = 'total_incl_vat' AND @order = 1 THEN Total_Incl_Vat END DESC,
	CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 0 THEN Total_Ex_Vat END ASC,
    CASE WHEN @sortcolumn = 'total_ex_vat' AND @order = 1 THEN Total_Ex_Vat END DESC,
	CASE WHEN @sortcolumn = 'heading' AND @order = 0 THEN Heading END ASC,
    CASE WHEN @sortcolumn = 'heading' AND @order = 1 THEN Heading END DESC,
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Records.Description END ASC,
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Records.Description END DESC,
	CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 0 THEN Tasks_Performed END ASC,
    CASE WHEN @sortcolumn = 'tasks_performed' AND @order = 1 THEN Tasks_Performed END DESC,
	CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 0 THEN Equipment.Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'equipment_serial_number' AND @order = 1 THEN Equipment.Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'equipment_fabricate_name' AND @order = 0 THEN EF.Name END ASC,
    CASE WHEN @sortcolumn = 'equipment_fabricate_name' AND @order = 1 THEN EF.Name END DESC,
	CASE WHEN @sortcolumn = 'equipment_model_name' AND @order = 0 THEN EM.Name END ASC,
    CASE WHEN @sortcolumn = 'equipment_model_name' AND @order = 1 THEN EM.Name END DESC,
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead.Name END ASC,
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead.Name END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateOrders

END