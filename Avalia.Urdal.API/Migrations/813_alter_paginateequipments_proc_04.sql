ALTER PROCEDURE [dbo].[P_PaginateEquipments]
    -- Add the parameters for the stored procedure here
    @offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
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
	@inspectionFrom varchar(50),
	@inspectionTo varchar(50)
AS
BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
	DECLARE @IdsArray AS TABLE (id int);
	Insert into @IdsArray(id) (SELECT * FROM [dbo].SplitString(@ids, ','))

    SET NOCOUNT ON;
    -- Insert statements for procedure here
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
    Equipment.Comment,
	Equipment.Type_Id,
    Equipment.IsServiceAgreement,
    Refrigerant.Name as Refrigerant_Name,
    Equipment.Customer_Id,
    Equipment.Building_Id,
	IIF((Select COUNT(*) From OrderRentalEquipment where OrderRentalEquipment.EquipmentId = Equipment.Id 
                            And (OrderRentalEquipment.RentEnd is null OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST((GETDATE()) AS DATE))) > 0, 1, 0) as RentedOut,
	(Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = Equipment.Id) AS EquipmentStatusId,
    Building.Zip As Building_Zip,
    Building.City As Building_City,
	IIF ((Select COUNT(ID) FROM [EquipmentChecklist] Where  [EquipmentChecklist].Equipment_Id = Equipment.Id AND [EquipmentChecklist].Order_Id = @order_id) > 0, 1, 0) AS IsChecklistCreated,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
    Customer.Name AS Customer_Name,
    Customer.Phone As Customer_Phone,
    Customer.Email As Customer_Email,
    Customer.PostCode As Customer_Zip,
    EquipmentFabricate.Name As Fabricate_Name,
    EquipmentModel.Name AS Model_Name,
    EquipmentCategory.Name AS Category_Name,
	EquipmentType.Name AS Type_Name,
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
				(Select TOP(1) [Order].StartDate FROM [Order] 
					WHERE
						([Order].Status = 3 OR [Order].Status = 4 OR [Order].Status = 5)
						AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
						AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
								Order By [Order].StartDate DESC)
		When sysConfig.InspectionBy = 'default_inspection'
		Then 
		(Select TOP(1) [Inspection].[Date] FROM [Inspection] 
            WHERE
                ([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
                AND [Inspection].EquipmentId = Equipment.Id
                        Order By [Inspection].[Date] DESC)
		Else (Null)
	END AS Last_Visit, /* last visit (last completed visit) */
	-- Next Visit
	Case 
		When sysConfig.InspectionBy = 'inspection_by_order'
			Then
				(SELECT TOP(1) [Order].StartDate FROM [Order] 
					WHERE
							[Order].StartDate IS NOT NULL AND [Order].Status != 3 AND [Order].Status != 4 AND [Order].Status != 5
							AND [Order].Id IN (SELECT OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
							AND [Order].Type_Id IN (SELECT OrderType.Id FROM OrderType WHERE OrderType.Id = [Order].Type_Id AND OrderType.IsServiceType = 1 AND OrderType.HasNextServiceCalculation = 1)
									Order By [Order].StartDate ASC)
		When sysConfig.InspectionBy = 'default_inspection'
		Then 
		(Select TOP(1) IIF([Inspection].[Status] = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].[Status] = 'repaired_approved',
		IIF([Inspection].NextInspection IS NOT NULL, [Inspection].NextInspection, DATEADD(MONTH, IIF(Equipment.ServiceInterval IS NULL, 0, Equipment.ServiceInterval), [Inspection].[Date]))
		, [Inspection].[Date])
			AS NextInspectionDate FROM [Inspection] 
            WHERE [Inspection].EquipmentId = Equipment.Id
                        Order By NextInspectionDate ASC)
		Else (Null)
	End AS Next_Visit, /* next visit (first ongoing visit) */
	(Select Top(1) Inspection.Status From Inspection Where Inspection.EquipmentId = [Equipment].Id Order By Inspection.ModifiedAt DESC) As EquipmentInspectionStatus

    FROM Equipment
	RIGHT JOIN @IdsArray On ([@IdsArray].id = '') OR [@IdsArray].id = [Equipment].Id
    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
    LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
    LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
    LEFT JOIN Building ON Equipment.Building_Id = Building.Id
    LEFT JOIN EquipmentCategory ON Equipment.CategoryId = EquipmentCategory.Id
    LEFT JOIN Refrigerant ON Equipment.Refrigerant_Id = Refrigerant.Id
	LEFT JOIN EquipmentType ON Equipment.Type_Id = EquipmentType.Id
	Left join SystemConfiguration as sysConfig on sysConfig.Id != 0
	WHERE (@customer_id = 0 OR @customer_id = Equipment.Customer_Id) -- customer filter
	AND (@typeId = 0 OR @typeId = Equipment.Type_Id) -- type filter
	AND (@availableForRental = 0 OR Equipment.AvailableForRental = @availableForRental) -- AvailableForRental
	AND (@fabricateId = 0 OR @fabricateId = Equipment.Fabricate_Id) -- fabricate filter
	AND (@modelId = 0 OR @modelId = Equipment.Model_Id) -- model filter
	AND (@buildingid = 0 OR @buildingid = Equipment.Building_Id) -- building filter
	AND (@categoryId = 0 OR @categoryId = Equipment.CategoryId) -- category filter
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
		WHERE (@orderEquipmentStatusId = 0 OR @orderEquipmentStatusId = EquipmentStatusId)
    )
    SELECT
        Id,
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
        Machine,
        Comment,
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
		Customer_District_Address,
		(Select EquipmentStatusList.Name FROM EquipmentStatusList where EquipmentStatusList.Id = EquipmentStatusId) AS EquipmentStatus,
        Building_City,
		FollowUp,
		AvailableForRental,
		EquipmentInspectionStatus,
        count(Id) over() as Total
    FROM Records
    WHERE
    ((@fromdate = '1950-01-01 00:00:00' AND  @tilldate = '9999-01-01 00:00:00') OR (Next_Visit >= CONVERT(DATETIME, @fromdate, 102) AND Next_Visit <= CONVERT(DATETIME, @tilldate, 102)))
	AND ((@followupFrom = '1950-01-01 00:00:00' AND @followupTo = '9999-01-01 00:00:00') OR (FollowUp >= CONVERT(DATETIME, @followupFrom, 102) AND FollowUp <= CONVERT(DATETIME, @followupTo, 102)))
	AND ((@inspectionFrom = '1950-01-01 00:00:00' AND @inspectionTo = '9999-01-01 00:00:00') OR (Next_Visit >= CONVERT(DATETIME, @inspectionFrom, 102) AND Next_Visit <= CONVERT(DATETIME, @inspectionTo, 102)))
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
        OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Last_Visit, 126) LIKE '%'+@search+'%'
        OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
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
        OR Model_Name LIKE '%'+@search+'%'
        OR Comment LIKE '%'+@search+'%'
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
    ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
    CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
    CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
    CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
    CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'followup' AND @order = 0 THEN FollowUp END ASC,
    CASE WHEN @sortcolumn = 'followup' AND @order = 1 THEN FollowUp END DESC,
	CASE WHEN @sortcolumn = 'comment' AND @order = 0 THEN Comment END ASC,
    CASE WHEN @sortcolumn = 'comment' AND @order = 1 THEN Comment END DESC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
    CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'customer_district_address' AND @order = 0 THEN Customer_District_Address END ASC,
    CASE WHEN @sortcolumn = 'customer_district_address' AND @order = 1 THEN Customer_District_Address END DESC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
    CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
    CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
    CASE WHEN @sortcolumn = 'buildingZipAndCity' AND @order = 0 THEN Building_Zip END ASC,
    CASE WHEN @sortcolumn = 'buildingZipAndCity' AND @order = 1 THEN Building_Zip END DESC,
	CASE WHEN @sortcolumn = 'pnr' AND @order = 0 THEN Pnr END ASC,
    CASE WHEN @sortcolumn = 'pnr' AND @order = 1 THEN Pnr END DESC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
    CASE WHEN @sortcolumn = 'customer_phone' AND @order = 0 THEN Customer_Phone END ASC,
    CASE WHEN @sortcolumn = 'customer_phone' AND @order = 1 THEN Customer_Phone END DESC,
    CASE WHEN @sortcolumn = 'customer_email' AND @order = 0 THEN Customer_Email END ASC,
    CASE WHEN @sortcolumn = 'customer_email' AND @order = 1 THEN Customer_Email END DESC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
    CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'type_name' AND @order = 0 THEN Type_Name END ASC,
    CASE WHEN @sortcolumn = 'type_name' AND @order = 1 THEN Type_Name END DESC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
    CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'category_name' AND @order = 0 THEN Category_Name END ASC,
    CASE WHEN @sortcolumn = 'category_name' AND @order = 1 THEN Category_Name END DESC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 0 THEN Last_Visit END ASC,
    CASE WHEN @sortcolumn = 'last_visit' AND @order = 1 THEN Last_Visit END DESC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC,
	CASE WHEN @sortcolumn = 'year' AND @order = 0 THEN Year END ASC,
    CASE WHEN @sortcolumn = 'year' AND @order = 1 THEN Year END DESC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 0 THEN Refrigerant_Name END ASC,
    CASE WHEN @sortcolumn = 'refrigerant_name' AND @order = 1 THEN Refrigerant_Name END DESC,
	CASE WHEN @sortcolumn = 'availableforrental' AND @order = 0 THEN AvailableForRental END ASC,
    CASE WHEN @sortcolumn = 'availableforrental' AND @order = 1 THEN AvailableForRental END DESC,
	CASE WHEN @sortcolumn = 'equipmentinspectionstatus' AND @order = 0 THEN EquipmentInspectionStatus END ASC,
    CASE WHEN @sortcolumn = 'equipmentinspectionstatus' AND @order = 1 THEN EquipmentInspectionStatus END DESC
    offset @offset rows
    FETCH NEXT @limit rows only

EXEC sp_recompile P_PaginateEquipments

END