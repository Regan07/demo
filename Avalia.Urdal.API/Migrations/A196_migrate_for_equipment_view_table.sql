DECLARE @BatchSize INT = 10000;
DECLARE @Offset INT = 0;
DECLARE @TotalCount INT = (SELECT COUNT(*) FROM Equipment);

WHILE @Offset < @TotalCount
BEGIN
    INSERT INTO EquipmentPaginationView 
    (EquipmentId, Number, Agreement_Number, Barcode, 
			Serial_Number, Refrigerant_Volume, AvailableForRental, Install_Date, 
			Warrenty_Due, Hours_Per_Visit, SharePoint_Id, 
			CategoryId, Checklist_Id,
			NextService, LastService, Machine, 

			Comment, Type_Id, Location, Info, 
			IsActive, IsServiceAgreement, 
			AirVolume_Supply, AirVolume_Deduction, Customer_Id, 
			
			Building_Id, ServiceInterval, FollowUp, Year, 
			Pnr, RentalPercentage, AnsweredMessage, 
			Model_Id, Fabricate_Id, Status_Id, 
			
			Refrigerant_Name,
			-- RentedOut, RentedOrderId, 
			-- RentedOrderNumber, RentedOrderName, RentedOrderYourReference, 
			-- RentedOrderCustomerName, RentedOrderCustomerId,
			
			Building_Zip, Building_City, Building_Name,
			
			-- IsChecklistCreated 
			
			Customer_Name, Customer_Custom_Number, Customer_Phone, 
			Customer_Email, Customer_Zip, Fabricate_Name, 
			
			Model_Name, Category_Name, Type_Name, 
			Status_Name, Customer_District_Address, 
			-- LastNoteAddedAt, 
			Next_Visit, 
			EquipmentInspectionStatus, ScheduledDate,

			LastSmsSent, LastMailSent, OffersCount)
    SELECT 
            Equipment.Id AS EquipmentId,
		    Equipment.Number,
		    Equipment.Agreement_Number,
		    IIF (Equipment.Barcode is null, '', Equipment.Barcode) As Barcode,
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

            Refrigerant.Name as Refrigerant_Name,

			Building.Zip As Building_Zip,
			Building.City As Building_City,
			IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,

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
			OE.NumberOfOffers AS OffersCount

    FROM Equipment

    LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
		LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
		LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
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
    ORDER BY Equipment.Id
    OFFSET @Offset ROWS FETCH NEXT @BatchSize ROWS ONLY;

    SET @Offset = @Offset + @BatchSize;
END;
