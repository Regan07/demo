ALTER PROCEDURE [dbo].[P_PaginateEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @buildingid int,
    @plannedfilter int,
    @serviceagreement bit,
    @zipfrom int,
    @zipto int,
    @followupFrom varchar(50),
    @followupTo varchar(50),
    @districtSearchTerm varchar(255),
    @customer_id int,
    @order_id int,
    @offer_id int,
    @typeId int,
    @ids varchar(MAX),
    @fabricateId int,
    @modelId int,
    @orderEquipmentStatusId int,
    @categoryId int,
    @availableForRental bit,
	@inspectionStatuses NVARCHAR(max),
	@status int,
	@ownStatusIds varchar(max)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
        DROP TABLE #IdsArrayForOrder;

 

    -- Create the temporary table to hold the Ids
    CREATE TABLE #IdsArrayForOrder (id int);
    INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');

 

    --IF @sortOrder NOT IN ('ASC', 'DESC')
    --BEGIN
    --    -- Set a default value for @sortOrder if it contains an invalid value
    --    SET @sortOrder = 'ASC';
    --END

     -- Construct the dynamic SQL query
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

 

    SET NOCOUNT ON;
    -- Insert statements for procedure here
    SET @SqlQuery = N'WITH EquipmentRecords AS
    (
    SELECT
    Equipment.Id,
    Equipment.Number,
    Equipment.Agreement_Number,
    Equipment.Barcode,
    Equipment.Serial_Number,
    Equipment.Refrigerant_Volume,
    Equipment.AvailableForRental,
    Equipment.Install_Date,
    Equipment.Warrenty_Due,
    Equipment.Hours_Per_Visit,
    Equipment.SharePoint_Id,
    Equipment.CategoryId,
    Equipment.SharePoint_Link,
    Equipment.Checklist_Id,
    Equipment.NextService,
    Equipment.LastService,
    Equipment.Machine,
    Equipment.Comment,
    Equipment.Type_Id,
    Equipment.Location,
    Equipment.Info,
    Equipment.IsActive,
    Equipment.IsServiceAgreement,
    Refrigerant.Name as Refrigerant_Name,
    Equipment.Customer_Id,
    Equipment.Building_Id,
	IIF(OrderRentalEquipment.OrderId is null, 0, 1) as RentedOut,
	[Order].Id as RentedOrderId,
	[Order].Number as RentedOrderNumber,
	[Order].Name as RentedOrderName,
	[Order].Your_Reference as RentedOrderYourReference,
	[Order].SharePoint_Id as RentedOrderSharepointId,
	[Order].Responsible_Id as RentedOrderResponsibleId,
	[Order].Participant as RentedOrderParticipant,
	[Order].ProjectLead_Id as RentedOrderProjectLead,
	[Order].Status as RentedOrderStatus,
	OrderCustomer.Name as RentedOrderCustomerName,
	OrderCustomer.Id as RentedOrderCustomerId,
    EquipmentStatusList.Id AS EquipmentStatusId,
    EquipmentStatusList.Name AS EquipmentStatus,
    Building.Zip As Building_Zip,
    Building.City As Building_City,
	IIF(EC.Equipment_Id IS NOT NULL, 1, 0)  AS IsChecklistCreated,
	IIF(Building.Short_Name is not null AND Building.Short_Name != '''', CONCAT(Building.Short_Name, '', '', Building.Address), Building.Address) AS Building_Name,
    Customer.Name AS Customer_Name,
    Customer.Custom_Number AS Customer_Custom_Number,
    Customer.Phone As Customer_Phone,
    Customer.Email As Customer_Email,
    Customer.PostCode As Customer_Zip,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
    EquipmentCategory.Name AS Category_Name,
    EquipmentType.Name AS Type_Name,
    EquipmentOwnStatusList.Name AS Status_Name,
    Equipment.ServiceInterval,
    Equipment.FollowUp,
    Equipment.Year,
    Equipment.Pnr,
	Equipment.RentalPercentage,
	EquipmentLastNote.CreatedOn As LastNoteAddedAt,
    (SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
        WHERE 
        Equipment.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
         --AND
        --(@districtSearchTerm = ''''  OR [CustomerAddress].Address1 LIKE ''%''+@districtSearchTerm+''%'')
        ) As Customer_District_Address,
    -- Last Visit
    Case 
		When sysConfig.InspectionBy = ''inspection_by_order''
			Then 
				Equipment.CalculatedLastVisitDate /* last visit (last completed visit) - will get updated from Trigger */
		When sysConfig.InspectionBy = ''default_inspection''
		Then LastInspection.[Date]  /* implement trigger as we did for order */
		Else (Null)
	END AS Last_Visit,
    -- Next Visit
	Equipment.CalculatedNextVisitDate AS Next_Visit,
    InspectionForStatus.Status As EquipmentInspectionStatus,
	NextInspection.[Date] As ScheduledDate

    FROM Equipment
    LEFT JOIN EquipmentStatusList ON EquipmentStatusList.Id = (CASE WHEN @order_id = 0 THEN 0 ELSE (Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = Equipment.Id) END)
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
    LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
    LEFT JOIN Building ON Equipment.Building_Id = Building.Id
    LEFT JOIN EquipmentCategory ON Equipment.CategoryId = EquipmentCategory.Id
    LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id
    LEFT JOIN EquipmentType ON Equipment.Type_Id = EquipmentType.Id
    LEFT JOIN EquipmentOwnStatusList ON EquipmentOwnStatusList.Id = Equipment.Status_Id
    LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
    LEFT JOIN Inspection as LastInspection ON LastInspection.Id = (
		Select TOP(1) [Inspection].Id FROM [Inspection] WHERE
			([Inspection].Status = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].Status = ''repaired_approved'')
			AND [Inspection].EquipmentId = Equipment.Id
			Order By [Inspection].[Date] DESC
	)
	LEFT JOIN Inspection as NextInspection ON NextInspection.Id = (
		Select TOP(1) [Inspection].Id FROM [Inspection] WHERE ([Inspection].Status = ''not_controlled'')
			AND [Inspection].EquipmentId = Equipment.Id
			Order By [Inspection].[Date] ASC
	)
    LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
        SELECT TOP 1 Id
        FROM Inspection
        Where EquipmentId = Equipment.Id
        ORDER BY
            CASE 
                WHEN Inspection.Status = ''not_approved'' THEN 1
                WHEN Inspection.Status = ''not_controlled'' THEN 2
                ELSE 3
            END,
            CASE 
                WHEN Inspection.Status IN (''repaired_approved'', ''approved'') THEN 0
                ELSE 1
            END,
            Inspection.Date DESC
        )
	LEFT JOIN OrderRentalEquipment ON OrderRentalEquipment.Id = (SELECT TOP(1) OrderRentalEquipment.Id FROM OrderRentalEquipment WHERE OrderRentalEquipment.EquipmentId = Equipment.Id AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE)))
	LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
	LEFT JOIN Customer AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
	LEFT JOIN (SELECT TOP 1 * FROM EquipmentChecklist WHERE Order_Id = @order_id) EC ON Equipment.Id = EC.Equipment_Id
	LEFT JOIN (SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.EquipmentId) AS EquipmentLastNote ON Equipment.Id = EquipmentLastNote.EquipmentId
    WHERE 
    (@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusList.Id)
    AND (@customer_id = 0 OR @customer_id = Equipment.Customer_Id) -- customer filter
	AND (@status = -1 OR (@status = 1 AND Equipment.IsActive = 1) OR (@status = 0 AND (Equipment.IsActive = 0 OR Equipment.IsActive IS NULL)))
    AND (@typeId = 0 OR @typeId = Equipment.Type_Id) -- type filter
    AND (@availableForRental = 0 OR Equipment.AvailableForRental = @availableForRental) -- AvailableForRental
    AND (@fabricateId = 0 OR @fabricateId = Equipment.Fabricate_Id) -- fabricate filter
    AND (@modelId = 0 OR @modelId = Equipment.Model_Id) -- model filter
    AND (@buildingid = 0 OR @buildingid = Equipment.Building_Id) -- building filter
    AND (@categoryId = 0 OR @categoryId = Equipment.CategoryId) -- category filter
    AND (@ownStatusIds = '''' OR (Equipment.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds)))) -- ownstatus filter
    AND (@order_id = 0 OR Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id))
    AND (@offer_id = 0 OR Equipment.Id in (Select OfferEquipment.Equipment_Id FROM OfferEquipment Where OfferEquipment.Offer_Id = @offer_id))
    ),
    Records AS (
        Select
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        EquipmentStatusId,
        EquipmentStatus,
        Hours_Per_Visit,
        Category_Name,
        Building_Name,
        Building_Zip,
        Building_Id,
        Building_City,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
        Comment,
		IsActive,
		Location,
		Info,
        Refrigerant_Name,
        Customer_Id,
        Customer_Name,
		Customer_Custom_Number,
        Customer_Phone,
        Customer_Email,
        Customer_Zip,
        IsServiceAgreement,
        IsChecklistCreated,
        AvailableForRental,
        Pnr,
		RentalPercentage,
        RentedOut,
		RentedOrderId,
		RentedOrderName,
		RentedOrderNumber,
		RentedOrderYourReference,
		RentedOrderSharepointId,
		RentedOrderResponsibleId,
		RentedOrderParticipant,
		RentedOrderProjectLead,
		RentedOrderStatus,
		RentedOrderCustomerName,
		RentedOrderCustomerId,
        Year,
        Type_Id,
        Type_Name,
		Status_Name,
        FollowUp,
		LastNoteAddedAt,
        Customer_District_Address,
        EquipmentInspectionStatus,
        ScheduledDate,
        IIF(Last_Visit IS NULL, LastService, Last_Visit) As Last_Visit,
        IIF(Next_Visit IS NULL, IIF(Last_Visit IS NOT NULL, DATEADD(MONTH, IIF(EquipmentRecords.ServiceInterval IS NULL, 0, EquipmentRecords.ServiceInterval), Last_Visit), NextService), Next_Visit) As Next_Visit,
        IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
                IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
                                AND [Order].StartDate > DATEADD(month, (12 / (select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, ''1950-01-01 00:00:00''), null, Next_Visit)))
        > 0, 0, 1)) AS UnplannedCount,
        IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
        IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
            IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
            )) AS PlannedIn3MonthsCount
        FROM EquipmentRecords
    )

     SELECT *,
	 OE.NumberOfOffers AS OffersCount
	 FROM 
     (
        SELECT *, ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum FROM 
            (SELECT
                Records.Id,
                Number,
                Agreement_Number,
                Barcode,
                Serial_Number,
                Refrigerant_Volume,
                Install_Date,
                Warrenty_Due,
                Hours_Per_Visit,
                Fabricate_Name,
                Model_Name,
                SharePoint_Id,
                SharePoint_Link,
                Checklist_Id,
                Category_Name,
                EquipmentStatusId,
                EquipmentStatus,
                Machine,
                Comment,
				IsActive,
				Location,
				Info,
                Refrigerant_Name,
                Customer_Id,
                Customer_Name,
				Customer_Custom_Number,
                Customer_Phone,
                Customer_Email,
                Customer_Zip,
                Last_Visit,
                Next_Visit,
                UnplannedCount,
                PlannedIn3MonthsCount,
                IsServiceAgreement,
                Building_Name,
                Building_Zip,
                Building_Id,
                Type_Id,
                IsChecklistCreated,
                RentedOut,
				RentedOrderId,
				RentedOrderName,
				RentedOrderNumber,
				RentedOrderYourReference,
				RentedOrderSharepointId,
				RentedOrderResponsibleId,
				RentedOrderParticipant,
				RentedOrderProjectLead,
				RentedOrderStatus,
				RentedOrderCustomerName,
				RentedOrderCustomerId,
                Pnr,
				RentalPercentage,
                Year,
                Type_Name,
				Status_Name,
                Customer_District_Address,
                Building_City,
                FollowUp,
				LastNoteAddedAt,
                AvailableForRental,
                IIF(Next_Visit < CAST(GETDATE() AS DATE), ''overdue'', EquipmentInspectionStatus) AS EquipmentInspectionStatus,
				ScheduledDate
            FROM Records
            WHERE
            ((@fromdate = ''1950-01-01 00:00:00'' AND  @tilldate = ''9999-01-01 00:00:00'') OR (Next_Visit >= CONVERT(DATETIME, @fromdate, 102) AND Next_Visit <= CONVERT(DATETIME, @tilldate, 102)))
            AND ((@followupFrom = ''1950-01-01 00:00:00'' AND @followupTo = ''9999-01-01 00:00:00'') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
            AND ((@zipfrom = 0 AND @zipto = 0) OR
                    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
            AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
            AND (@districtSearchTerm = ''''  OR Customer_District_Address LIKE ''%''+@districtSearchTerm+''%'')
            AND (
                Number LIKE ''%''+@search+''%''
                OR Agreement_Number LIKE ''%''+@search+''%''
                OR Barcode LIKE ''%''+@search+''%''
                OR Serial_Number LIKE ''%''+@search+''%''
                OR Refrigerant_Volume LIKE ''%''+@search+''%''
                OR Warrenty_Due LIKE ''%''+@search+''%''
                OR Hours_Per_Visit LIKE ''%''+@search+''%''
                OR Building_Name LIKE ''%''+@search+''%''
                OR Building_Zip LIKE ''%''+@search+''%''
                OR Pnr LIKE ''%''+@search+''%''
                OR Building_City LIKE ''%''+@search+''%''
                OR Customer_Name LIKE ''%''+@search+''%''
                OR Location LIKE ''%''+@search+''%''
                OR Customer_Email LIKE ''%''+@search+''%''
                OR Customer_Phone LIKE ''%''+@search+''%''
                OR Fabricate_Name LIKE ''%''+@search+''%''
                OR Category_Name LIKE ''%''+@search+''%''
                OR Status_Name LIKE ''%''+@search+''%''
                OR Model_Name LIKE ''%''+@search+''%''
                OR Comment LIKE ''%''+@search+''%''
                OR Machine LIKE ''%''+@search+''%''
                OR Info LIKE ''%''+@search+''%''
                OR Refrigerant_Name LIKE ''%''+@search+''%''
				OR RentedOrderNumber LIKE ''%''+@search+''%''
				OR RentedOrderCustomerName LIKE ''%''+@search+''%''
				OR RentedOrderYourReference LIKE ''%''+@search+''%''
                OR (Records.Id IN (Select EquipmentPart.EquipmentId FROM EquipmentPart WHERE EquipmentPart.SerialNumber LIKE ''%''+@search+''%''))
                )
            AND (
                @plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0
                                      WHEN @plannedfilter = 1 THEN UnplannedCount
                                      WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
                                      END
                )
			AND (@inspectionStatuses = '''' OR (Records.EquipmentInspectionStatus IN (SELECT value FROM OPENJSON(@inspectionStatuses)))) -- inspection status filter
            ) AS EquipmentResultRecords 
     ) AS EquipmentResultRecords2 
	 LEFT JOIN (
			SELECT [Equipment_Id], COUNT([Offer_Id]) AS NumberOfOffers
			FROM [OfferEquipment]
			GROUP BY [Equipment_Id]
		) OE ON EquipmentResultRecords2.[Id] = OE.[Equipment_Id]
	 WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	 '

EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @fromdate varchar(50), @tilldate varchar(50), @buildingid int, @plannedfilter int, @serviceagreement bit, @zipfrom int, @zipto int,
        @followupFrom varchar(50), @followupTo varchar(50), @districtSearchTerm varchar(255), @customer_id int, @order_id int, @offer_id int, @typeId int, @ids varchar(MAX), @fabricateId int, @modelId int, @orderEquipmentStatusId int, @categoryId int,
        @availableForRental bit, @inspectionStatuses NVARCHAR(max), @status int, @ownStatusIds varchar(max)',
        @offset, @limit, @search, @sortcolumn, @sortOrder, @fromdate, @tilldate, @buildingid, @plannedfilter, @serviceagreement, @zipfrom, @zipto,
        @followupFrom, @followupTo, @districtSearchTerm, @customer_id, @order_id, @offer_id, @typeId, @ids, @fabricateId, @modelId, @orderEquipmentStatusId, @categoryId,
        @availableForRental, @inspectionStatuses, @status, @ownStatusIds;

EXEC sp_recompile P_PaginateEquipments

END
Go


-- Paginate Equipments Total
-- Equipment Pagination Total
ALTER   PROCEDURE [dbo].[P_GetEquipmentPaginationTotalCount]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @buildingid int,
    @plannedfilter int,
    @serviceagreement bit,
    @zipfrom int,
    @zipto int,
    @followupFrom varchar(50),
    @followupTo varchar(50),
    @districtSearchTerm varchar(255),
    @customer_id int,
    @order_id int,
    @offer_id int,
    @typeId int,
    @ids varchar(MAX),
    @fabricateId int,
    @modelId int,
    @orderEquipmentStatusId int,
    @categoryId int,
    @availableForRental bit,
	@inspectionStatuses NVARCHAR(max),
	@status int,
	@ownStatusIds varchar(max)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    IF OBJECT_ID('tempdb..#IdsArrayForOrder') IS NOT NULL
        DROP TABLE #IdsArrayForOrder;

    -- Create the temporary table to hold the Ids
    CREATE TABLE #IdsArrayForOrder (id int);
    INSERT INTO #IdsArrayForOrder (id) SELECT value FROM STRING_SPLIT(@ids, ',');


	WITH EquipmentRecords AS
    (
    SELECT
    Equipment.Id,
    Equipment.Number,
    Equipment.Agreement_Number,
    Equipment.Barcode,
    Equipment.Serial_Number,
    Equipment.Refrigerant_Volume,
    Equipment.AvailableForRental,
    Equipment.Install_Date,
    Equipment.Warrenty_Due,
    Equipment.Hours_Per_Visit,
    Equipment.SharePoint_Id,
    Equipment.CategoryId,
    Equipment.SharePoint_Link,
    Equipment.Checklist_Id,
    Equipment.NextService,
    Equipment.LastService,
    Equipment.Machine,
    Equipment.Info,
    Equipment.Comment,
    Equipment.Type_Id,
    Equipment.IsServiceAgreement,
    Refrigerant.Name as Refrigerant_Name,
    Equipment.Customer_Id,
    Equipment.Building_Id,
    CASE WHEN EXISTS (
        SELECT 1
        FROM OrderRentalEquipment
        WHERE OrderRentalEquipment.EquipmentId = Equipment.Id
        AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE))
    ) THEN 1 ELSE 0 END AS RentedOut,
    EquipmentStatusList.Id AS EquipmentStatusId,
    EquipmentStatusList.Name AS EquipmentStatus,
    Building.Zip As Building_Zip,
    Building.City As Building_City,
    CASE WHEN EXISTS(Select 1 FROM [EquipmentChecklist] Where [EquipmentChecklist].Equipment_Id = Equipment.Id AND [EquipmentChecklist].Order_Id = @order_id) THEN 1 ELSE 0 END AS IsChecklistCreated,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
    Customer.Name AS Customer_Name,
    Customer.Phone As Customer_Phone,
    Customer.Email As Customer_Email,
    Customer.PostCode As Customer_Zip,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
    EquipmentCategory.Name AS Category_Name,
    EquipmentType.Name AS Type_Name,
	EquipmentOwnStatusList.Name AS Status_Name,
    Equipment.ServiceInterval,
    Equipment.FollowUp,
    Equipment.Year,
    Equipment.Pnr,
    (SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
        WHERE 
        Equipment.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
         --AND
        --(@districtSearchTerm = ''  OR [CustomerAddress].Address1 LIKE '%'+@districtSearchTerm+'%')
        ) As Customer_District_Address,
    -- Last Visit
    Case 
		When sysConfig.InspectionBy = 'inspection_by_order'
			Then 
				Equipment.CalculatedLastVisitDate /* last visit (last completed visit) - will get updated from Trigger */
		When sysConfig.InspectionBy = 'default_inspection'
		Then LastInspection.[Date]  /* implement trigger as we did for order */
		Else (Null)
	END AS Last_Visit,
    -- Next Visit
    Equipment.CalculatedNextVisitDate AS Next_Visit, /* next visit (first ongoing visit) -  will get updated from Trigger */
    InspectionForStatus.Status As EquipmentInspectionStatus

    FROM Equipment
    LEFT JOIN EquipmentStatusList ON EquipmentStatusList.Id = (CASE WHEN @order_id = 0 THEN 0 ELSE (Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = Equipment.Id) END)
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
    LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
    LEFT JOIN Building ON Equipment.Building_Id = Building.Id
    LEFT JOIN EquipmentCategory ON Equipment.CategoryId = EquipmentCategory.Id
    LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id
    LEFT JOIN EquipmentType ON Equipment.Type_Id = EquipmentType.Id
	LEFT JOIN EquipmentOwnStatusList ON EquipmentOwnStatusList.Id = Equipment.Status_Id
    LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
    LEFT JOIN Inspection as LastInspection ON LastInspection.Id = (
		Select TOP(1) [Inspection].Id FROM [Inspection] WHERE
			([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
			AND [Inspection].EquipmentId = Equipment.Id
			Order By [Inspection].[Date] DESC
	)
    LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
        SELECT TOP 1 Id
        FROM Inspection
        Where EquipmentId = Equipment.Id
        ORDER BY
            CASE 
                WHEN Inspection.Status = 'not_approved' THEN 1
                WHEN Inspection.Status = 'not_controlled' THEN 2
                ELSE 3
            END,
            CASE 
                WHEN Inspection.Status IN ('repaired_approved', 'approved') THEN 0
                ELSE 1
            END,
            Inspection.Date DESC
        )
    WHERE 
    (@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusList.Id)
    AND (@customer_id = 0 OR @customer_id = Equipment.Customer_Id) -- customer filter
	AND (@status = -1 OR (@status = 1 AND Equipment.IsActive = 1) OR (@status = 0 AND (Equipment.IsActive = 0 OR Equipment.IsActive IS NULL)))
    AND (@typeId = 0 OR @typeId = Equipment.Type_Id) -- type filter
    AND (@availableForRental = 0 OR Equipment.AvailableForRental = @availableForRental) -- AvailableForRental
    AND (@fabricateId = 0 OR @fabricateId = Equipment.Fabricate_Id) -- fabricate filter
    AND (@modelId = 0 OR @modelId = Equipment.Model_Id) -- model filter
    AND (@buildingid = 0 OR @buildingid = Equipment.Building_Id) -- building filter
    AND (@categoryId = 0 OR @categoryId = Equipment.CategoryId) -- category filter
	AND (@ownStatusIds = '' OR (Equipment.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds)))) -- ownstatus filter
    AND (@order_id = 0 OR Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id))
    AND (@offer_id = 0 OR Equipment.Id in (Select OfferEquipment.Equipment_Id FROM OfferEquipment Where OfferEquipment.Offer_Id = @offer_id))
    ),
    Records AS (
        Select
        Id,
        Number,
        Agreement_Number,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        EquipmentStatusId,
        EquipmentStatus,
        Hours_Per_Visit,
        Category_Name,
        Building_Name,
        Building_Zip,
        Building_Id,
        Building_City,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
        SharePoint_Link,
        Checklist_Id,
        Machine,
        Comment,
		Info,
        Refrigerant_Name,
        Customer_Id,
        Customer_Name,
        Customer_Phone,
        Customer_Email,
        Customer_Zip,
        IsServiceAgreement,
        IsChecklistCreated,
        AvailableForRental,
        Pnr,
        RentedOut,
        Year,
        Type_Id,
        Type_Name,
		Status_Name,
        FollowUp,
        Customer_District_Address,
        EquipmentInspectionStatus,
        IIF(Last_Visit IS NULL, LastService, Last_Visit) As Last_Visit,
        IIF(Next_Visit IS NULL, IIF(Last_Visit IS NOT NULL, DATEADD(MONTH, IIF(EquipmentRecords.ServiceInterval IS NULL, 0, EquipmentRecords.ServiceInterval), Last_Visit), NextService), Next_Visit) As Next_Visit,
    IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
            IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
                                        AND [Order].StartDate > DATEADD(month, (12 / (select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, '1950-01-01 00:00:00'), null, Next_Visit)))
> 0, 0, 1)) AS UnplannedCount,
    IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
        IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
            IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
            )) AS PlannedIn3MonthsCount
        FROM EquipmentRecords
    )
	SELECT count(*) FROM 
     (
        SELECT * FROM 
            (SELECT
                Records.Id,
                Number,
                Agreement_Number,
                Barcode,
                Serial_Number,
                Refrigerant_Volume,
                Install_Date,
                Warrenty_Due,
                Hours_Per_Visit,
                Fabricate_Name,
                Model_Name,
                SharePoint_Id,
                SharePoint_Link,
                Checklist_Id,
                Category_Name,
                EquipmentStatusId,
                EquipmentStatus,
                Machine,
                Comment,
				Info,
                Refrigerant_Name,
                Customer_Id,
                Customer_Name,
                Customer_Phone,
                Customer_Email,
                Customer_Zip,
                Last_Visit,
                Next_Visit,
                UnplannedCount,
                PlannedIn3MonthsCount,
                IsServiceAgreement,
                Building_Name,
                Building_Zip,
                Building_Id,
                Type_Id,
                IsChecklistCreated,
                RentedOut,
                Pnr,
                Year,
                Type_Name,
				Status_Name,
                Customer_District_Address,
                Building_City,
                FollowUp,
                AvailableForRental,
                IIF(Next_Visit < CAST(GETDATE() AS DATE), 'overdue', EquipmentInspectionStatus) AS EquipmentInspectionStatus
            FROM Records
            WHERE
            ((@fromdate = '1950-01-01 00:00:00' AND  @tilldate = '9999-01-01 00:00:00') OR (Next_Visit >= CONVERT(DATETIME, @fromdate, 102) AND Next_Visit <= CONVERT(DATETIME, @tilldate, 102)))
            AND ((@followupFrom = '1950-01-01 00:00:00' AND @followupTo = '9999-01-01 00:00:00') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
            AND ((@zipfrom = 0 AND @zipto = 0) OR
                    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
            AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
            AND (@districtSearchTerm = ''  OR Customer_District_Address LIKE '%'+@districtSearchTerm+'%')
            AND (
                Number LIKE '%'+@search+'%'
                OR Agreement_Number LIKE '%'+@search+'%'
                OR Barcode LIKE '%'+@search+'%'
                OR Serial_Number LIKE '%'+@search+'%'
                OR Refrigerant_Volume LIKE '%'+@search+'%'
                OR Warrenty_Due LIKE '%'+@search+'%'
                OR Hours_Per_Visit LIKE '%'+@search+'%'
                OR Building_Name LIKE '%'+@search+'%'
                OR Building_Zip LIKE '%'+@search+'%'
                OR Pnr LIKE '%'+@search+'%'
                OR Building_City LIKE '%'+@search+'%'
                OR Customer_Name LIKE '%'+@search+'%'
                OR Customer_Email LIKE '%'+@search+'%'
                OR Customer_Phone LIKE '%'+@search+'%'
                OR Fabricate_Name LIKE '%'+@search+'%'
                OR Category_Name LIKE '%'+@search+'%'
                OR Status_Name LIKE '%'+@search+'%'
                OR Model_Name LIKE '%'+@search+'%'
                OR Comment LIKE '%'+@search+'%'
                OR Info LIKE '%'+@search+'%'
                OR Machine LIKE '%'+@search+'%'
                OR Refrigerant_Name LIKE '%'+@search+'%'
                OR (Records.Id IN (Select EquipmentPart.EquipmentId FROM EquipmentPart WHERE EquipmentPart.SerialNumber LIKE '%'+@search+'%'))
                )
            AND (
                @plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0
                                      WHEN @plannedfilter = 1 THEN UnplannedCount
                                      WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
                                      END
                )
                AND (@inspectionStatuses = '' OR (Records.EquipmentInspectionStatus IN (SELECT value FROM OPENJSON(@inspectionStatuses)))) -- inspection status filter
            ) AS EquipmentResultRecords 
     ) AS EquipmentResultRecords2


EXEC sp_recompile P_GetEquipmentPaginationTotalCount

END
Go