-- Optimized version of P_PaginateEquipments with integrated inspection filtering
-- This eliminates the need for separate filtering and JSON parameter passing

CREATE OR ALTER PROCEDURE [dbo].[P_PaginateEquipments_Optimized]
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
    @latestbookingstatus varchar(MAX),
	@equipmentareaid int,
	@servicecontractid int,
	@customerpriorityid int,
	@number varchar(100),
	@inspectionTypeColumnIdForSort int,
	@inspectionTypeColumnNameForSort varchar(max),
	@citiesfilter varchar(MAX) = '',
    -- New inspection filter parameters (replacing @ids and filter flags)
    @inspectionFiltersJson NVARCHAR(MAX) = NULL,
    -- Keep original parameters for backward compatibility
    @detailFilterApplied int = 0,
    @inspectionFilterApplied int = 0,
    @ids varchar(MAX) = ''
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @InspectionFilterCTE NVARCHAR(MAX) = ''
    DECLARE @InspectionFilterJoin NVARCHAR(MAX) = ''
    DECLARE @HasInspectionFilter BIT = 0

	-- Step 1: Always create the temp table structure for sorting
	IF OBJECT_ID('tempdb..#SortControlTypeDate') IS NOT NULL
		DROP TABLE #SortControlTypeDate;

	CREATE TABLE #SortControlTypeDate (
		Id INT,
		EquipmentId INT,
		[Date] DATETIME
	);

	-- Step 2: Conditionally fill the temp table for sorting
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

    -- Step 3: Build inspection filter CTE if filters are provided
    IF @inspectionFiltersJson IS NOT NULL AND @inspectionFiltersJson != '' AND @inspectionFiltersJson != '[]'
    BEGIN
        SET @HasInspectionFilter = 1
        SET @InspectionFilterCTE = N'
        -- Parse inspection filters from JSON
        InspectionFilters AS (
            SELECT 
                InspectionControlTypeId,
                NextVisitFrom,
                NextVisitTo,
                LastVisitFrom,
                LastVisitTo,
                InspectionStatus
            FROM OPENJSON(@inspectionFiltersJson)
            WITH (
                InspectionControlTypeId INT ''$.InspectionControlTypeId'',
                NextVisitFrom NVARCHAR(50) ''$.NextVisitFrom'',
                NextVisitTo NVARCHAR(50) ''$.NextVisitTo'',
                LastVisitFrom NVARCHAR(50) ''$.LastVisitFrom'',
                LastVisitTo NVARCHAR(50) ''$.LastVisitTo'',
                InspectionStatus NVARCHAR(MAX) ''$.InspectionStatus''
            )
        ),
        -- Pre-aggregate inspections for performance
        PreAggregatedInspection AS (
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
        -- Calculate inspection details with dates and status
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
                    WHEN COALESCE(EID.CalculatedNextVisitDate, GETDATE()) < CAST(GETDATE() AS DATE) THEN ''overdue''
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
        -- Apply inspection filters efficiently
        FilteredEquipmentByInspection AS (
            SELECT DISTINCT IDWD.EquipmentId
            FROM InspectionDetailsWithDates AS IDWD
            INNER JOIN InspectionFilters IF ON IDWD.ControlTypeId = IF.InspectionControlTypeId
            WHERE 1 = 1
                -- Next visit date filter
                AND (
                    (IF.NextVisitFrom = ''1950-01-01'' AND IF.NextVisitTo = ''9999-01-01'') -- No date filter applied
                    OR (
                        IDWD.CalculatedNextVisitDate IS NOT NULL
                        AND IDWD.CalculatedNextVisitDate >= CAST(IF.NextVisitFrom AS DATE)
                        AND IDWD.CalculatedNextVisitDate <= CAST(IF.NextVisitTo AS DATE)
                    )
                )
                -- Last visit date filter
                AND (
                    (IF.LastVisitFrom = ''1950-01-01'' AND IF.LastVisitTo = ''9999-01-01'') -- No date filter applied
                    OR (
                        IDWD.CalculatedLastVisitDate IS NOT NULL
                        AND IDWD.CalculatedLastVisitDate >= CAST(IF.LastVisitFrom AS DATE)
                        AND IDWD.CalculatedLastVisitDate <= CAST(IF.LastVisitTo AS DATE)
                    )
                )
                -- Status filter using OPENJSON
                AND (
                    IF.InspectionStatus = ''[]'' -- No status filter applied
                    OR (
                        IDWD.Status IS NOT NULL 
                        AND IDWD.Status IN (SELECT value FROM OPENJSON(IF.InspectionStatus))
                    )
                )
        ),'
        
        SET @InspectionFilterJoin = N'
        AND (EPV.EquipmentId IN (SELECT EquipmentId FROM FilteredEquipmentByInspection))'
    END

    -- Build the main query with conditional inspection filtering
    SET @SqlQuery = N'WITH ' + 
    CASE WHEN @HasInspectionFilter = 1 THEN @InspectionFilterCTE ELSE '' END + N'
    EquipmentRecords AS
    (
    SELECT
		EPV.EquipmentId As Id,
		EPV.EquipmentId As EquipmentId,
		
        EPV.Number,
		EPV.Agreement_Number,
		EPV.Barcode,
		EPV.Serial_Number,
		EPV.Refrigerant_Volume,
		EPV.AvailableForRental,

		EPV.Install_Date,
		EPV.Warrenty_Due,
		EPV.Hours_Per_Visit,
		EPV.SharePoint_Id,
		EPV.CategoryId,
		
		EPV.Checklist_Id,
		EPV.NextService,
		EPV.LastService,
		EPV.Machine,
		EPV.Comment,

		EPV.Type_Id,
		EPV.Location,
		EPV.Info,
		EPV.IsActive,

		EPV.Unit_Placement,
		EPV.Swl,

		EPV.IsServiceAgreement,
		EPV.AirVolume_Supply,
		EPV.AirVolume_Deduction,

        EPV.ServiceInterval,
		EPV.FollowUp,
		EPV.Year,
		EPV.Pnr,
		EPV.RentalPercentage,
	    EPV.AnsweredMessage,

        EPV.CalculatedNextVisitDate AS Next_Visit,
        EPV.Responsible_Id,

		EPV.Customer_Id,
		EPV.Building_Id,
		
        EPV.Customer_Name,
		EPV.Customer_Custom_Number,
		EPV.Customer_Phone,
		EPV.Customer_Email,
		EPV.Customer_Zip,
		EPV.CustomerPriorityId,
		EPV.CustomerPriorityName,

		EPV.InspectionDate,

        EPV.Fabricate_Name,
		EPV.Model_Name,
		EPV.Category_Name,
		EPV.Type_Name,
		EPV.Status_Name,
		EPV.EquipmentOwnStatus_Color,

        EPV.Building_Name,
		EPV.Building_Zip,
		EPV.Building_City,
		EPV.Responsible_Name,
		-- EPV.Refrigerant_Name, -- Will be handled in Refrigerant JOIN below
		
		EPV.EquipmentAreaId,
		EPV.EquipmentAreaName,
		COALESCE(SCTD.[Date], EPV.CalculatedNextVisitDate) AS SortableDate,
		
		COALESCE(ELS.Name, '''') AS EquipmentStatus,
		ELS.Id AS EquipmentStatusId,
		
		(
			SELECT STRING_AGG(CAST(ServiceContract.Id AS NVARCHAR(10)), '','')
			FROM ServiceContract
			LEFT JOIN EquipmentServiceContract ON EquipmentServiceContract.ServiceContractId = ServiceContract.Id
			WHERE EquipmentServiceContract.EquipmentId = EPV.EquipmentId
		) As ServiceContractIds,
		
		-- Add missing fields that exist in the original (fix column references)
		Refrigerant.Id AS Refrigerant_Id,
		Refrigerant.Name AS Refrigerant_Name,
		IIF(OrderRentalEquipment.OrderId IS NOT NULL, 1, 0) AS RentedOut,
		[Order].Id AS RentedOrderId,
		[Order].Name AS RentedOrderName,
		[Order].Number AS RentedOrderNumber,
		[Order].YourReference AS RentedOrderYourReference,
		[Order].SharepointId AS RentedOrderSharepointId,
		[Order].ResponsibleId AS RentedOrderResponsibleId,
		[Order].Participant AS RentedOrderParticipant,
		[Order].ProjectLead AS RentedOrderProjectLead,
		[Order].Status AS RentedOrderStatus,
		OrderCustomer.Name AS RentedOrderCustomerName,
		OrderCustomer.Id AS RentedOrderCustomerId,
		EquipmentLastNote.CreatedOn

    FROM EquipmentPaginationView EPV
    LEFT JOIN #SortControlTypeDate SCTD ON SCTD.EquipmentId = EPV.EquipmentId
	LEFT JOIN EquipmentStatusList ELS ON ELS.Id = (
        CASE WHEN @order_id = 0 THEN 0 
        ELSE (SELECT TOP(1) OrderEquipment.StatusId FROM OrderEquipment 
              WHERE OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = EPV.EquipmentId) 
        END
    )
    LEFT JOIN Refrigerant ON Refrigerant.Id = (
		SELECT TOP(1) EquipmentRefrigerantDetail.Refrigerant_Id FROM EquipmentRefrigerantDetail 
        WHERE EquipmentRefrigerantDetail.EquipmentId = EPV.EquipmentId
    )
    LEFT JOIN CustomerBooking as LastCustomerBooking ON LastCustomerBooking.Id = (
	    SELECT TOP(1) [CustomerBooking].Id 
	    FROM [CustomerBooking]
	    JOIN [Booking] ON [Booking].Id = [CustomerBooking].MainBookingId
	    WHERE [CustomerBooking].RecordId = EPV.EquipmentId
		    AND [Booking].ModuleId = 3 -- 3 = Equipment
		    AND [Booking].BookingStatus = 1 -- 1 = Open
		    AND (CAST([Booking].BookingEnd AS DATETIME) + CAST([Booking].WorkHoursEnd AS DATETIME)) > GETDATE()
	    ORDER BY [CustomerBooking].Id DESC
    )
    LEFT JOIN Booking ON Booking.Id = LastCustomerBooking.MainBookingId
	LEFT JOIN EquipmentServiceContract ON EquipmentServiceContract.EquipmentId = EPV.EquipmentId
	LEFT JOIN ServiceContract ON ServiceContract.Id = EquipmentServiceContract.ServiceContractId
	LEFT JOIN OrderRentalEquipment ON OrderRentalEquipment.Id = (
        SELECT TOP(1) OrderRentalEquipment.Id FROM OrderRentalEquipment 
        WHERE OrderRentalEquipment.EquipmentId = EPV.EquipmentId 
        AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE))
    )
	LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
	LEFT JOIN [Customer] ON [Customer].Id = EPV.Customer_Id
	LEFT JOIN Customer AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
	LEFT JOIN (
        SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn 
        FROM Note GROUP BY Note.EquipmentId
    ) AS EquipmentLastNote ON EPV.EquipmentId = EquipmentLastNote.EquipmentId
    WHERE 1=1
		AND (@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = ELS.Id)
		AND (@customer_id = 0 OR @customer_id = EPV.Customer_Id)
		AND (@citiesfilter = '''' OR (Customer.City IN (SELECT value FROM OPENJSON(@citiesfilter))))
		AND (@equipmentareaid = 0 OR @equipmentareaid = EPV.EquipmentAreaId)
		AND (@customerpriorityid = 0 OR @customerpriorityid = EPV.CustomerPriorityId)
		AND (@servicecontractid = 0 OR @servicecontractid = ServiceContract.Id)
		AND (@customer_customfieldid = 0 OR @customer_customfieldid = Customer.CustomFieldId)
        AND (@responsibleIds = '''' OR (EPV.Responsible_Id in (SELECT value FROM OPENJSON(@responsibleIds))))
        AND (@customer_ids_for_cp = '''' OR (EPV.Customer_Id in (SELECT value FROM OPENJSON(@customer_ids_for_cp))))
		AND (@status = -1 OR (@status = 1 AND EPV.IsActive = 1) OR (@status = 0 AND (EPV.IsActive = 0 OR EPV.IsActive IS NULL)))
		AND (@typeId = 0 OR @typeId = EPV.Type_Id)
        AND (@typeIds = '''' OR (EPV.Type_Id in (SELECT value FROM OPENJSON(@typeIds))))
		AND (@availableForRental = 0 OR EPV.AvailableForRental = @availableForRental)
		AND (@fabricateId = 0 OR @fabricateId = EPV.Fabricate_Id)
        AND (@fabricateIds = '''' OR (EPV.Fabricate_Id in (SELECT value FROM OPENJSON(@fabricateIds))))
		AND (@modelId = 0 OR @modelId = EPV.Model_Id)
        AND (@modelIds = '''' OR (EPV.Model_Id in (SELECT value FROM OPENJSON(@modelIds))))
		AND (@buildingid = 0 OR @buildingid = EPV.Building_Id)
		AND (@categoryId = 0 OR @categoryId = EPV.CategoryId)
		AND (@ownStatusIds = '''' OR (EPV.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds))))
		AND (@order_id = 0 OR EPV.EquipmentId in (SELECT OrderEquipment.Equipment_Id FROM OrderEquipment WHERE OrderEquipment.Order_Id = @order_id))
		AND (@offer_id = 0 OR EPV.EquipmentId in (SELECT OfferEquipment.Equipment_Id FROM OfferEquipment WHERE OfferEquipment.Offer_Id = @offer_id))
		-- Handle detail filtering (backward compatibility with original approach)
		AND ((@ids = '''' AND @detailFilterApplied = 0) OR (ISJSON(@ids) = 1 AND EPV.EquipmentId in (SELECT value FROM OPENJSON(@ids))))
        ' + CASE WHEN @HasInspectionFilter = 1 THEN @InspectionFilterJoin ELSE '' END + N'
    ),
    Records AS (
        SELECT DISTINCT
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
		CreatedOn AS LastNoteAddedAt,
        (SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
			WHERE 
			EquipmentRecords.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
		) As Customer_District_Address,
        Responsible_Id,
		Responsible_Name,
		EquipmentAreaName,
		EquipmentAreaId,
		SortableDate AS controltype_sort_date,
        
        IIF((SELECT COUNT(*) FROM [Order] WHERE [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
        IIF((SELECT COUNT(*) FROM [Order] WHERE [Order].Id IN (SELECT OrderBuilding.Order_Id FROM OrderBuilding WHERE OrderBuilding.Building_Id = EquipmentRecords.Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
            IIF((SELECT COUNT(*) FROM [Order] WHERE [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment WHERE OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
            )) AS PlannedIn3MonthsCount,
        
        LastCustomerBooking.Id AS BookingId,
		LastCustomerBooking.Id AS CustomerBookingId,
        Booking.BookingStatus AS LatestBookingStatus,
		ServiceContractIds
        
        FROM EquipmentRecords
        WHERE 1=1
            AND ((@lastVisitFromDate = ''1950-01-01 00:00:00'' AND @lastVisitToDate = ''9999-01-01 00:00:00'') OR (EquipmentRecords.Next_Visit >= CONVERT(DATETIME, @lastVisitFromDate, 102) AND EquipmentRecords.Next_Visit <= CONVERT(DATETIME, @lastVisitToDate, 102)))
            AND (@plannedfilter = 0 OR @plannedfilter = 2)
    )
    -- Final selection with pagination and sorting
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
                WHERE EquipmentId = eit.EquipmentId
                AND eit.ControlTypeId = Inspection.TypeId
                ORDER BY
                    Inspection.Date DESC
                )
            WHERE 
                eit.[EquipmentId] = EquipmentResultRecords2.Id
            FOR JSON PATH
        ) AS InspectionTypes
    FROM (
        SELECT *, 
        ROW_NUMBER() OVER (ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N') AS RowNum
        FROM (
            SELECT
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
                Checklist_Id,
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
                IsServiceAgreement,
                Building_Name,
                Building_Zip,
                Building_Id,
                Type_Id,
                AirVolume_Supply,
                AirVolume_Deduction,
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
                ServiceContractIds
            FROM Records
            WHERE 1=1
                AND ((@followupFrom = ''1950-01-01 00:00:00'' AND @followupTo = ''9999-01-01 00:00:00'') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
                AND ((@zipfrom = 0 AND @zipto = 0) OR
                        (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                        (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                        (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
                AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
                AND (@hasnodefaultchecklistonly = 0 OR (@hasnodefaultchecklistonly = 1 AND (Records.Checklist_Id is null Or Records.Checklist_Id = 0)))
                AND (@districtSearchTerm = ''''  OR Customer_District_Address LIKE ''%''+@districtSearchTerm+''%'')
                AND (@latestbookingstatus = '''' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))
                AND (@number = '''' OR Number LIKE ''%''+@number+''%'')
                AND (@search = '''' OR (
                    Id LIKE ''%''+@search+''%''
                    OR Number LIKE ''%''+@search+''%''
                    OR Agreement_Number LIKE ''%''+@search+''%''
                    OR Barcode LIKE ''%''+@search+''%''
                    OR Serial_Number LIKE ''%''+@search+''%''
                    OR Refrigerant_Volume LIKE ''%''+@search+''%''
                    OR Warrenty_Due LIKE ''%''+@search+''%''
                    OR Hours_Per_Visit LIKE ''%''+@search+''%''
                    OR Building_Name LIKE ''%''+@search+''%''
                    OR Building_Zip LIKE ''%''+@search+''%''
                    OR Pnr LIKE ''%''+@search+''%''
                    OR Swl LIKE ''%''+@search+''%''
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
                    OR (Records.Id IN (SELECT EquipmentPart.EquipmentId FROM EquipmentPart WHERE EquipmentPart.SerialNumber LIKE ''%''+@search+''%''))
                ))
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

    -- Execute the dynamic query
    EXEC sp_executesql @SqlQuery, 
        N'@offset int, @limit int, @search varchar(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @fromdate varchar(50), @tilldate varchar(50), @lastVisitFromDate varchar(50), @lastVisitToDate varchar(50), @buildingid int, @plannedfilter int, @serviceagreement bit, @hasnodefaultchecklistonly bit, @zipfrom int, @zipto int,
        @followupFrom varchar(50), @followupTo varchar(50), @districtSearchTerm varchar(255), @customer_id int, @customer_customfieldid int,  @customer_ids_for_cp varchar(255), @order_id int, @offer_id int, @typeId int, @typeIds varchar(MAX), @ids varchar(MAX),
		@fabricateId int, @fabricateIds varchar(MAX), @modelId int, @modelIds varchar(MAX), @orderEquipmentStatusId int, @categoryId int,
        @availableForRental bit, @inspectionStatuses NVARCHAR(max), @status int, @ownStatusIds varchar(max), @detailFilterApplied int, @inspectionFilterApplied int, @responsibleIds varchar(max), @latestbookingstatus varchar(MAX),
		@equipmentareaid int, @servicecontractid int, @customerpriorityid int, @number varchar(100), @citiesfilter varchar(MAX), @inspectionFiltersJson NVARCHAR(MAX)',
        @offset, @limit, @search, @sortcolumn, @sortOrder, @fromdate, @tilldate, @lastVisitFromDate, @lastVisitToDate, @buildingid, @plannedfilter, @serviceagreement, @hasnodefaultchecklistonly, @zipfrom, @zipto,
        @followupFrom, @followupTo, @districtSearchTerm, @customer_id, @customer_customfieldid, @customer_ids_for_cp, @order_id, @offer_id, @typeId, @typeIds, @ids,
		@fabricateId, @fabricateIds, @modelId, @modelIds, @orderEquipmentStatusId, @categoryId,
        @availableForRental, @inspectionStatuses, @status, @ownStatusIds, @detailFilterApplied, @inspectionFilterApplied, @responsibleIds, @latestbookingstatus, @equipmentareaid, @servicecontractid, @customerpriorityid, @number, @citiesfilter, @inspectionFiltersJson;

    -- Clean up
    IF OBJECT_ID('tempdb..#SortControlTypeDate') IS NOT NULL
        DROP TABLE #SortControlTypeDate

    EXEC sp_recompile P_PaginateEquipments_Optimized

END
