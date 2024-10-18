CREATE OR ALTER PROCEDURE [dbo].[P_PaginateEquipments]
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
    @latestbookingstatus varchar(MAX)
AS
BEGIN
    
    DECLARE @SqlQuery NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_1 NVARCHAR(MAX)
    DECLARE @CommonSearchQuery_2 NVARCHAR(MAX)

 

    SET NOCOUNT ON;
    -- Insert statements for procedure here
    SET @SqlQuery = N'WITH EquipmentRecords AS
    (
    SELECT
		EquipmentPaginationView.EquipmentId As Id,
		EquipmentPaginationView.EquipmentId As EquipmentId,
		
        EquipmentPaginationView.Number,
		EquipmentPaginationView.Agreement_Number,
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

        EquipmentPaginationView.CalculatedNextVisitDate AS Next_Visit, -- Equipment.CalculatedNextVisitDate AS Next_Visit,
        EquipmentPaginationView.Responsible_Id, -- Equipment.Responsible_Id,

		EquipmentPaginationView.Customer_Id,
		EquipmentPaginationView.Building_Id,
		
        EquipmentPaginationView.Customer_Name, -- Customer.Name AS Customer_Name,
		EquipmentPaginationView.Customer_Custom_Number, -- Customer.Custom_Number AS Customer_Custom_Number,
		EquipmentPaginationView.Customer_Phone, -- Customer.Phone As Customer_Phone,
		EquipmentPaginationView.Customer_Email, -- Customer.Email As Customer_Email,
		EquipmentPaginationView.Customer_Zip, -- Customer.PostCode As Customer_Zip,

        EquipmentPaginationView.Fabricate_Name, -- EquipmentFabricate.Name As Fabricate_Name,
		EquipmentPaginationView.Model_Name, -- EquipmentModel.Name AS Model_Name,
		EquipmentPaginationView.Category_Name, -- EquipmentCategory.Name AS Category_Name,
		EquipmentPaginationView.Type_Name, -- EquipmentType.Name AS Type_Name,
		EquipmentPaginationView.Status_Name, -- EquipmentOwnStatusList.Name AS Status_Name,

        EquipmentPaginationView.Building_Name, -- IIF(Building.Short_Name is not null AND Building.Short_Name != '''', CONCAT(Building.Short_Name, '', '', Building.Address), Building.Address) AS Building_Name,
		EquipmentPaginationView.Building_Zip, -- Building.Zip As Building_Zip,
		EquipmentPaginationView.Building_City, -- Building.City As Building_City,
        
		EquipmentPaginationView.Responsible_Name, -- Responsible.Name As Responsible_Name,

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
	    ), 0) As LatestBookingStatus
		-- Last Visit
		--Case 
		--	When sysConfig.InspectionBy = ''inspection_by_order''
		--		Then 
		--			EquipmentId.CalculatedLastVisitDate /* last visit (last completed visit) - will get updated from Trigger */
		--	When sysConfig.InspectionBy = ''default_inspection''
		--	Then IIF(LastInspection.[Date] is not null, LastInspection.[Date], EquipmentId.CalculatedLastVisitDate)  /* implement trigger as we did for order */
		--	Else (Null)
		--END AS Last_Visit,
		-- null as Last_Visit
		-- Next Visit

		-- InspectionForStatus.Status As EquipmentInspectionStatus,
		-- NextInspection.[Date] As ScheduledDate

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
    
    --LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
 --   LEFT JOIN Inspection as LastInspection ON LastInspection.Id = (
	--	Select TOP(1) [Inspection].Id FROM [Inspection] WHERE
	--		([Inspection].Status = ''approved'' OR [Inspection].[Status] = ''not_approved'' OR [Inspection].Status = ''repaired_approved'')
	--		AND [Inspection].EquipmentId = EquipmentPaginationView.EquipmentId
	--		Order By [Inspection].[Date] DESC
	--)
	--LEFT JOIN Inspection as NextInspection ON NextInspection.Id = (
	--	Select TOP(1) [Inspection].Id FROM [Inspection] WHERE ([Inspection].Status = ''not_controlled'')
	--		AND [Inspection].EquipmentId = EquipmentPaginationView.EquipmentId
	--		Order By [Inspection].[Date] ASC
	--)
  --  LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
  --      SELECT TOP 1 Inspection.Id
  --      FROM Inspection
		--LEFT JOIN InspectionControlType ON Inspection.TypeId = InspectionControlType.Id
  --      Where EquipmentId = EquipmentPaginationView.EquipmentId
		--AND InspectionControlType.IsDefault = 1
  --      ORDER BY
  --          CASE 
  --              WHEN Inspection.Status = ''not_approved'' THEN 1
  --              WHEN Inspection.Status = ''not_controlled'' THEN 2
  --              ELSE 3
  --          END,
  --          CASE 
  --              WHEN Inspection.Status IN (''repaired_approved'', ''approved'') THEN 0
  --              ELSE 1
  --          END,
  --          Inspection.Date DESC
  --      )
	LEFT JOIN OrderRentalEquipment ON OrderRentalEquipment.Id = (SELECT TOP(1) OrderRentalEquipment.Id FROM OrderRentalEquipment WHERE OrderRentalEquipment.EquipmentId = EquipmentPaginationView.EquipmentId AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE)))
	LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
	LEFT JOIN [Customer] ON [Customer].Id = EquipmentPaginationView.Customer_Id -- its added only for customfiedlId
	LEFT JOIN Customer AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
	LEFT JOIN (SELECT TOP 1 * FROM EquipmentChecklist WHERE Order_Id = @order_id) EC ON EquipmentPaginationView.EquipmentId = EC.Equipment_Id
	LEFT JOIN (SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.EquipmentId) AS EquipmentLastNote ON EquipmentPaginationView.EquipmentId = EquipmentLastNote.EquipmentId
    WHERE 
		(@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusList.Id)
		AND (@customer_id = 0 OR @customer_id = EquipmentPaginationView.Customer_Id) -- customer filter
		AND (@customer_customfieldid = 0 OR @customer_customfieldid = Customer.CustomFieldId) -- customer custom field filter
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
		AND ((@ids = '''' AND @inspectionFilterApplied = 0) OR (ISJSON(@ids) = 1 AND EquipmentPaginationView.EquipmentId in (SELECT value FROM OPENJSON(@ids))))
		AND (@ownStatusIds = '''' OR (EquipmentPaginationView.Status_Id in (SELECT value FROM OPENJSON(@ownStatusIds)))) -- ownstatus filter
		AND (@order_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id))
		AND (@offer_id = 0 OR EquipmentPaginationView.EquipmentId in (Select OfferEquipment.Equipment_Id FROM OfferEquipment Where OfferEquipment.Offer_Id = @offer_id))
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
        FollowUp,
		LastNoteAddedAt,
        Customer_District_Address,
        Responsible_Id,
		Responsible_Name,
        --IIF(Next_Visit < CAST(GETDATE() AS DATE), ''overdue'', EquipmentInspectionStatus) AS EquipmentInspectionStatus,
        -- ScheduledDate,

        -- IIF(Last_Visit IS NULL, LastService, Last_Visit) As Last_Visit,
        
        -- IIF(Next_Visit IS NULL, IIF(Last_Visit IS NOT NULL, DATEADD(MONTH, IIF(EquipmentRecords.ServiceInterval IS NULL, 0, EquipmentRecords.ServiceInterval), Last_Visit), NextService), Next_Visit) As Next_Visit,
        
        --IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id) > 0, 0,
        --        IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id 
        --                        AND [Order].StartDate > DATEADD(month, (12 / (select Building.Visits_Qty_Year FROM Building Where Building.Id = Building_Id)), IIF(Next_Visit = CONVERT(DATETIME, ''1950-01-01 00:00:00''), null, Next_Visit)))
        --> 0, 0, 1)) AS UnplannedCount,

        IIF((Select COUNT(*) FROM [Order] where [Order].CustomerId = EquipmentRecords.Customer_Id AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
        IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderBuilding.Order_Id FROM OrderBuilding Where OrderBuilding.Building_Id = Building_Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2,
            IIF((Select COUNT(*) FROM [Order] where [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = EquipmentRecords.Id) AND [Order].StartDate >= CONVERT(DATETIME, @fromdate, 102) AND [Order].StartDate <= CONVERT(DATETIME, @tilldate, 102)) > 0, 2, 0)
            )) AS PlannedIn3MonthsCount,
        BookingId,
        CustomerBookingId,
        LatestBookingStatus


        FROM EquipmentRecords
    )

     SELECT 
     EquipmentResultRecords2.*,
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
			-- eit.CalculatedNextVisitDate
			-- 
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
		WHERE 
			eit.[EquipmentId] = EquipmentResultRecords2.Id
		FOR JSON PATH
	) AS InspectionTypes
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
                -- Last_Visit,
                -- Next_Visit,
                --UnplannedCount,
                --PlannedIn3MonthsCount,
                IsServiceAgreement,
                Building_Name,
                Building_Zip,
                Building_Id,
                Type_Id,
                AirVolume_Supply,
		        AirVolume_Deduction,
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
                AnsweredMessage,
				RentalPercentage,
                Year,
                Type_Name,
				Status_Name,
                Customer_District_Address,
                Building_City,
                FollowUp,
				LastNoteAddedAt,
                AvailableForRental,
                Responsible_Name,
                BookingId,
                CustomerBookingId,
                LatestBookingStatus
                --EquipmentInspectionStatus,
				--ScheduledDate
            FROM Records
            WHERE
            -- ((@fromdate = ''1950-01-01 00:00:00'' AND  @tilldate = ''9999-01-01 00:00:00'') OR (Next_Visit >= CONVERT(DATETIME, @fromdate, 102) AND Next_Visit <= CONVERT(DATETIME, @tilldate, 102)))
           -- AND ((@lastVisitFromDate = ''1950-01-01 00:00:00'' AND  @lastVisitToDate = ''9999-01-01 00:00:00'') OR (Last_Visit >= CONVERT(DATETIME, @lastVisitFromDate, 102) AND Last_Visit <= CONVERT(DATETIME, @lastVisitToDate, 102)))
            ((@followupFrom = ''1950-01-01 00:00:00'' AND @followupTo = ''9999-01-01 00:00:00'') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
            AND ((@zipfrom = 0 AND @zipto = 0) OR
                    (@zipfrom > 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom AND TRY_CAST(Customer_Zip as int) <= @zipto) OR
                    (@zipfrom > 0 AND @zipto = 0 AND TRY_CAST(Customer_Zip as int) >= @zipfrom) OR
                    (@zipfrom = 0 AND @zipto > 0 AND TRY_CAST(Customer_Zip as int) <= @zipto))
            AND (@serviceagreement = 0 OR (@serviceagreement = 1 AND IsServiceAgreement = 1))
            AND (@hasnodefaultchecklistonly = 0 OR (@hasnodefaultchecklistonly = 1 AND (Records.Checklist_Id is null Or Records.Checklist_Id = 0)))
            AND (@districtSearchTerm = ''''  OR Customer_District_Address LIKE ''%''+@districtSearchTerm+''%'')
            AND (@latestbookingstatus = '''' OR (LatestBookingStatus in (SELECT value FROM OPENJSON(@latestbookingstatus))))  -- booking status filter (multiple)
            AND (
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
            --AND (
            --    @plannedfilter = CASE WHEN @plannedfilter = 0 THEN 0
            --                          WHEN @plannedfilter = 1 THEN UnplannedCount
            --                          WHEN @plannedfilter = 2 THEN PlannedIn3MonthsCount
            --                          END
            --    )
			-- AND (@inspectionStatuses = '''' OR (Records.EquipmentInspectionStatus IN (SELECT value FROM OPENJSON(@inspectionStatuses)))) -- inspection status filter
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
        @availableForRental bit, @inspectionStatuses NVARCHAR(max), @status int, @ownStatusIds varchar(max), @detailFilterApplied int, @inspectionFilterApplied int, @responsibleIds varchar(max), @latestbookingstatus varchar(MAX)',
        @offset, @limit, @search, @sortcolumn, @sortOrder, @fromdate, @tilldate, @lastVisitFromDate, @lastVisitToDate, @buildingid, @plannedfilter, @serviceagreement, @hasnodefaultchecklistonly, @zipfrom, @zipto,
        @followupFrom, @followupTo, @districtSearchTerm, @customer_id, @customer_customfieldid, @customer_ids_for_cp, @order_id, @offer_id, @typeId, @typeIds, @ids, 
		@fabricateId, @fabricateIds, @modelId, @modelIds, @orderEquipmentStatusId, @categoryId,
        @availableForRental, @inspectionStatuses, @status, @ownStatusIds, @detailFilterApplied, @inspectionFilterApplied, @responsibleIds, @latestbookingstatus;

EXEC sp_recompile P_PaginateEquipments

END