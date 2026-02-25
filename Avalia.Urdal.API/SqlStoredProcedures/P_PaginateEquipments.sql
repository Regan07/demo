-- Paginate equipments with inspection filtering capability
-- Uses P_FilterEquipmentInspectionDetails to pre-filter equipments by inspection criteria
-- and stores filtered equipment IDs in temp table for performance optimization
CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
	@lastVisitFromDate varchar(50),
	@lastVisitToDate varchar(50),
    @fromdate varchar(50),
    @tilldate varchar(50),
    @buildingid int,
    @plannedfilter int,
    @serviceagreement bit,
    @hasnodefaultchecklistonly bit,
    @zipfrom int,
    @zipto int,
    @followupFrom varchar(50),
    @followupTo varchar(50),
    @districtSearchTerm varchar(255),
    @customer_id int,
    @customer_customfieldid int,
    @customer_ids_for_cp varchar(255),--for customer portal
    @order_id int,
    @offer_id int,
    @typeId int,
    @typeIds varchar(MAX),
    @ids varchar(MAX),
    @fabricateId int,
    @fabricateIds varchar(MAX),
    @modelId int,
    @modelIds varchar(MAX),
    @orderEquipmentStatusId int,
    @categoryId int,
    @availableForRental bit,
	@inspectionStatuses NVARCHAR(max),
	@status int,
	@ownStatusIds varchar(max),
    @responsibleIds varchar(max),
	@detailFilterApplied int,
	@inspectionFilterApplied int,
    @latestbookingstatus varchar(MAX),
	@equipmentareaid int,
	@servicecontractid int,
	@customerpriorityid int,
	@number varchar(100),
	@inspectionTypeColumnIdForSort int,
	@inspectionTypeColumnNameForSort varchar(max),
	@citiesfilter varchar(MAX) = '',
	@inspectionFiltersJson NVARCHAR(MAX) = '',
	@detailFiltersJson NVARCHAR(MAX) = '',
	@warrantyDueFrom varchar(50),
    @warrantyDueTo varchar(50),
	@vin varchar(MAX),
	@customtickbox bit
