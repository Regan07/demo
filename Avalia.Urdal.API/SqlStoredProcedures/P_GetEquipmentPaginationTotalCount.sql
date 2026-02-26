CREATE OR ALTER PROCEDURE [dbo].[P_GetEquipmentPaginationTotalCount]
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
	@vin varchar(max),
	@customtickbox bit

AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.

	-- Step 1: Create and populate inspection filter temp table
	IF OBJECT_ID('tempdb..#InspectionFilteredEquipmentIds') IS NOT NULL
		DROP TABLE #InspectionFilteredEquipmentIds;

	CREATE TABLE #InspectionFilteredEquipmentIds (
		EquipmentId INT
	);

	-- Step 2: Conditionally fill the inspection filter temp table with inline filtering logic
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
	END;

	-- Step 3: Create and populate detail filter temp table
	IF OBJECT_ID('tempdb..#DetailFilteredEquipmentIds') IS NOT NULL
		DROP TABLE #DetailFilteredEquipmentIds;

	CREATE TABLE #DetailFilteredEquipmentIds (
		EquipmentId INT
	);

	-- Step 4: Conditionally fill the detail filter temp table with inline filtering logic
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
	END;

	WITH EquipmentRecords AS
    (
		Select 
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

		EquipmentPaginationView.IsServiceAgreement,
		EquipmentPaginationView.AirVolume_Supply,
		EquipmentPaginationView.AirVolume_Deduction,

        EquipmentPaginationView.ServiceInterval,
		EquipmentPaginationView.FollowUp,
		EquipmentPaginationView.Year,
		EquipmentPaginationView.Pnr,
		EquipmentPaginationView.RentalPercentage,
	    EquipmentPaginationView.AnsweredMessage,

		EquipmentPaginationView.Unit_Placement,
		EquipmentPaginationView.Swl,
		EquipmentPaginationView.Vin,
		EquipmentPaginationView.CustomTickbox,
		EquipmentPaginationView.Model_Details,

		EquipmentPaginationView.HourMeter,
		EquipmentPaginationView.Daily_Checklist_Id,
		EquipmentPaginationView.DeactivateNotification,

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

        EquipmentPaginationView.Fabricate_Name, -- EquipmentFabricate.Name As Fabricate_Name,
		EquipmentPaginationView.Model_Name, -- EquipmentModel.Name AS Model_Name,
		EquipmentPaginationView.Category_Name, -- EquipmentCategory.Name AS Category_Name,
		EquipmentPaginationView.Type_Name, -- EquipmentType.Name AS Type_Name,
		EquipmentPaginationView.Status_Name, -- EquipmentOwnStatusList.Name AS Status_Name,

        EquipmentPaginationView.Building_Name, -- IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, '', '', Building.Address), Building.Address) AS Building_Name,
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

		EquipmentStatusList.Id AS EquipmentStatusId,
		EquipmentStatusList.Name AS EquipmentStatus,
		IIF(EC.Equipment_Id IS NOT NULL, 1, 0)  AS IsChecklistCreated,
		
		EquipmentLastNote.CreatedOn As LastNoteAddedAt,
		
        (SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
			WHERE 
			EquipmentPaginationView.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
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
	    ), 0) As LatestBookingStatus

    FROM EquipmentPaginationView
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
	LEFT JOIN (SELECT TOP 1 * FROM EquipmentChecklist WHERE Order_Id = @order_id) EC ON EquipmentPaginationView.EquipmentId = EC.Equipment_Id
	LEFT JOIN (SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.EquipmentId) AS EquipmentLastNote ON EquipmentPaginationView.EquipmentId = EquipmentLastNote.EquipmentId
    WHERE 
		(@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusList.Id)
		AND (@customer_id = 0 OR @customer_id = EquipmentPaginationView.Customer_Id) -- customer filter
		AND (@citiesfilter = '' OR (Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter)))) -- cities filter
		AND (@equipmentareaid = 0 OR @equipmentareaid = EquipmentPaginationView.EquipmentAreaId) -- customer filter
		AND (@customerpriorityid = 0 OR @customerpriorityid = EquipmentPaginationView.CustomerPriorityId) -- CustomerPriority filter
		AND (@servicecontractid = 0 OR @servicecontractid = ServiceContract.Id) -- service contract filter
		AND (@customer_customfieldid = 0 OR @customer_customfieldid = Customer.CustomFieldId) -- customer custom field filter
        AND (@responsibleIds = '' OR (EquipmentPaginationView.Responsible_Id in (SELECT value FROM OPENJSON(@responsibleIds))))
        AND (@customer_ids_for_cp = '' OR (EquipmentPaginationView.Customer_Id in (SELECT value FROM OPENJSON(@customer_ids_for_cp))))  -- customer filter (multiple)
		AND (@status = -1 OR (@status = 1 AND EquipmentPaginationView.IsActive = 1) OR (@status = 0 AND (EquipmentPaginationView.IsActive = 0 OR EquipmentPaginationView.IsActive IS NULL)))
		AND (@typeId = 0 OR @typeId = EquipmentPaginationView.Type_Id) -- type filter
        AND (@typeIds = '' OR (EquipmentPaginationView.Type_Id in (SELECT value FROM OPENJSON(@typeIds))))  -- type filter (multiple)
		AND (@availableForRental = 0 OR EquipmentPaginationView.AvailableForRental = @availableForRental) -- AvailableForRental
		AND (@fabricateId = 0 OR @fabricateId = EquipmentPaginationView.Fabricate_Id) -- fabricate filter
        AND (@fabricateIds = '' OR (EquipmentPaginationView.Fabricate_Id in (SELECT value FROM OPENJSON(@fabricateIds))))  -- fabricate filter (multiple)
		AND (@modelId = 0 OR @modelId = EquipmentPaginationView.Model_Id) -- model filter
        AND (@modelIds = '' OR (EquipmentPaginationView.Model_Id in (SELECT value FROM OPENJSON(@modelIds))))  -- model filter (multiple)
		AND (@buildingid = 0 OR @buildingid = EquipmentPaginationView.Building_Id) -- building filter
		AND (@categoryId = 0 OR @categoryId = EquipmentPaginationView.CategoryId) -- category filter
		-- Detail filter integration
		AND (@detailFilterApplied = 0 OR (@detailFilterApplied = 1 AND EquipmentPaginationView.EquipmentId IN (SELECT EquipmentId FROM #DetailFilteredEquipmentIds)))
		-- Original ids filter for backward compatibility when detail filter is not applied
		AND (@ids = '' OR EquipmentPaginationView.EquipmentId in (SELECT value FROM OPENJSON(@ids)))
		-- Inspection filter integration
		AND ((@inspectionFilterApplied = 0) OR (@inspectionFilterApplied = 1 AND EquipmentPaginationView.EquipmentId IN (SELECT EquipmentId FROM #InspectionFilteredEquipmentIds)))
		AND (@ownStatusIds = '' OR (EquipmentPaginationView.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds)))) -- ownstatus filter
		AND (@order_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id))
		AND (@offer_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OfferEquipment.Equipment_Id FROM OfferEquipment Where OfferEquipment.Offer_Id = @offer_id))
        AND (@number = '' OR EquipmentPaginationView.Number LIKE '%'+@number+'%')
        AND (@vin = '' OR EquipmentPaginationView.Vin LIKE '%'+@vin+'%')
		AND (@customtickbox = 0 OR @customtickbox = EquipmentPaginationView.CustomTickbox)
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

		Unit_Placement,
		Swl,
		Vin,
		CustomTickbox,
		Model_Details,

		HourMeter,
        Daily_Checklist_Id,
		DeactivateNotification,

		Category_Name,
        Building_Name,
        Building_Zip,
        Building_Id,
        Building_City,
        Fabricate_Name,
        Model_Name,
        SharePoint_Id,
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

		CustomerPriorityId,
		CustomerPriorityName,
		InspectionDate,
        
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
        Customer_District_Address

        FROM EquipmentRecords
    )
	SELECT count(*) FROM 
     (
        SELECT * FROM 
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
                Fabricate_Name,
                Model_Name,
                SharePoint_Id,
                Checklist_Id,
                Category_Name,
                EquipmentStatusId,
                EquipmentStatus,
                Machine,
                Comment,
				Info,
				Unit_Placement,
				Swl,
				Vin,
				CustomTickbox,
				Model_Details,
				HourMeter,
				Daily_Checklist_Id,
				DeactivateNotification,
                Refrigerant_Name,
                Customer_Id,
                Customer_Name,
                Customer_Phone,
                Customer_Email,
                Customer_Zip,
				CustomerPriorityId,
				CustomerPriorityName,
				InspectionDate,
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
                AvailableForRental
            FROM Records
            WHERE
            ((@followupFrom = '1950-01-01 00:00:00' AND @followupTo = '9999-01-01 00:00:00') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
            AND ((@warrantyDueFrom = '1950-01-01 00:00:00' AND @warrantyDueTo = '9999-01-01 00:00:00') OR (Warrenty_Due >= CONVERT(DATETIME, @warrantyDueFrom, 102) AND Warrenty_Due <= CONVERT(DATETIME, @warrantyDueTo, 102)))
            AND ((@zipfrom = 0 AND @zipto = 0) OR
                    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
            AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
            AND (@hasnodefaultchecklistonly = 0 OR (@hasnodefaultchecklistonly = 1 AND (Records.Checklist_Id is null Or Records.Checklist_Id = 0)))
            AND (@districtSearchTerm = ''  OR Customer_District_Address LIKE '%'+@districtSearchTerm+'%')
            AND (
                Id LIKE '%'+@search+'%'
				OR Number LIKE '%'+@search+'%'
                OR Agreement_Number LIKE '%'+@search+'%'
                OR CustomerReferenceNumber LIKE '%'+@search+'%'
                OR Barcode LIKE '%'+@search+'%'
                OR Serial_Number LIKE '%'+@search+'%'
                OR Refrigerant_Volume LIKE '%'+@search+'%'
                OR Warrenty_Due LIKE '%'+@search+'%'
                OR Hours_Per_Visit LIKE '%'+@search+'%'
                OR Building_Name LIKE '%'+@search+'%'
                OR Building_Zip LIKE '%'+@search+'%'
                OR Pnr LIKE '%'+@search+'%'
				OR Swl LIKE '%'+@search+'%'
				OR Vin LIKE '%'+@search+'%'
                OR Model_Details LIKE '%'+@search+'%'
                OR Building_City LIKE '%'+@search+'%'
                OR Customer_Name LIKE '%'+@search+'%'
                OR Customer_Email LIKE '%'+@search+'%'
                OR CustomerPriorityName LIKE '%'+@search+'%'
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
            ) AS EquipmentResultRecords 
     ) AS EquipmentResultRecords2

-- Clean up temp tables
IF OBJECT_ID('tempdb..#InspectionFilteredEquipmentIds') IS NOT NULL
	DROP TABLE #InspectionFilteredEquipmentIds;

IF OBJECT_ID('tempdb..#DetailFilteredEquipmentIds') IS NOT NULL
	DROP TABLE #DetailFilteredEquipmentIds;

EXEC sp_recompile P_GetEquipmentPaginationTotalCount

END