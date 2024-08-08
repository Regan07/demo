CREATE OR ALTER PROCEDURE [dbo].[P_UpdateEquipmentPaginationView]
AS
BEGIN
	
	 -- Declare a temporary table to hold changes to be processed
    DECLARE @Changes TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
        OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes from ChangeLog into the temporary table
    INSERT INTO @Changes
    SELECT ChangeID,TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM ChangeLog
    WHERE Processed = 0 AND Purpose = 'equipment_pagination' AND
		( TableName = 'Customer' 
		OR TableName = 'Order' 
		OR TableName = 'EquipmentFabricate' 
		OR TableName = 'EquipmentModel' 
		OR TableName = 'OfferEquipment' 
		OR TableName = 'SmsSentTrack' 
		OR TableName = 'MailSentHistory' 
		OR TableName = 'EquipmentCategory' 
		OR TableName = 'User' 
		OR TableName = 'Building' 
		OR TableName = 'Equipment' 
		OR TableName = 'EquipmentType' 
		OR TableName = 'EquipmentOwnStatusList'
		OR TableName = 'SystemConfiguration'
		);

	 -- Mark processed changes
     UPDATE ChangeLog
	SET Processed = 1
	WHERE ChangeLog.ChangeID IN (Select [@Changes].ChangeID from @Changes)

	-- Declare temporary tables to hold changes to be processed

    DECLARE @UpdateChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
		OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    DECLARE @DeleteChanges TABLE (
        ChangeID INT,
        TableName NVARCHAR(255),
		OperationType CHAR(1),
        PrimaryKeyValue INT,
        ChangeTimestamp DATETIME
    );

    -- Insert relevant changes from ChangeLog into temporary tables
    INSERT INTO @UpdateChanges
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'U';

    INSERT INTO @DeleteChanges
    SELECT ChangeID, TableName, OperationType , PrimaryKeyValue, ChangeTimestamp
    FROM @Changes
    WHERE OperationType = 'D';

	-- Deduplicate and process insertions and updates
    ;WITH DeduplicatedChanges AS (
        SELECT 
            Equipment.Id AS EquipmentId,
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

		    -- Equipment.SharePoint_Link,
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
		    Equipment.AirVolume_Supply,
		    Equipment.AirVolume_Deduction,

		    Equipment.Customer_Id,
		    Equipment.Building_Id,
		    Equipment.ServiceInterval,
		    Equipment.FollowUp,
		    Equipment.Year,
		    Equipment.Pnr,
		    Equipment.RentalPercentage,
	        Equipment.AnsweredMessage,

			Equipment.Model_Id,
			Equipment.Fabricate_Id,
			Equipment.Status_Id,
			
			Equipment.CalculatedLastVisitDate,
			Equipment.CalculatedNextVisitDate,

			Equipment.Responsible_Id,
			Responsible.Name As Responsible_Name,

            Refrigerant.Name as Refrigerant_Name,

		    -- IIF(OrderRentalEquipment.OrderId is null, 0, 1) as RentedOut,
		    -- [Order].Id as RentedOrderId,
		    -- [Order].Number as RentedOrderNumber,
		    -- [Order].Name as RentedOrderName,
		    -- [Order].Your_Reference as RentedOrderYourReference,

            -- OrderCustomer.Name as RentedOrderCustomerName,
			-- OrderCustomer.Id as RentedOrderCustomerId,
			-- EquipmentStatusList.Id AS EquipmentStatusId,
			-- EquipmentStatusList.Name AS EquipmentStatus,
			
			Building.Zip As Building_Zip,
			Building.City As Building_City,
			IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
			
			-- IIF(EC.Equipment_Id IS NOT NULL, 1, 0)  AS IsChecklistCreated,
			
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
			
			-- done

			EquipmentLastNote.CreatedOn As LastNoteAddedAt,
			(SELECT TOP(1) [CustomerAddress].Address1 From [CustomerAddress] 
				WHERE 
				Equipment.Customer_Id = [CustomerAddress].Customer_Id AND [CustomerAddress].Type = 4
				--AND
				--(@districtSearchTerm = ''''  OR [CustomerAddress].Address1 LIKE ''%''+@districtSearchTerm+''%'')
			) As Customer_District_Address,

			Equipment.CalculatedNextVisitDate AS Next_Visit,
			InspectionForStatus.Status As EquipmentInspectionStatus,
			NextInspection.[Date] As ScheduledDate,

			smsSentTrack.DateOn As LastSmsSent,
			MailSentHistory.SentOn As LastMailSent,
			OE.NumberOfOffers AS OffersCount,

            'U' AS OperationType,
            ROW_NUMBER() OVER (PARTITION BY Equipment.Id ORDER BY cl.ChangeTimestamp DESC) AS RowNum
        FROM Equipment
        JOIN @UpdateChanges cl ON Equipment.Id = cl.PrimaryKeyValue
        -- LEFT JOIN EquipmentStatusList ON EquipmentStatusList.Id = (CASE WHEN @order_id = 0 THEN 0 ELSE (Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = Equipment.Id) END)
		LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
		LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
		LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
		LEFT JOIN [User] as Responsible ON Responsible.Id = Equipment.Responsible_Id
		LEFT JOIN Building ON Equipment.Building_Id = Building.Id
		LEFT JOIN EquipmentCategory ON Equipment.CategoryId = EquipmentCategory.Id
		LEFT JOIN Refrigerant ON Refrigerant.Id = (
			Select TOP(1) EquipmentRefrigerantDetail.Refrigerant_Id FROM EquipmentRefrigerantDetail WHERE
				EquipmentRefrigerantDetail.EquipmentId = Equipment.Id)
		LEFT JOIN EquipmentType ON Equipment.Type_Id = EquipmentType.Id
		LEFT JOIN EquipmentOwnStatusList ON EquipmentOwnStatusList.Id = Equipment.Status_Id
		LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
		LEFT JOIN Inspection as LastInspection ON LastInspection.Id = (
			Select TOP(1) [Inspection].Id FROM [Inspection] WHERE
				([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
				AND [Inspection].EquipmentId = Equipment.Id
				Order By [Inspection].[Date] DESC
		)
		LEFT JOIN Inspection as NextInspection ON NextInspection.Id = (
			Select TOP(1) [Inspection].Id FROM [Inspection] WHERE ([Inspection].Status = 'not_controlled')
				AND [Inspection].EquipmentId = Equipment.Id
				Order By [Inspection].[Date] ASC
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
		-- LEFT JOIN OrderRentalEquipment ON OrderRentalEquipment.Id = (SELECT TOP(1) OrderRentalEquipment.Id FROM OrderRentalEquipment WHERE OrderRentalEquipment.EquipmentId = Equipment.Id AND (OrderRentalEquipment.RentEnd IS NULL OR CAST(OrderRentalEquipment.RentEnd AS DATE) >= CAST(GETDATE() AS DATE)))
		-- LEFT JOIN [Order] ON [Order].Id = OrderRentalEquipment.OrderId
		-- LEFT JOIN Customer AS OrderCustomer ON OrderCustomer.Id = [Order].CustomerId
		-- LEFT JOIN (SELECT TOP 1 * FROM EquipmentChecklist WHERE Order_Id = @order_id) EC ON Equipment.Id = EC.Equipment_Id
		LEFT JOIN (SELECT Note.EquipmentId, MAX(Note.CreatedOn) AS CreatedOn FROM Note GROUP BY Note.EquipmentId) AS EquipmentLastNote ON Equipment.Id = EquipmentLastNote.EquipmentId
		
		LEFT JOIN (
			SELECT [Equipment_Id], COUNT([Offer_Id]) AS NumberOfOffers
			FROM [OfferEquipment]
			GROUP BY [Equipment_Id]
		) OE ON Equipment.[Id] = OE.[Equipment_Id]
    
      	LEFT JOIN (
			SELECT RecordId, MAX(Id) AS MaxId
			FROM smsSentTrack
			WHERE ModuleId = 3
			GROUP BY RecordId
		) AS LastSmsSentActivity ON Equipment.Id = LastSmsSentActivity.RecordId
		LEFT JOIN smsSentTrack ON LastSmsSentActivity.MaxId = smsSentTrack.Id

    	LEFT JOIN (
		    SELECT RecordId, MAX(Id) AS MaxId
		    FROM MailSentHistory
		    WHERE ModuleId = 3
		    GROUP BY RecordId
    	) AS LastMailSentActivity ON Equipment.Id = LastMailSentActivity.RecordId
    	LEFT JOIN MailSentHistory ON LastMailSentActivity.MaxId = MailSentHistory.Id


		WHERE cl.TableName = 'Equipment'
    )
	-- The correct placement of the MERGE statement
	MERGE EquipmentPaginationView AS Target
	USING (
		SELECT *
		FROM DeduplicatedChanges
		WHERE RowNum = 1
	) AS Source
	ON Target.EquipmentId = Source.EquipmentId
	WHEN MATCHED AND Source.OperationType = 'U'
		THEN UPDATE SET 
			Target.Number = Source.Number,
			Target.Agreement_Number = Source.Agreement_Number,
			Target.Barcode = IIF(Source.Barcode is null, '', Source.Barcode),

			Target.Serial_Number = Source.Serial_Number,
			Target.Refrigerant_Volume = Source.Refrigerant_Volume,
			Target.AvailableForRental = Source.AvailableForRental,
			Target.Install_Date = Source.Install_Date,
			
			Target.Warrenty_Due = Source.Warrenty_Due,
			Target.Hours_Per_Visit = Source.Hours_Per_Visit,
			Target.SharePoint_Id = Source.SharePoint_Id,
			
			Target.CategoryId = Source.CategoryId,
			-- Target.SharePoint_Link = Source.SharePoint_Link,
			Target.Checklist_Id = Source.Checklist_Id,
			
			Target.NextService = Source.NextService,
			Target.LastService = Source.LastService,
			Target.Machine = Source.Machine,
			Target.Comment = Source.Comment,
			
			Target.Type_Id = Source.Type_Id,
			Target.Location = Source.Location,
			Target.Info = Source.Info,
			
			Target.IsActive = Source.IsActive,
			Target.IsServiceAgreement = Source.IsServiceAgreement,
			
			Target.AirVolume_Supply = Source.AirVolume_Supply,
			Target.AirVolume_Deduction = Source.AirVolume_Deduction,
			Target.Customer_Id = Source.Customer_Id,
			
			Target.Building_Id = Source.Building_Id,
			Target.FollowUp = Source.FollowUp,
			Target.Year = Source.Year,
			
			Target.Pnr = Source.Pnr,
			Target.RentalPercentage = Source.RentalPercentage,
			Target.AnsweredMessage = Source.AnsweredMessage,

			Target.Model_Id = Source.Model_Id,
			Target.Fabricate_Id = Source.Fabricate_Id,
			Target.Status_Id = Source.Status_Id,

			Target.CalculatedLastVisitDate = Source.CalculatedLastVisitDate,
			Target.CalculatedNextVisitDate = Source.CalculatedNextVisitDate,

			Target.Responsible_Id = Source.Responsible_Id,
			Target.Responsible_Name = Source.Responsible_Name,

			Target.Refrigerant_Name = Source.Refrigerant_Name,
			-- Target.RentedOut = Source.RentedOut,
			-- Target.RentedOrderId = Source.RentedOrderId,
			
			-- Target.RentedOrderNumber = Source.RentedOrderNumber,
			-- Target.RentedOrderName = Source.RentedOrderName,
			-- Target.RentedOrderYourReference = Source.RentedOrderYourReference,
			
			--Target.RentedOrderCustomerName = Source.RentedOrderCustomerName,
			--Target.RentedOrderCustomerId = Source.RentedOrderCustomerId,
			Target.Building_Zip = Source.Building_Zip,

			Target.Building_City = Source.Building_City,
			-- Target.IsChecklistCreated = Source.IsChecklistCreated,
			Target.Building_Name = Source.Building_Name,

			Target.Customer_Name = Source.Customer_Name,
			Target.Customer_Custom_Number = Source.Customer_Custom_Number,
			Target.Customer_Phone = Source.Customer_Phone,
			
			Target.Customer_Email = Source.Customer_Email,
			Target.Customer_Zip = Source.Customer_Zip,
			Target.Fabricate_Name = Source.Fabricate_Name,
			
			Target.Model_Name = Source.Model_Name,
			Target.Category_Name = Source.Category_Name,
			Target.Type_Name = Source.Type_Name,
			
			Target.Status_Name = Source.Status_Name,

			Target.LastNoteAddedAt = Source.LastNoteAddedAt,
			Target.Customer_District_Address = Source.Customer_District_Address,
			Target.Next_Visit = Source.Next_Visit,
			
			Target.EquipmentInspectionStatus = Source.EquipmentInspectionStatus,
			Target.ScheduledDate = Source.ScheduledDate,

			Target.LastSmsSent = Source.LastSmsSent,
			Target.LastMailSent = Source.LastMailSent,
			Target.OffersCount = Source.OffersCount

	WHEN NOT MATCHED BY TARGET
		THEN INSERT (
			EquipmentId, Number, Agreement_Number, Barcode, 
			Serial_Number, Refrigerant_Volume, AvailableForRental, Install_Date, 
			Warrenty_Due, Hours_Per_Visit, SharePoint_Id, 

			CategoryId, Checklist_Id,
			NextService, LastService, Machine, Comment, 

			Type_Id, Location, Info, 
			IsActive, IsServiceAgreement, 
			AirVolume_Supply, AirVolume_Deduction, Customer_Id, 
			
			Building_Id, FollowUp, Year, 
			Pnr, RentalPercentage, AnsweredMessage, 
			Model_Id, Fabricate_Id, Status_Id, 

			CalculatedLastVisitDate, CalculatedNextVisitDate,

			Responsible_Id, Responsible_Name,
			
			Refrigerant_Name,
			-- RentedOut, RentedOrderId, 
			-- RentedOrderNumber, RentedOrderName, RentedOrderYourReference, 
			-- RentedOrderCustomerName, RentedOrderCustomerId,
			
			Building_Zip, Building_City, Building_Name,
			
			-- IsChecklistCreated 
			
			Customer_Name, Customer_Custom_Number, Customer_Phone, 
			Customer_Email, Customer_Zip, Fabricate_Name, 
			
			Model_Name, Category_Name, Type_Name, 
			Status_Name, LastNoteAddedAt, Customer_District_Address, Next_Visit, 
			EquipmentInspectionStatus, ScheduledDate,

			LastSmsSent, LastMailSent, OffersCount
		)
		VALUES (
			Source.EquipmentId, Source.Number, Source.Agreement_Number, IIF(Source.Barcode is null, '', Source.Barcode), 
			Source.Serial_Number, Source.Refrigerant_Volume, Source.AvailableForRental, Source.Install_Date, 
			Source.Warrenty_Due, Source.Hours_Per_Visit, Source.SharePoint_Id, 
			Source.CategoryId, Source.Checklist_Id, 
			Source.NextService, Source.LastService, Source.Machine, Source.Comment,
			
			Source.Type_Id, Source.Location, Source.Info, 
			Source.IsActive, Source.IsServiceAgreement, 
			Source.AirVolume_Supply, Source.AirVolume_Deduction, Source.Customer_Id, 
			
			Source.Building_Id, Source.FollowUp, Source.Year, 
			Source.Pnr, Source.RentalPercentage, Source.AnsweredMessage, 
			Source.Model_Id, Source.Fabricate_Id, Source.Status_Id,

			Source.CalculatedLastVisitDate, Source.CalculatedNextVisitDate,
			Source.Responsible_Id, Source.Responsible_Name,

			Source.Refrigerant_Name, 
			-- Source.RentedOut, Source.RentedOrderId, 
			-- Source.RentedOrderNumber, Source.RentedOrderName, Source.RentedOrderYourReference, 
			-- Source.RentedOrderCustomerName, Source.RentedOrderCustomerId,
			
			Source.Building_Zip,  Source.Building_City, Source.Building_Name, 

			-- Source.IsChecklistCreated,

			Source.Customer_Name, Source.Customer_Custom_Number, Source.Customer_Phone, 
			Source.Customer_Email, Source.Customer_Zip, Source.Fabricate_Name, 

			Source.Model_Name, Source.Category_Name, Source.Type_Name, 
			Source.Status_Name, Source.LastNoteAddedAt, Source.Customer_District_Address, Source.Next_Visit, 
			Source.EquipmentInspectionStatus, Source.ScheduledDate,

			Source.LastSmsSent, Source.LastMailSent, Source.OffersCount
		);

    -- Process deletions
	MERGE EquipmentPaginationView AS Target
	USING (
		SELECT 
			cl.PrimaryKeyValue AS EquipmentId
		FROM @DeleteChanges cl
		WHERE cl.TableName = 'Equipment'
			AND cl.OperationType = 'D' -- Ensure only deletion operations are considered
	) AS Source
	ON Target.EquipmentId = Source.EquipmentId
	WHEN MATCHED
		THEN DELETE;
        
	-- Update the materialized view based on the changes in 'EquipmentFabricate'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT ef.Id as EquipmentFabricateId,
           ef.Name As Fabricate_Name,
		   cl.OperationType
        FROM EquipmentFabricate ef
        JOIN @Changes cl ON ef.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'EquipmentFabricate'
    ) AS source
    ON target.Fabricate_Id = source.EquipmentFabricateId 
    WHEN MATCHED 
		THEN UPDATE SET 
			target.Fabricate_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Fabricate_Name
                               END;

	-- Update the materialized view based on the changes in 'EquipmentModel'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT em.Id as EquipmentModelId,
           em.Name As Model_Name,
		   cl.OperationType
        FROM EquipmentModel em
        JOIN @Changes cl ON em.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'EquipmentModel'
    ) AS source
    ON target.Model_Id = source.EquipmentModelId 
    WHEN MATCHED
        THEN UPDATE SET 
			target.Model_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Model_Name
                               END;

	-- Update the materialized view based on the changes in 'EquipmentCategory'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT ec.Id as EquipmentCategoryId,
           ec.Name As Category_Name,
		   cl.OperationType
        FROM EquipmentCategory ec
        JOIN @Changes cl ON ec.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'EquipmentCategory'
    ) AS source
    ON target.CategoryId = source.EquipmentCategoryId 
    WHEN MATCHED
        THEN UPDATE SET 
			target.Category_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Category_Name
                               END;

	-- Update the materialized view based on the changes in 'EquipmentOwnStatusList'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT eos.Id as EquipmentOwnStatusListId,
           eos.Name As Status_Name,
		   cl.OperationType
        FROM EquipmentOwnStatusList eos
        JOIN @Changes cl ON eos.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'EquipmentOwnStatusList'
    ) AS source
    ON target.Status_Id = source.EquipmentOwnStatusListId 
    WHEN MATCHED THEN UPDATE SET 
			target.Status_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Status_Name
                               END;

	-- Update the materialized view based on the changes in 'EquipmentType'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT et.Id as EquipmentTypeId,
           et.Name As Type_Name,
		   cl.OperationType
        FROM EquipmentType et
        JOIN @Changes cl ON et.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'EquipmentType'
    ) AS source
    ON target.Type_Id = source.EquipmentTypeId 
    WHEN MATCHED THEN UPDATE SET 
			target.Type_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Type_Name
                               END;

	MERGE EquipmentPaginationView AS target
    USING (
        SELECT res.Id as Responsible_Id,
           res.Name As Responsible_Name,
		   cl.OperationType
        FROM [User] res
        JOIN @Changes cl ON res.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'User'
    ) AS source
    ON target.Responsible_Id = source.Responsible_Id 
    WHEN MATCHED THEN UPDATE SET 
			target.Responsible_Name = CASE
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Responsible_Name
                               END,
			target.Responsible_Id = CASE 
                                        WHEN source.OperationType = 'D' THEN null
                                        ELSE source.Responsible_Id
                                    END;

	-- Update the materialized view based on the changes in 'Customer'
    MERGE EquipmentPaginationView AS target
    USING (
        SELECT 
			c.Id as CustomerId, 
			c.Name as Customer_Name, 
			c.Custom_Number as Customer_Custom_Number, 
			c.Phone as Customer_Phone, 
			c.Email as Customer_Email, 
			c.PostCode as Customer_PostCode, 
			cl.OperationType
        FROM Customer c
        JOIN @Changes cl ON c.Id = cl.PrimaryKeyValue
        WHERE cl.TableName = 'Customer'
    ) AS source
    ON target.Customer_Id = source.CustomerId 
    WHEN MATCHED THEN UPDATE SET 
        target.Customer_Name = CASE 
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Customer_Name
                               END,
        target.Customer_Custom_Number = CASE 
                                            WHEN source.OperationType = 'D' THEN ''
                                            ELSE source.Customer_Custom_Number
                                        END,
        target.Customer_Phone = CASE 
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Customer_Phone
                               END,
        target.Customer_Email = CASE 
                                   WHEN source.OperationType = 'D' THEN ''
                                   ELSE source.Customer_Email
                               END,
        target.Customer_Zip = CASE 
                                  WHEN source.OperationType = 'D' THEN ''
                                  ELSE source.Customer_PostCode
                              END;


	-- Update the materialized view based on the changes in 'Building'
    MERGE EquipmentPaginationView AS target
USING (
    SELECT b.Id as BuildingId,
           b.Zip As Building_Zip,
           b.City As Building_City,
           b.Short_Name As Building_Short_Name,
           b.Address As Building_Address,
           cl.OperationType
    FROM Building b
    JOIN @Changes cl ON b.Id = cl.PrimaryKeyValue
    WHERE cl.TableName = 'Building'
) AS source
ON target.Building_Id = source.BuildingId 
WHEN MATCHED
    THEN UPDATE SET 
        target.Building_Zip = CASE 
                                WHEN source.OperationType = 'D' THEN ''
                                ELSE source.Building_Zip
                              END,
        target.Building_City = CASE 
                                 WHEN source.OperationType = 'D' THEN ''
                                 ELSE source.Building_City
                               END,
        target.Building_Name = CASE 
                                 WHEN source.OperationType = 'D' THEN ''
                                 ELSE IIF(source.Building_Short_Name IS NOT NULL AND source.Building_Short_Name != '', CONCAT(source.Building_Short_Name, ', ', source.Building_Address), source.Building_Address)
                               END;

		 
	-- Update the materialized view based on the changes in 'CustomerAddress'
    MERGE EquipmentPaginationView AS target
    USING (
		
		Select Top(1) 
			[CustomerAddress].Address1  As CustomerAddress_Address1,
			[CustomerAddress].Customer_Id,
		   	(Select Top 1 OperationType from @Changes) As OperationType 
		From CustomerAddress
			Where CustomerAddress.Customer_Id = (SELECT Customer_Id FROM CustomerAddress ca
														JOIN @Changes cl ON ca.Id = cl.PrimaryKeyValue
														WHERE cl.TableName = 'CustomerAddress') AND [CustomerAddress].Type = 4
        
    ) AS source
    ON target.Customer_Id = source.Customer_Id 
    WHEN MATCHED
        THEN UPDATE SET 
            target.Customer_District_Address = CASE 
                                WHEN source.OperationType = 'D' THEN ''
                                ELSE source.CustomerAddress_Address1
                              END;

	-- Update the materialized view based on the changes in 'EquipmentRefrigerantDetail'
    MERGE EquipmentPaginationView AS target
    USING (


		Select Top(1) 
			EquipmentRefrigerantDetail.Refrigerant_Id  As Refrigerant_Id,
			Refrigerant.Name As Refrigerant_Name,
			[EquipmentRefrigerantDetail].EquipmentId,
		   	(Select Top 1 OperationType from @Changes) As OperationType 
		From EquipmentRefrigerantDetail
			LEFT JOIN Refrigerant ON EquipmentRefrigerantDetail.Refrigerant_Id = Refrigerant.Id
			Where EquipmentRefrigerantDetail.EquipmentId = (SELECT EquipmentId 
											FROM EquipmentRefrigerantDetail ca
												JOIN @Changes cl ON ca.Id = cl.PrimaryKeyValue
												WHERE cl.TableName = 'EquipmentRefrigerantDetail')
        
    ) AS source
    ON target.EquipmentId = source.EquipmentId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.Refrigerant_Name = CASE 
                                WHEN source.OperationType = 'D' THEN ''
                                ELSE source.Refrigerant_Name
                              END;

	-- Update the materialized view based on the changes in 'CustomerAddress'
    MERGE EquipmentPaginationView AS target
    USING (
		Select 
			Count(Id) As NumberOfOffers,
			OfferEquipment.Equipment_Id As OfferEquipment_EquipmentId
		from 
			OfferEquipment 
		Where 
			Equipment_Id = (SELECT Equipment_Id 
												FROM OfferEquipment oe
												JOIN @Changes cl ON oe.Id = cl.PrimaryKeyValue
												WHERE cl.TableName = 'OfferEquipment')
		GROUP BY 
			OfferEquipment.Equipment_Id 
    ) AS source
    ON target.EquipmentId = source.OfferEquipment_EquipmentId 
    WHEN MATCHED
        THEN UPDATE SET 
            target.OffersCount = source.NumberOfOffers;

	-- Update the materialized view based on the changes in 'SmsSentTrack'
    MERGE EquipmentPaginationView AS target
    USING (

		Select
			SmsSentTrack.RecordId As EquipmentId,
			SmsSentTrack.DateOn As LastSmsSent
		from SmsSentTrack Where Id = (
			Select 
				MAX(Id) AS MaxId
			from 
				SmsSentTrack 
			Where 
				ModuleId = 3 
				AND RecordId = (SELECT RecordId 
													FROM SmsSentTrack oe
													JOIN @Changes cl ON oe.Id = cl.PrimaryKeyValue
													WHERE cl.TableName = 'SmsSentTrack')
			GROUP BY 
				SmsSentTrack.RecordId)
    ) AS source
    ON target.EquipmentId = source.EquipmentId 
    WHEN MATCHED
        THEN UPDATE SET 
            target.LastSmsSent = source.LastSmsSent;

	-- Update the materialized view based on the changes in 'SmsSentTrack'
    MERGE EquipmentPaginationView AS target
    USING (

		Select
			MailSentHistory.RecordId As EquipmentId,
			MailSentHistory.SentOn As LastMailSent
		from MailSentHistory Where Id = (
			Select 
				MAX(Id) AS MaxId
			from 
				MailSentHistory 
			Where 
				ModuleId = 3 
				AND RecordId = (SELECT RecordId 
													FROM MailSentHistory oe
													JOIN @Changes cl ON oe.Id = cl.PrimaryKeyValue
													WHERE cl.TableName = 'MailSentHistory')
			GROUP BY 
				MailSentHistory.RecordId)
    ) AS source
    ON target.EquipmentId = source.EquipmentId 
    WHEN MATCHED
        THEN UPDATE SET 
            target.LastMailSent = source.LastMailSent;


	-- Update the materialized view based on the changes in 'Inspection'
    MERGE EquipmentPaginationView AS target
    USING (

		Select 
			Results2.EquipmentId,
			LastInspectionId,
			NextInspectionId,
			NextInspection.Date As NextInspectionDate,
			LastInspection.Date As LastInspectionDate,
			OperationType 

			From (Select 
					EquipmentId,
					Results.OperationType,
					(Select TOP(1) 
							[Inspection].Id 
						FROM [Inspection] 
						WHERE
							([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
							AND [Inspection].EquipmentId = EquipmentId
							Order By [Inspection].[Date] DESC) As LastInspectionId,

					(Select TOP(1)
							[Inspection].Id 
						FROM [Inspection] 
						WHERE 
							([Inspection].Status = 'not_controlled') AND [Inspection].EquipmentId = EquipmentId
							Order By [Inspection].[Date] ASC) As NextInspectionId
					From

						(SELECT EquipmentId, cl.OperationType As OperationType
											FROM Inspection ca 
												JOIN @Changes cl ON ca.Id = cl.PrimaryKeyValue
												WHERE cl.TableName = 'Inspection') As Results 
				) As Results2
				LEFT JOIN Inspection as NextInspection ON NextInspection.Id = NextInspectionId
				LEFT JOIN Inspection as LastInspection ON LastInspection.Id = LastInspectionId
        
    ) AS source
    ON target.EquipmentId = source.EquipmentId 
    WHEN MATCHED AND source.OperationType IN ('U', 'I')
        THEN UPDATE SET 
            target.ScheduledDate = source.NextInspectionDate
    WHEN MATCHED AND source.OperationType = 'D'
        THEN DELETE;

	-- Update the materialized view based on the changes in 'Order'
   -- MERGE EquipmentPaginationView AS target
   -- USING (
   --     SELECT 
			--o.Id as OrderId, 
			--o.Number as Order_Number, 
			--o.Name as Order_Name, 
			--o.Your_Reference as Order_Your_Reference, 
			--o.SharePoint_Id as Order_SharePoint_Id, 
			--o.Responsible_Id as Order_Responsible_Id, 
			--o.Participant as Order_Participant, 
			--o.ProjectLead_Id as Order_ProjectLead_Id, 
			--o.Status as Order_Status, 
			--cl.OperationType
   --     FROM [Order] o
   --     JOIN @Changes cl ON o.Id = cl.PrimaryKeyValue
   --     WHERE cl.TableName = 'Order'
   -- ) AS source
   -- ON target.Supplier_Id = source.CustomerId 
   -- WHEN MATCHED AND source.OperationType IN ('U', 'I')
   --     THEN UPDATE SET 
   --         target.RentedOrderId = source.OrderId,
   --         target.RentedOrderNumber = source.Order_Number,
   --         target.RentedOrderName = source.Order_Name,
   --         target.RentedOrderYourReference = source.Order_Your_Reference,
   --         target.RentedOrderSharepointId = source.Order_SharePoint_Id,
   --         target.RentedOrderResponsibleId = source.Order_Responsible_Id,
   --         target.RentedOrderParticipant = source.Order_Participant,
   --         target.RentedOrderProjectLead = source.Order_ProjectLead_Id,
   --         target.RentedOrderStatus = source.Order_Status,
   -- WHEN MATCHED AND source.OperationType = 'D'
   --     THEN DELETE;

	-- Clean up processed changes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;
END;