AS
BEGIN
    
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

	-- Step 1: Always create the temp table structure
	IF OBJECT_ID('tempdb..#SortControlTypeDate') IS NOT NULL
		DROP TABLE #SortControlTypeDate;

	CREATE TABLE #SortControlTypeDate (
		Id INT,
		EquipmentId INT,
		[Date] DATETIME
	);

	-- Step 2: Conditionally fill the temp table
	IF @inspectionTypeColumnIdForSort IS NOT NULL AND @inspectionTypeColumnIdForSort > 0
	BEGIN
		INSERT INTO #SortControlTypeDate (Id, EquipmentId, [Date])
		SELECT 
			Id,
			EquipmentId,
			IIF (@inspectionTypeColumnNameForSort = 'lastvisit', CalculatedLastVisitDate, CalculatedNextVisitDate)
		FROM 
			[EquipmentInspectionDetail]
		WHERE 
			[ControlTypeId] = @inspectionTypeColumnIdForSort;
	END

	-- Step 3: Create and populate inspection filter temp table
	IF OBJECT_ID('tempdb..#InspectionFilteredEquipmentIds') IS NOT NULL
		DROP TABLE #InspectionFilteredEquipmentIds;

	CREATE TABLE #InspectionFilteredEquipmentIds (
		EquipmentId INT
	);

	-- Step 4: Conditionally fill the inspection filter temp table with inline filtering logic
	IF @inspectionFilterApplied = 1 AND @inspectionFiltersJson IS NOT NULL AND @inspectionFiltersJson != '' AND ISJSON(@inspectionFiltersJson) = 1
	BEGIN
		-- Create temp table to store filter criteria
		CREATE TABLE #FilterCriteria (
			InspectionControlTypeId INT,
			NextVisitFrom NVARCHAR(50),
			NextVisitTo NVARCHAR(50),
			LastVisitFrom NVARCHAR(50),
			LastVisitTo NVARCHAR(50),
			InspectionStatus NVARCHAR(MAX)
		);

		-- Parse JSON filters and insert into temp table
		INSERT INTO #FilterCriteria (InspectionControlTypeId, NextVisitFrom, NextVisitTo, LastVisitFrom, LastVisitTo, InspectionStatus)
		SELECT 
			InspectionControlTypeId,
			NextVisitFrom,
			NextVisitTo,
			LastVisitFrom,
			LastVisitTo,
			InspectionStatus
		FROM OPENJSON(@inspectionFiltersJson)
		WITH (
			InspectionControlTypeId INT '$.InspectionControlTypeId',
			NextVisitFrom NVARCHAR(50) '$.NextVisitFrom',
			NextVisitTo NVARCHAR(50) '$.NextVisitTo',
			LastVisitFrom NVARCHAR(50) '$.LastVisitFrom',
			LastVisitTo NVARCHAR(50) '$.LastVisitTo',
			InspectionStatus NVARCHAR(MAX) '$.InspectionStatus'
		);

		-- Main query with layered CTEs for cleaner logic
		WITH PreAggregatedInspection AS (
			SELECT 
				EquipmentId,
				TypeId,
				Id AS LatestInspectionId,
				Status,
				ROW_NUMBER() OVER (
					PARTITION BY EquipmentId, TypeId 
					ORDER BY Date DESC
				) AS RowNum
			FROM Inspection
		),
		-- First layer: Calculate all date logic once
		InspectionDetailsWithDates AS (
			SELECT 
				EID.EquipmentId,
				EID.ControlTypeId,
				EID.CalculatedLastVisitDate,
				-- Calculate Next Visit Date once
				COALESCE(
					EID.CalculatedNextVisitDate,
					CASE 
						WHEN EID.CalculatedLastVisitDate IS NOT NULL THEN
							CASE 
								WHEN InspectionControlType.SetDueDateToEndOfMonth = 1 THEN 
									EOMONTH(DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate))
								ELSE 
									DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate)
							END
						ELSE NULL
					END
				) AS CalculatedNextVisitDate,
				-- Calculate Status once
				CASE 
					WHEN COALESCE(EID.CalculatedNextVisitDate, GETDATE()) < CAST(GETDATE() AS DATE) THEN 'overdue'
					ELSE IFS.Status
				END AS Status
			FROM EquipmentInspectionDetail AS EID
			LEFT JOIN InspectionControlType 
				ON InspectionControlType.Id = EID.ControlTypeId
			LEFT JOIN PreAggregatedInspection AS IFS 
				ON IFS.EquipmentId = EID.EquipmentId
				AND IFS.TypeId = EID.ControlTypeId
				AND IFS.RowNum = 1 -- Only take the latest inspection
		),
		-- Second layer: Apply filters using simple comparisons
		FilteredInspectionDetails AS (
			SELECT DISTINCT IDWD.EquipmentId
			FROM InspectionDetailsWithDates AS IDWD
			INNER JOIN #FilterCriteria fc ON IDWD.ControlTypeId = fc.InspectionControlTypeId
			WHERE 1 = 1
				-- Next visit date filter (simple comparison)
				AND (
					(fc.NextVisitFrom = '1950-01-01' AND fc.NextVisitTo = '9999-01-01') -- No date filter applied
					OR (
						IDWD.CalculatedNextVisitDate IS NOT NULL
						AND IDWD.CalculatedNextVisitDate >= CAST(fc.NextVisitFrom AS DATE)
						AND IDWD.CalculatedNextVisitDate <= CAST(fc.NextVisitTo AS DATE)
					)
				)
				-- Last visit date filter (simple comparison)
				AND (
					(fc.LastVisitFrom = '1950-01-01' AND fc.LastVisitTo = '9999-01-01') -- No date filter applied
					OR (
						IDWD.CalculatedLastVisitDate IS NOT NULL
						AND IDWD.CalculatedLastVisitDate >= CAST(fc.LastVisitFrom AS DATE)
						AND IDWD.CalculatedLastVisitDate <= CAST(fc.LastVisitTo AS DATE)
					)
				)
				-- Status filter using OPENJSON
				AND (
					fc.InspectionStatus = '[]' -- No status filter applied
					OR (
						IDWD.Status IS NOT NULL 
						AND IDWD.Status IN (SELECT value FROM OPENJSON(fc.InspectionStatus))
					)
				)
		)
		INSERT INTO #InspectionFilteredEquipmentIds (EquipmentId)
		SELECT EquipmentId
		FROM FilteredInspectionDetails;

		-- Clean up filter criteria temp table
		DROP TABLE #FilterCriteria;
	END

	-- Step 5: Create and populate detail filter temp table
	IF OBJECT_ID('tempdb..#DetailFilteredEquipmentIds') IS NOT NULL
		DROP TABLE #DetailFilteredEquipmentIds;

	CREATE TABLE #DetailFilteredEquipmentIds (
		EquipmentId INT
	);

	-- Step 6: Conditionally fill the detail filter temp table with inline filtering logic
	IF @detailFilterApplied = 1 AND @detailFiltersJson IS NOT NULL AND @detailFiltersJson != '' AND ISJSON(@detailFiltersJson) = 1
	BEGIN
		-- Create temp table to store detail filter criteria
		CREATE TABLE #DetailFilterCriteria (
			EquipmentDetailId INT,
			EquipmentDetailText NVARCHAR(MAX),
			EquipmentDetailOptionValues NVARCHAR(MAX),
			EquipmentDetailNumericValueFrom DECIMAL(18, 2) NULL,
			EquipmentDetailNumericValueTill DECIMAL(18, 2) NULL
		);

		-- Parse JSON detail filters and insert into temp table
		INSERT INTO #DetailFilterCriteria (EquipmentDetailId, EquipmentDetailText, EquipmentDetailOptionValues, EquipmentDetailNumericValueFrom, EquipmentDetailNumericValueTill)
		SELECT 
			EquipmentDetailId,
			EquipmentDetailText,
			EquipmentDetailOptionValues,
			EquipmentDetailNumericValueFrom,
			EquipmentDetailNumericValueTill
		FROM OPENJSON(@detailFiltersJson)
		WITH (
			EquipmentDetailId INT '$.EquipmentDetailId',
			EquipmentDetailText NVARCHAR(MAX) '$.EquipmentDetailText',
			EquipmentDetailOptionValues NVARCHAR(MAX) '$.EquipmentDetailOptionValues',
			EquipmentDetailNumericValueFrom DECIMAL(18, 2) '$.EquipmentDetailNumericValueFrom',
			EquipmentDetailNumericValueTill DECIMAL(18, 2) '$.EquipmentDetailNumericValueTill'
		);

		-- Main query for detail filtering
		WITH DetailFilterResults AS (
			SELECT 
				epd.EquipmentId,
				epd.EquipmentDetailId,
				ed.InputType,
				epd.Text AS EquipmentDetailText,
				epd.NumericValue AS EquipmentDetailNumericValue,
				epd.OptionValue AS EquipmentDetailOptionValue,
				CASE 
					WHEN EXISTS (
						SELECT 1
						FROM #DetailFilterCriteria f
						WHERE f.EquipmentDetailId = epd.EquipmentDetailId 
							AND (
								(ed.InputType = 'text' AND epd.Text LIKE '%' + f.EquipmentDetailText + '%')
								OR (ed.InputType = 'number' AND 
									(
										(f.EquipmentDetailNumericValueFrom != 0 AND f.EquipmentDetailNumericValueTill != 0 AND epd.NumericValue >= f.EquipmentDetailNumericValueFrom AND epd.NumericValue <= f.EquipmentDetailNumericValueTill)
										OR (f.EquipmentDetailNumericValueFrom != 0 AND f.EquipmentDetailNumericValueTill = 0 AND epd.NumericValue >= f.EquipmentDetailNumericValueFrom)
										OR (f.EquipmentDetailNumericValueFrom = 0 AND f.EquipmentDetailNumericValueTill != 0 AND epd.NumericValue <= f.EquipmentDetailNumericValueTill)
									)
								)
								OR (ed.InputType = 'select' AND epd.OptionValue IN (SELECT value FROM OPENJSON(f.EquipmentDetailOptionValues)))
							)
					) THEN 1 
					ELSE 0 
				END AS IsFilterSucceed
			FROM EquipmentDetailType epd
			LEFT JOIN EquipmentDetail ed ON epd.EquipmentDetailId = ed.Id
			WHERE EXISTS (SELECT 1 FROM #DetailFilterCriteria f WHERE f.EquipmentDetailId = epd.EquipmentDetailId)
		),
		GroupedDetailResults AS (
			SELECT 
				EquipmentId,
				COUNT(DISTINCT EquipmentDetailId) AS TotalDetailFilters,
				SUM(IsFilterSucceed) AS SucceededFilters
			FROM DetailFilterResults
			GROUP BY EquipmentId
		),
		RequiredDetailFilters AS (
			SELECT COUNT(DISTINCT EquipmentDetailId) AS RequiredFilters
			FROM #DetailFilterCriteria
		)
		INSERT INTO #DetailFilteredEquipmentIds (EquipmentId)
		SELECT gdr.EquipmentId
		FROM GroupedDetailResults gdr
		CROSS JOIN RequiredDetailFilters rdf
		WHERE gdr.SucceededFilters = rdf.RequiredFilters; -- All detail filters must succeed

		-- Clean up detail filter criteria temp table
		DROP TABLE #DetailFilterCriteria;
	END

    SET NOCOUNT ON;
    -- Insert statements for procedure here
    SET @SqlQuery = N'WITH EquipmentRecords AS
    (
    SELECT
		EquipmentPaginationView.EquipmentId As Id,
		EquipmentPaginationView.EquipmentId As EquipmentId,
		
        EquipmentPaginationView.Number,
		EquipmentPaginationView.Agreement_Number,
		EquipmentPaginationView.CustomerReferenceNumber,
		EquipmentPaginationView.Barcode,
		EquipmentPaginationView.Serial_Number,
		EquipmentPaginationView.Refrigerant_Volume,
		EquipmentPaginationView.AvailableForRental,

		EquipmentPaginationView.Install_Date,
		EquipmentPaginationView.Warrenty_Due,
		EquipmentPaginationView.Hours_Per_Visit,
		EquipmentPaginationView.SharePoint_Id,
		EquipmentPaginationView.CategoryId,
		
		EquipmentPaginationView.Checklist_Id,
		EquipmentPaginationView.NextService,
		EquipmentPaginationView.LastService,
		EquipmentPaginationView.Machine,
		EquipmentPaginationView.Comment,

		EquipmentPaginationView.Type_Id,
		EquipmentPaginationView.Location,
		EquipmentPaginationView.Info,
		EquipmentPaginationView.IsActive,

		EquipmentPaginationView.Unit_Placement,
		EquipmentPaginationView.Swl,
		EquipmentPaginationView.Vin,
		EquipmentPaginationView.CustomTickbox,
		EquipmentPaginationView.Model_Details,

		EquipmentPaginationView.HourMeter,
		EquipmentPaginationView.Daily_Checklist_Id,
		EquipmentPaginationView.DeactivateNotification,

		EquipmentPaginationView.IsServiceAgreement,
		EquipmentPaginationView.AirVolume_Supply,
		EquipmentPaginationView.AirVolume_Deduction,

        EquipmentPaginationView.ServiceInterval,
		EquipmentPaginationView.FollowUp,
		EquipmentPaginationView.Year,
		EquipmentPaginationView.Pnr,
		EquipmentPaginationView.RentalPercentage,
	    EquipmentPaginationView.AnsweredMessage,

        EquipmentPaginationView.CalculatedNextVisitDate AS Next_Visit, -- Equipment.CalculatedNextVisitDate AS Next_Visit,
        EquipmentPaginationView.Responsible_Id, -- Equipment.Responsible_Id,

		EquipmentPaginationView.Customer_Id,
		EquipmentPaginationView.Building_Id,
		
        EquipmentPaginationView.Customer_Name, -- Customer.Name AS Customer_Name,
		EquipmentPaginationView.Customer_Custom_Number, -- Customer.Custom_Number AS Customer_Custom_Number,
		EquipmentPaginationView.Customer_Phone, -- Customer.Phone As Customer_Phone,
		EquipmentPaginationView.Customer_Email, -- Customer.Email As Customer_Email,
		EquipmentPaginationView.Customer_Zip, -- Customer.PostCode As Customer_Zip,
		EquipmentPaginationView.CustomerPriorityId,
		EquipmentPaginationView.CustomerPriorityName,

		EquipmentPaginationView.InspectionDate,

        EquipmentPaginationView.Fabricate_Id,
        EquipmentPaginationView.Fabricate_Name,
		EquipmentPaginationView.Model_Id,
		EquipmentPaginationView.Model_Name,
		EquipmentPaginationView.Category_Name,
		EquipmentPaginationView.Type_Name,
		EquipmentPaginationView.Status_Name,
		EquipmentPaginationView.EquipmentOwnStatus_Color,

        EquipmentPaginationView.Building_Name, -- IIF(Building.Short_Name is not null AND Building.Short_Name != '''', CONCAT(Building.Short_Name, '', '', Building.Address), Building.Address) AS Building_Name,
		EquipmentPaginationView.Building_Zip, -- Building.Zip As Building_Zip,
		EquipmentPaginationView.Building_City, -- Building.City As Building_City,
        
		EquipmentPaginationView.Responsible_Name, -- Responsible.Name As Responsible_Name,

		EquipmentPaginationView.EquipmentAreaId,
		EquipmentPaginationView.EquipmentAreaName,

		Refrigerant.Name as Refrigerant_Name,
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

		#SortControlTypeDate.[Date] as controltype_sort_date,

		EquipmentStatusList.Id AS EquipmentStatusId,
		EquipmentStatusList.Name AS EquipmentStatus,
		-- IIF(EC.Equipment_Id IS NOT NULL, 1, 0)  AS IsChecklistCreated,
		
		EquipmentLastNote.CreatedOn As LastNoteAddedAt,
		
        (SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
			WHERE 
			EquipmentPaginationView.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
			 --AND
			--(@districtSearchTerm = ''''  OR [CustomerAddress].Address1 LIKE ''%''+@districtSearchTerm+''%'')
			) As Customer_District_Address,
        Booking.Id As BookingId,
	    LastCustomerBooking.Id As CustomerBookingId,
	    IIF(Booking.Id is not null and LastCustomerBooking.Id is not null, (
		    Case
			    When LastCustomerBooking.Accepted is null Then 1
			    When LastCustomerBooking.Accepted = 1 Then 2
			    When LastCustomerBooking.Accepted = 0 Then 3
				When LastCustomerBooking.Accepted = 2 Then 4
		    End
	    ), 0) As LatestBookingStatus,
		(SELECT STRING_AGG(ServiceContract.Id, '','')
		FROM ServiceContract
		LEFT JOIN EquipmentServiceContract ON EquipmentServiceContract.ServiceContractId = ServiceContract.Id
		WHERE EquipmentServiceContract.EquipmentId = EquipmentPaginationView.EquipmentId) As ServiceContractIds,
		[LatestOpenOrder].Id As LatestOpenOrderId,
		[LatestOpenOrder].Number as LatestOpenOrderNumber,
		[LatestOpenOrder].Name as LatestOpenOrderName

    FROM EquipmentPaginationView
    LEFT JOIN #SortControlTypeDate ON #SortControlTypeDate.EquipmentId = EquipmentPaginationView.EquipmentId
	LEFT JOIN EquipmentStatusList ON EquipmentStatusList.Id = (CASE WHEN @order_id = 0 THEN 0 ELSE (Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = EquipmentPaginationView.EquipmentId) END)
    LEFT JOIN Refrigerant ON Refrigerant.Id = (
		Select TOP(1) EquipmentRefrigerantDetail.Refrigerant_Id FROM EquipmentRefrigerantDetail WHERE
			EquipmentRefrigerantDetail.EquipmentId = EquipmentPaginationView.EquipmentId)
    LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
	    Select TOP(1) [CustomerBooking].Id 
	    FROM [CustomerBooking]
	    JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
	    WHERE [CustomerBooking].RecordId = EquipmentPaginationView.EquipmentId
		    AND [Booking].ModuleId = 3 -- 3 = Equipment
		    AND [Booking].BookingStatus = 1 -- 1 = Open
		    AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
	    ORDER BY [CustomerBooking].Id DESC
    )
    LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
	LEFT JOIN EquipmentServiceContract ON EquipmentServiceContract.EquipmentId = EquipmentPaginationView.EquipmentId
	LEFT JOIN ServiceContract ON ServiceContract.Id = EquipmentServiceContract.ServiceContractId
	LEFT JOIN OrderRentalEquipment ON OrderRentalEquipment.Id = (SELECT TOP(1) OrderRentalEquipment.Id FROM OrderRentalEquipment WHERE OrderRentalEquipment.EquipmentId = EquipmentPaginationView.EquipmentId AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE)))
	LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
	LEFT JOIN [Customer] ON [Customer].Id = EquipmentPaginationView.Customer_Id -- its added only for customfiedlId
	LEFT JOIN Customer AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
	--LEFT JOIN (SELECT TOP 1 * FROM EquipmentChecklist WHERE Order_Id = @order_id) EC ON EquipmentPaginationView.EquipmentId = EC.Equipment_Id
	LEFT JOIN (SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.EquipmentId) AS EquipmentLastNote ON EquipmentPaginationView.EquipmentId = EquipmentLastNote.EquipmentId
	LEFT JOIN [Order] AS LatestOpenOrder ON [LatestOpenOrder].Id = (
		SELECT TOP(1) [Order].Id
		FROM [Order]
		JOIN [OrderEquipment] ON [OrderEquipment].Order_Id = [Order].Id
		JOIN [OrderStatusList] ON [OrderStatusList].Id = [Order].Status
		WHERE [OrderEquipment].Equipment_Id = EquipmentPaginationView.EquipmentId
			AND ([OrderStatusList].IsClosed != 1 OR [OrderStatusList].IsClosed IS NULL)
			AND ([OrderStatusList].IsCancelled != 1 OR [OrderStatusList].IsCancelled IS NULL)
		ORDER BY [Order].Created_On DESC
	)
    WHERE 
		(@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusList.Id)
		AND (@customer_id = 0 OR @customer_id = EquipmentPaginationView.Customer_Id) -- customer filter
		AND (@citiesfilter = '''' OR (Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
		
		AND (@equipmentareaid = 0 OR @equipmentareaid = EquipmentPaginationView.EquipmentAreaId) -- Area filter
		AND (@customerpriorityid = 0 OR @customerpriorityid = EquipmentPaginationView.CustomerPriorityId) -- CustomerPriority filter
		AND (@servicecontractid = 0 OR @servicecontractid = ServiceContract.Id) -- service contract filter
		AND (@customer_customfieldid = 0 OR @customer_customfieldid = Customer.CustomFieldId) -- customer custom field filter

		AND (@customtickbox = 0 OR @customtickbox = EquipmentPaginationView.CustomTickbox)
        
		AND (@responsibleIds = '''' OR (EquipmentPaginationView.Responsible_Id in (SELECT value FROM OPENJSON(@responsibleIds))))
        AND (@customer_ids_for_cp = '''' OR (EquipmentPaginationView.Customer_Id in (SELECT value FROM OPENJSON(@customer_ids_for_cp))))  -- customer filter (multiple)
		AND (@status = -1 OR (@status = 1 AND EquipmentPaginationView.IsActive = 1) OR (@status = 0 AND (EquipmentPaginationView.IsActive = 0 OR EquipmentPaginationView.IsActive IS NULL)))
		AND (@typeId = 0 OR @typeId = EquipmentPaginationView.Type_Id) -- type filter
        
		AND (@typeIds = '''' OR (EquipmentPaginationView.Type_Id in (SELECT value FROM OPENJSON(@typeIds))))  -- type filter (multiple)
		AND (@availableForRental = 0 OR EquipmentPaginationView.AvailableForRental = @availableForRental) -- AvailableForRental
		AND (@fabricateId = 0 OR @fabricateId = EquipmentPaginationView.Fabricate_Id) -- fabricate filter
        AND (@fabricateIds = '''' OR (EquipmentPaginationView.Fabricate_Id in (SELECT value FROM OPENJSON(@fabricateIds))))  -- fabricate filter (multiple)
		
		AND (@modelId = 0 OR @modelId = EquipmentPaginationView.Model_Id) -- model filter
        AND (@modelIds = '''' OR (EquipmentPaginationView.Model_Id in (SELECT value FROM OPENJSON(@modelIds))))  -- model filter (multiple)
		AND (@buildingid = 0 OR @buildingid = EquipmentPaginationView.Building_Id) -- building filter
		AND (@categoryId = 0 OR @categoryId = EquipmentPaginationView.CategoryId) -- category filter
		
		-- Original ids filter for backward compatibility when detail filter is not applied
		AND (@ids = ''''  OR EquipmentPaginationView.EquipmentId in (SELECT value FROM OPENJSON(@ids)))
		
		-- Detail filter integration
		AND (@detailFilterApplied = 0 OR (@detailFilterApplied = 1 AND EquipmentPaginationView.EquipmentId IN (SELECT EquipmentId FROM #DetailFilteredEquipmentIds)))
		
		-- Inspection filter integration  
		AND ((@inspectionFilterApplied = 0) OR (@inspectionFilterApplied = 1 AND EquipmentPaginationView.EquipmentId IN (SELECT EquipmentId FROM #InspectionFilteredEquipmentIds)))
		
		AND (@ownStatusIds = '''' OR (EquipmentPaginationView.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds)))) -- ownstatus filter
		AND (@order_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id))
		AND (@offer_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OfferEquipment.Equipment_Id FROM OfferEquipment Where OfferEquipment.Offer_Id = @offer_id))
    ),
    Records AS (
        Select Distinct
        Id,
        Number,
        Agreement_Number,
		CustomerReferenceNumber,
        Barcode,
        Serial_Number,
        Refrigerant_Volume,
        Install_Date,
        Warrenty_Due,
        EquipmentStatusId,
        EquipmentStatus,
        Hours_Per_Visit,
		CategoryId,
        Category_Name,
        Building_Name,
        Building_Zip,
        Building_Id,
        Building_City,
		Fabricate_Id,
        Fabricate_Name,
		Model_Id,
        Model_Name,
        SharePoint_Id,
        Checklist_Id,
        Machine,
        Comment,
		IsActive,
		Unit_Placement,
		Location,
		Info,
        Refrigerant_Name,
        Customer_Id,
        Customer_Name,
		Customer_Custom_Number,
        Customer_Phone,
        Customer_Email,
        Customer_Zip,
		CustomerPriorityId,
		CustomerPriorityName,

		InspectionDate,
        IsServiceAgreement,
		Swl,
		Vin,
		CustomTickbox,
		Model_Details,
		HourMeter,
		Daily_Checklist_Id,
		DeactivateNotification,
        -- IsChecklistCreated,
        AvailableForRental,
        Pnr,
        AnsweredMessage,
        AirVolume_Supply,
		AirVolume_Deduction,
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
		EquipmentOwnStatus_Color,
        FollowUp,
		LastNoteAddedAt,
        Customer_District_Address,
        Responsible_Id,
		Responsible_Name,
		EquipmentAreaName,
		EquipmentAreaId,

		controltype_sort_date,

        0 AS PlannedIn3MonthsCount,
        BookingId,
        CustomerBookingId,
        LatestBookingStatus,
		ServiceContractIds,
		LatestOpenOrderId,
		LatestOpenOrderNumber,
		LatestOpenOrderName


        FROM EquipmentRecords
    )

     SELECT 
     EquipmentResultRecords2.*,
	 IIF(@order_id = 0, 0, IIF (EXISTS(SELECT TOP 1 Id FROM EquipmentChecklist WHERE Order_Id = @order_id AND Equipment_Id = EquipmentResultRecords2.Id), 1, 0)) As IsChecklistCreated,
     smsSentTrack.DateOn As LastSmsSent,
	 MailSentHistory.SentOn As LastMailSent,
	 OE.NumberOfOffers AS OffersCount,
     (
		SELECT 
			ed.Id AS EquipmentDetailId,
			ed.Name AS EquipmentDetailName,
			epdt.Text AS EquipmentDetailText,
			epdt.NumericValue AS EquipmentDetailNumericValue,
			epdt.OptionValue AS EquipmentDetailOptionValue
		FROM 
			EquipmentDetailType epdt
		JOIN 
			EquipmentDetail ed ON epdt.EquipmentDetailId = ed.Id
		WHERE 
			epdt.EquipmentId = EquipmentResultRecords2.Id
		FOR JSON PATH
	) AS EquipmentDetail,
    (
		SELECT 
			it.Id AS InspectionTypeId,
			it.Name AS InspectionTypeName,
			IIF(eit.CalculatedNextVisitDate < CAST(GETDATE() AS DATE), ''overdue'', InspectionForStatus.Status) AS Status,
			eit.CalculatedLastVisitDate,
			IIF(eit.CalculatedNextVisitDate IS NULL AND eit.CalculatedLastVisitDate IS NOT NULL, 
					IIF(it.SetDueDateToEndOfMonth = 1, EOMONTH(DATEADD(MONTH, IIF(eit.ServiceInterval IS NULL, 0, eit.ServiceInterval), eit.CalculatedLastVisitDate)), DATEADD(MONTH, IIF(eit.ServiceInterval IS NULL, 0, eit.ServiceInterval), eit.CalculatedLastVisitDate)), 
					eit.CalculatedNextVisitDate) 
							As CalculatedNextVisitDate
        
		FROM 
			EquipmentInspectionDetail eit
		LEFT JOIN InspectionControlType it ON eit.[ControlTypeId] = it.Id
        LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
			SELECT TOP 1 Id
			FROM Inspection
			Where EquipmentId = eit.EquipmentId
			AND eit.ControlTypeId = Inspection.TypeId
			ORDER BY
				Inspection.Date DESC
			)
		WHERE 
			eit.[EquipmentId] = EquipmentResultRecords2.Id
		FOR JSON PATH
	) AS InspectionTypes
	 FROM 
     (
        SELECT *, 
		ROW_NUMBER() OVER (ORDER BY '+ QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum
		
		FROM 
            (SELECT
                Records.Id,
                Number,
                Agreement_Number,
				CustomerReferenceNumber,
                Barcode,
                Serial_Number,
                Refrigerant_Volume,
                Install_Date,
                Warrenty_Due,
                Hours_Per_Visit,
				Fabricate_Id,
                Fabricate_Name,
				Model_Id,
                Model_Name,
                SharePoint_Id,
                Checklist_Id,
				CategoryId,
                Category_Name,
                EquipmentStatusId,
                EquipmentStatus,
                Machine,
                Comment,
				IsActive,
				Unit_Placement,
				Location,
				Info,
                Refrigerant_Name,
                Customer_Id,
                Customer_Name,
				Customer_Custom_Number,
                Customer_Phone,
                Customer_Email,
                Customer_Zip,
				CustomerPriorityId,
				CustomerPriorityName,

				InspectionDate,
				Swl,
				Vin,
				CustomTickbox,
				Model_Details,
				HourMeter,
				Daily_Checklist_Id,
				DeactivateNotification,
                IsServiceAgreement,
                Building_Name,
                Building_Zip,
                Building_Id,
                Type_Id,
                AirVolume_Supply,
		        AirVolume_Deduction,
                -- IsChecklistCreated,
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
                AnsweredMessage,
				RentalPercentage,
                Year,
                Type_Name,
				Status_Name,
				EquipmentOwnStatus_Color,
                Customer_District_Address,
                Building_City,
                FollowUp,
				LastNoteAddedAt,
                AvailableForRental,
                Responsible_Name,
				EquipmentAreaName,
				EquipmentAreaId,
                BookingId,
				controltype_sort_date,
                CustomerBookingId,
                LatestBookingStatus,
				ServiceContractIds,
				LatestOpenOrderId,
				LatestOpenOrderNumber,
				LatestOpenOrderName
            FROM Records
            WHERE
            ((@followupFrom = ''1950-01-01 00:00:00'' AND @followupTo = ''9999-01-01 00:00:00'') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
			AND ((@warrantyDueFrom = ''1950-01-01 00:00:00'' AND @warrantyDueTo = ''9999-01-01 00:00:00'') OR (Warrenty_Due >= CONVERT(DATETIME, @warrantyDueFrom, 102) AND Warrenty_Due <= CONVERT(DATETIME, @warrantyDueTo, 102)))
            AND ((@zipfrom = 0 AND @zipto = 0) OR
                    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
            AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
            AND (@hasnodefaultchecklistonly = 0 OR (@hasnodefaultchecklistonly = 1 AND (Records.Checklist_Id is null Or Records.Checklist_Id = 0)))
            AND (@districtSearchTerm = ''''  OR Customer_District_Address LIKE ''%''+@districtSearchTerm+''%'')
            AND (@latestbookingstatus = '''' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
			AND (@number = '''' OR Number LIKE ''%''+@number+''%'')
			AND (@vin = '''' OR Vin LIKE ''%''+@vin+''%'')
            AND (
                Id LIKE ''%''+@search+''%''
				OR Number LIKE ''%''+@search+''%''
                OR Agreement_Number LIKE ''%''+@search+''%''
                OR CustomerReferenceNumber LIKE ''%''+@search+''%''
                OR Barcode LIKE ''%''+@search+''%''
                OR Serial_Number LIKE ''%''+@search+''%''
                OR Refrigerant_Volume LIKE ''%''+@search+''%''
                OR Warrenty_Due LIKE ''%''+@search+''%''
                OR Hours_Per_Visit LIKE ''%''+@search+''%''
                OR Building_Name LIKE ''%''+@search+''%''
                OR Building_Zip LIKE ''%''+@search+''%''
                OR Pnr LIKE ''%''+@search+''%''
                OR Swl LIKE ''%''+@search+''%''
                OR Vin LIKE ''%''+@search+''%''
                OR Model_Details LIKE ''%''+@search+''%''
                OR Building_City LIKE ''%''+@search+''%''
                OR Customer_Name LIKE ''%''+@search+''%''
                OR Location LIKE ''%''+@search+''%''
                OR Customer_Email LIKE ''%''+@search+''%''
                OR Customer_Phone LIKE ''%''+@search+''%''
                OR CustomerPriorityName LIKE ''%''+@search+''%''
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
            ) AS EquipmentResultRecords 
     ) AS EquipmentResultRecords2 
	 LEFT JOIN (
			SELECT [Equipment_Id], COUNT([Offer_Id]) AS NumberOfOffers
			FROM [OfferEquipment]
			GROUP BY [Equipment_Id]
		) OE ON EquipmentResultRecords2.[Id] = OE.[Equipment_Id]
    
      LEFT JOIN (
		SELECT RecordId, MAX(Id) AS MaxId
		FROM smsSentTrack
		WHERE ModuleId = 3
		GROUP BY RecordId
    ) AS LastSmsSentActivity ON EquipmentResultRecords2.Id = LastSmsSentActivity.RecordId
    LEFT JOIN smsSentTrack ON LastSmsSentActivity.MaxId = smsSentTrack.Id

    LEFT JOIN (
		    SELECT RecordId, MAX(Id) AS MaxId
		    FROM MailSentHistory
		    WHERE ModuleId = 3
		    GROUP BY RecordId
    ) AS LastMailSentActivity ON EquipmentResultRecords2.Id = LastMailSentActivity.RecordId
    LEFT JOIN MailSentHistory ON LastMailSentActivity.MaxId = MailSentHistory.Id

	 WHERE RowNum BETWEEN (@offset + 1) AND (@limit + @offset)
	 '

EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @fromdate varchar(50), @tilldate varchar(50), @lastVisitFromDate varchar(50), @lastVisitToDate varchar(50), @buildingid int, @plannedfilter int, @serviceagreement bit, @hasnodefaultchecklistonly bit, @zipfrom int, @zipto int,
        @followupFrom varchar(50), @followupTo varchar(50), @districtSearchTerm varchar(255), @customer_id int, @customer_customfieldid int,  @customer_ids_for_cp varchar(255), @order_id int, @offer_id int, @typeId int, @typeIds varchar(MAX), @ids varchar(MAX), 
		@fabricateId int, @fabricateIds varchar(MAX), @modelId int, @modelIds varchar(MAX), @orderEquipmentStatusId int, @categoryId int,
        @availableForRental bit, @inspectionStatuses NVARCHAR(max), @status int, @ownStatusIds varchar(max), @detailFilterApplied int, @inspectionFilterApplied int, @responsibleIds varchar(max), @latestbookingstatus varchar(MAX),
		@equipmentareaid int, @servicecontractid int, @customerpriorityid int, @number varchar(100), @citiesfilter varchar(MAX), @detailFiltersJson NVARCHAR(MAX), @warrantyDueFrom varchar(50), @warrantyDueTo varchar(50), @vin varchar(MAX), @customtickbox int',
        @offset, @limit, @search, @sortcolumn, @sortOrder, @fromdate, @tilldate, @lastVisitFromDate, @lastVisitToDate, @buildingid, @plannedfilter, @serviceagreement, @hasnodefaultchecklistonly, @zipfrom, @zipto,
        @followupFrom, @followupTo, @districtSearchTerm, @customer_id, @customer_customfieldid, @customer_ids_for_cp, @order_id, @offer_id, @typeId, @typeIds, @ids, 
		@fabricateId, @fabricateIds, @modelId, @modelIds, @orderEquipmentStatusId, @categoryId,
        @availableForRental, @inspectionStatuses, @status, @ownStatusIds, @detailFilterApplied, @inspectionFilterApplied, @responsibleIds, @latestbookingstatus, @equipmentareaid, @servicecontractid, @customerpriorityid, @number, @citiesfilter, @detailFiltersJson, @warrantyDueFrom, @warrantyDueTo, @vin, @customtickbox;

-- Clean up temp tables
IF OBJECT_ID('tempdb..#InspectionFilteredEquipmentIds') IS NOT NULL
	DROP TABLE #InspectionFilteredEquipmentIds;

IF OBJECT_ID('tempdb..#DetailFilteredEquipmentIds') IS NOT NULL
	DROP TABLE #DetailFilteredEquipmentIds;

EXEC sp_recompile P_PaginateEquipments

END;