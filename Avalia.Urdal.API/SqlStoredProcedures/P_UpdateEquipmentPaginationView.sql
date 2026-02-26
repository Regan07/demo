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
    SELECT ChangeID, TableName, OperationType, PrimaryKeyValue, ChangeTimestamp
    FROM ChangeLog
    WHERE Processed = 0 AND Purpose = 'equipment_pagination' AND
		(TableName = 'Customer' 
		OR TableName = 'Order' 
		OR TableName = 'EquipmentFabricate' 
		OR TableName = 'CustomerPriority' 
		OR TableName = 'EquipmentModel' 
		OR TableName = 'EquipmentCategory' 
		OR TableName = 'Building' 
		OR TableName = 'User' 
		OR TableName = 'Equipment' 
		OR TableName = 'EquipmentType' 
		OR TableName = 'EquipmentOwnStatusList'
		OR TableName = 'SystemConfiguration'
		);

	 -- Mark processed changes
    UPDATE ChangeLog
    SET Processed = 1
    WHERE Processed = 0 AND Purpose = 'equipment_pagination';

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
		    Equipment.CustomerReferenceNumber,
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
		    Equipment.Unit_Placement,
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
			Equipment.Swl,
			Equipment.Vin,
			Equipment.Model_Details,

			Equipment.HourMeter,
			Equipment.Daily_Checklist_Id,
			Equipment.DeactivateNotification,
			
			Equipment.EquipmentAreaId,
			EquipmentArea.Name As EquipmentAreaName,

			Equipment.ServiceContractId,
			Equipment.CustomTickbox,

			Refrigerant.Name as Refrigerant_Name,

			Building.Zip As Building_Zip,
			Building.City As Building_City,
			IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
			
			Customer.Name AS Customer_Name,
			Customer.Custom_Number AS Customer_Custom_Number,
			Customer.Phone As Customer_Phone,
			Customer.Email As Customer_Email,
			Customer.PostCode As Customer_Zip,

			Customer.Priority As CustomerPriorityId,
			CustomerPriority.Name As CustomerPriorityName,
			
			EquipmentFabricate.Name As Fabricate_Name,
			EquipmentModel.Name AS Model_Name,
			EquipmentCategory.Name AS Category_Name,
			EquipmentType.Name AS Type_Name,
			EquipmentOwnStatusList.Name AS Status_Name,
			EquipmentOwnStatusList.Color AS EquipmentOwnStatus_Color,

			Equipment.Responsible_Id,
			ResponsibleUser.Name As Responsible_Name,
			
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
		LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id AND (Equipment.Fabricate_Id IS NULL OR Equipment.Fabricate_Id = 0 OR EquipmentModel.FabricateId = Equipment.Fabricate_Id)
		LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
		LEFT JOIN CustomerPriority ON Customer.Priority = CustomerPriority.Id
		LEFT JOIN Building ON Equipment.Building_Id = Building.Id
		LEFT JOIN EquipmentArea ON Equipment.EquipmentAreaId = EquipmentArea.Id
		LEFT JOIN [USER] As ResponsibleUser ON Equipment.Responsible_Id = ResponsibleUser.Id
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
				--CASE 
				--	WHEN Inspection.Status = 'not_approved' THEN 1
				--	WHEN Inspection.Status = 'not_controlled' THEN 2
				--	ELSE 3
				--END,
				--CASE 
				--	WHEN Inspection.Status IN ('repaired_approved', 'approved') THEN 0
				--	ELSE 1
				--END,
				Inspection.Date DESC
			)
		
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
			Target.CustomerReferenceNumber = Source.CustomerReferenceNumber,
			Target.Barcode = IIF(Source.Barcode is not null, Source.Barcode,  ''),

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
			Target.Unit_Placement = Source.Unit_Placement,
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
			Target.Swl = Source.Swl,
			Target.Vin = Source.Vin,
			Target.Model_Details = Source.Model_Details,
			Target.Status_Id = Source.Status_Id,

			Target.HourMeter = Source.HourMeter,
			Target.Daily_Checklist_Id = Source.Daily_Checklist_Id,
			Target.DeactivateNotification = Source.DeactivateNotification,

			Target.Refrigerant_Name = Source.Refrigerant_Name,
			
			Target.Building_Name = Source.Building_Name,
			Target.Building_City = Source.Building_City,
			Target.Building_Zip = Source.Building_Zip,

			Target.Customer_Name = Source.Customer_Name,
			Target.Customer_Custom_Number = Source.Customer_Custom_Number,
			Target.Customer_Phone = Source.Customer_Phone,
			Target.Customer_Email = Source.Customer_Email,
			Target.Customer_Zip = Source.Customer_Zip,

			Target.CustomerPriorityName = Source.CustomerPriorityName,
			Target.CustomerPriorityId = Source.CustomerPriorityId,
			
			Target.Fabricate_Name = Source.Fabricate_Name,
			Target.Model_Name = Source.Model_Name,
			Target.Category_Name = Source.Category_Name,
			Target.Type_Name = Source.Type_Name,
			Target.Status_Name = Source.Status_Name,
			Target.EquipmentOwnStatus_Color = Source.EquipmentOwnStatus_Color,

			Target.EquipmentAreaId = Source.EquipmentAreaId,
			Target.EquipmentAreaName = Source.EquipmentAreaName,

			Target.ServiceContractId = Source.ServiceContractId,
			Target.CustomTickbox = Source.CustomTickbox,

			Target.Responsible_Name = Source.Responsible_Name,
			Target.Responsible_Id = Source.Responsible_Id,

			Target.LastNoteAddedAt = Source.LastNoteAddedAt,
			Target.Customer_District_Address = Source.Customer_District_Address,
			--Target.Next_Visit = Source.Next_Visit,
			
			--Target.EquipmentInspectionStatus = Source.EquipmentInspectionStatus,
			--Target.ScheduledDate = Source.ScheduledDate,

			Target.LastSmsSent = Source.LastSmsSent,
			Target.LastMailSent = Source.LastMailSent,
			Target.OffersCount = Source.OffersCount

	WHEN NOT MATCHED BY TARGET
		THEN INSERT (
			EquipmentId, Number, Agreement_Number, CustomerReferenceNumber, Barcode, 
			Serial_Number, Refrigerant_Volume, AvailableForRental, Install_Date, 
			Warrenty_Due, Hours_Per_Visit, SharePoint_Id, 
			CategoryId, Checklist_Id, Machine, Comment,
			
			Type_Id, Location, Info, 
			IsActive, IsServiceAgreement, Unit_Placement,
			AirVolume_Supply, AirVolume_Deduction, Customer_Id, 
			
			Building_Id, FollowUp, Year, 
			Pnr, RentalPercentage, AnsweredMessage, 
			Model_Id, Fabricate_Id, Swl, Vin, Model_Details, Status_Id, 

			HourMeter, Daily_Checklist_Id, DeactivateNotification,

			Refrigerant_Name, EquipmentAreaId, EquipmentAreaName, 
			Responsible_Id, Responsible_Name, ServiceContractId, CustomTickbox,
			
			Building_Zip, Building_City, Building_Name,
			
			Customer_Name, Customer_Custom_Number, Customer_Phone, 
			Customer_Email, Customer_Zip, CustomerPriorityName, CustomerPriorityId,
			
			Fabricate_Name,  Model_Name, Category_Name, Type_Name, 
			Status_Name, EquipmentOwnStatus_Color, 
			LastNoteAddedAt, Customer_District_Address, 

			LastSmsSent, LastMailSent, OffersCount
		)
		VALUES (
			Source.EquipmentId, Source.Number, Source.Agreement_Number, Source.CustomerReferenceNumber, IIF(Source.Barcode is not null, Source.Barcode,  ''), 
			Source.Serial_Number, Source.Refrigerant_Volume, Source.AvailableForRental, Source.Install_Date, 
			Source.Warrenty_Due, Source.Hours_Per_Visit, Source.SharePoint_Id, 
			Source.CategoryId, Source.Checklist_Id, Source.Machine, Comment,
			
			Source.Type_Id, Source.Location, Source.Info, 
			Source.IsActive, Source.IsServiceAgreement,  Source.Unit_Placement,
			Source.AirVolume_Supply, Source.AirVolume_Deduction, Source.Customer_Id, 
			
			Source.Building_Id, Source.FollowUp, Source.Year, 
			Source.Pnr, Source.RentalPercentage, Source.AnsweredMessage, 
			Source.Model_Id, Source.Fabricate_Id, Source.Swl, Source.Vin, Source.Model_Details, Source.Status_Id,

			Source.HourMeter, Source.Daily_Checklist_Id, Source.DeactivateNotification,

			Source.Refrigerant_Name, Source.EquipmentAreaId, Source.EquipmentAreaName, 
			Source.Responsible_Id, Source.Responsible_Name, Source.ServiceContractId, Source.CustomTickbox,
			Source.Building_Zip,  Source.Building_City, Source.Building_Name, 

			Source.Customer_Name, Source.Customer_Custom_Number, Source.Customer_Phone, 
			Source.Customer_Email, Source.Customer_Zip, Source.CustomerPriorityName, Source.CustomerPriorityId,
			
			Source.Fabricate_Name,  Source.Model_Name, Source.Category_Name, Source.Type_Name, 
			Source.Status_Name, Source.EquipmentOwnStatus_Color, 
			Source.LastNoteAddedAt, Source.Customer_District_Address, 

			Source.LastSmsSent, Source.LastMailSent, Source.OffersCount
		);

	MERGE EquipmentPaginationView AS Target
	USING (
		SELECT 
			cl.PrimaryKeyValue AS EquipmentId,
			cl.OperationType AS OperationType
		FROM @DeleteChanges cl
		WHERE cl.TableName = 'Equipment'
	) AS Source
	ON Target.EquipmentId = Source.EquipmentId
	WHEN MATCHED AND Source.OperationType = 'D'
		THEN DELETE;

	-- Update the materialized view based on the changes in 'Responsible'
   UPDATE target
			SET target.Responsible_Name = CASE 
										   -- Set the new Responsible_Name when OperationType is 'U' or 'I'
										   WHEN source.OperationType IN ('U', 'I') THEN source.Responsible_Name
										   -- Reset EquipmentAreaName to an empty string when OperationType is 'D'
										   ELSE ''
										END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					r.Id AS Responsible_Id,
					r.Name AS Responsible_Name,
					cl.OperationType
				FROM [User] r
				JOIN @Changes cl ON r.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'User'
			) AS source ON target.Responsible_Id = source.Responsible_Id;


	-- Update the materialized view based on the changes in 'EquipmentFabricate'
   UPDATE target
			SET target.EquipmentAreaName = CASE 
										   -- Set the new EquipmentAreaName when OperationType is 'U' or 'I'
										   WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentAreaName
										   -- Reset EquipmentAreaName to an empty string when OperationType is 'D'
										   ELSE ''
										END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					ea.Id AS EquipmentAreaId,
					ea.Name AS EquipmentAreaName,
					cl.OperationType
				FROM EquipmentArea ea
				JOIN @Changes cl ON ea.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentArea'
			) AS source ON target.EquipmentAreaId = source.EquipmentAreaId;
        
	-- Update the materialized view based on the changes in 'EquipmentFabricate'
   UPDATE target
			SET target.Fabricate_Name = CASE 
										   -- Set the new Fabricate_Name when OperationType is 'U' or 'I'
										   WHEN source.OperationType IN ('U', 'I') THEN source.Fabricate_Name
										   -- Reset Fabricate_Name to an empty string when OperationType is 'D'
										   ELSE ''
										END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					ef.Id AS EquipmentFabricateId,
					ef.Name AS Fabricate_Name,
					cl.OperationType
				FROM EquipmentFabricate ef
				JOIN @Changes cl ON ef.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentFabricate'
			) AS source ON target.Fabricate_Id = source.EquipmentFabricateId;

	-- Update the materialized view based on the changes in 'EquipmentModel'
    UPDATE target
			SET target.Model_Name = CASE 
										-- Set the new Model_Name when OperationType is 'U' or 'I'
										WHEN source.OperationType IN ('U', 'I') THEN source.Model_Name
										-- Reset Model_Name to an empty string when OperationType is 'D'
										ELSE ''
									END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					em.Id AS EquipmentModelId,
					em.Name AS Model_Name,
					cl.OperationType
				FROM EquipmentModel em
				JOIN @Changes cl ON em.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentModel'
			) AS source ON target.Model_Id = source.EquipmentModelId;

	-- Update the materialized view based on the changes in 'EquipmentCategory'
    UPDATE target
			SET target.Category_Name = CASE 
										 -- Set the new Category_Name when OperationType is 'U' or 'I'
										 WHEN source.OperationType IN ('U', 'I') THEN source.Category_Name
										 -- Reset Category_Name to an empty string when OperationType is 'D'
										 ELSE ''
									  END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					ec.Id AS EquipmentCategoryId,
					ec.Name AS Category_Name,
					cl.OperationType
				FROM EquipmentCategory ec
				JOIN @Changes cl ON ec.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentCategory'
			) AS source ON target.CategoryId = source.EquipmentCategoryId;

	-- Update the materialized view based on the changes in 'EquipmentOwnStatusList'
   UPDATE target
			SET target.Status_Name = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.Status_Name 
										ELSE ''
									 END,
			target.EquipmentOwnStatus_Color = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.EquipmentOwnStatus_Color 
										ELSE ''
									 END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					eos.Id AS EquipmentOwnStatusListId,
					eos.Color AS EquipmentOwnStatus_Color,
					eos.Name AS Status_Name,
					cl.OperationType
				FROM EquipmentOwnStatusList eos
				JOIN @Changes cl ON eos.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentOwnStatusList'
			) AS source ON target.Status_Id = source.EquipmentOwnStatusListId;

	-- Update the materialized view based on the changes in 'EquipmentType'
    UPDATE target
			SET target.Type_Name = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.Type_Name 
										ELSE ''
									 END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					et.Id AS EquipmentTypeId,
					et.Name AS Type_Name,
					cl.OperationType
				FROM EquipmentType et
				JOIN @Changes cl ON et.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'EquipmentType'
			) AS source ON target.Type_Id = source.EquipmentTypeId;


	-- Update the materialized view based on the changes in 'Customer'
    UPDATE target
				SET target.Customer_Name = CASE 
											  WHEN source.OperationType IN ('U', 'I') THEN source.Customer_Name
											  ELSE ''
										   END,
					target.Customer_Custom_Number = CASE 
													  WHEN source.OperationType IN ('U', 'I') THEN source.Customer_Custom_Number 
													  ELSE ''
												   END,
					target.Customer_Phone = CASE 
											  WHEN source.OperationType IN ('U', 'I') THEN source.Customer_Phone 
											  ELSE ''
										   END,
					target.Customer_Email = CASE 
											  WHEN source.OperationType IN ('U', 'I') THEN source.Customer_Email 
											  ELSE ''
										   END,
					target.Customer_Zip = CASE 
											WHEN source.OperationType IN ('U', 'I') THEN source.Customer_PostCode 
											ELSE ''
										 END,
					target.CustomerPriorityId = CASE 
											WHEN source.OperationType IN ('U', 'I') THEN source.CustomerPriorityId 
											ELSE null
										END,
					target.CustomerPriorityName = CASE 
											WHEN source.OperationType IN ('U', 'I') THEN source.CustomerPriorityName 
											ELSE null
										 END
				FROM EquipmentPaginationView AS target
				JOIN (
					SELECT 
						c.Id AS CustomerId, 
						c.Name AS Customer_Name, 
						c.Custom_Number AS Customer_Custom_Number, 
						c.Phone AS Customer_Phone, 
						c.Email AS Customer_Email, 
						c.[Priority] AS CustomerPriorityId, 
						CustomerPriority.Name As CustomerPriorityName,
						c.PostCode AS Customer_PostCode, 
						cl.OperationType
					FROM Customer c
					JOIN @Changes cl ON c.Id = cl.PrimaryKeyValue
					LEFT JOIN CustomerPriority ON CustomerPriority.Id = c.[Priority]
					WHERE cl.TableName = 'Customer'
				) AS source ON target.Customer_Id = source.CustomerId;

	-- Update the materialized view based on the changes in 'EquipmentType'
    UPDATE target
			SET target.CustomerPriorityName = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.PriorityName 
										ELSE ''
									 END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					cp.Id AS CustomerPriorityId,
					cp.Name AS PriorityName,
					cl.OperationType
				FROM CustomerPriority cp
				JOIN @Changes cl ON cp.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'CustomerPriority'
			) AS source ON target.CustomerPriorityId = source.CustomerPriorityId;


	-- Update the materialized view based on the changes in 'Building'
    UPDATE target
			SET target.Building_Zip = CASE 
										WHEN source.OperationType IN ('U', 'I') THEN source.Building_Zip 
										ELSE ''
									  END,
				target.Building_City = CASE 
										 WHEN source.OperationType IN ('U', 'I') THEN source.Building_City 
										 ELSE ''
									   END,
				target.Building_Name = CASE
										 WHEN source.OperationType IN ('U', 'I') THEN 
										   IIF(source.Building_Short_Name IS NOT NULL AND source.Building_Short_Name != '', 
											   CONCAT(source.Building_Short_Name, ', ', source.Building_Address), 
											   source.Building_Address)
										 ELSE ''
									   END
			FROM EquipmentPaginationView AS target
			JOIN (
				SELECT 
					b.Id AS BuildingId,
					b.Zip AS Building_Zip,
					b.City AS Building_City,
					b.Short_Name AS Building_Short_Name,
					b.Address AS Building_Address,
					cl.OperationType
				FROM Building b
				JOIN @Changes cl ON b.Id = cl.PrimaryKeyValue
				WHERE cl.TableName = 'Building'
			) AS source ON target.Building_Id = source.BuildingId;

		 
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
    WHEN MATCHED THEN
        UPDATE SET 
            target.Customer_District_Address = CASE 
                                 WHEN source.OperationType IN ('U', 'I') THEN source.CustomerAddress_Address1 
                                 ELSE ''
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
                                 WHEN source.OperationType IN ('U', 'I') THEN source.Refrigerant_Name 
                                 ELSE ''
                               END;


	-- Clean up processed changes
    DELETE FROM ChangeLog WHERE ChangeTimestamp < DATEADD(MINUTE, -5, GETDATE()) AND Processed = 1;
END;