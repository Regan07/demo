CREATE OR ALTER  PROCEDURE [dbo].[P_PaginateModuleChecklists]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
	@user_id int,
	@customerId int,
	@module int, -- 0: Global, others check module id constant in api
	@categoryIds NVARCHAR(max),
    @periodIds NVARCHAR(max),
	@status	int, -- -1 - all, 1 - not completed, 2- completed
	@inspectionType	int, -- -1 - all, 1 - yearly, 2- daily
	@createdByIds NVARCHAR(max),
    @updatedByIds NVARCHAR(max),
	@assignedToIds NVARCHAR(max),
	-- created date
	@created_from datetime,
	@created_till datetime,
	-- updated date
	@updated_from datetime,
	@updated_till datetime,
	--deadline date
	@deadline_from datetime,
	@deadline_till datetime,
	-- checklist by module
	@module_record_id int, -- order_id, inspection_id, equipment_id
	@module_checklist_id int, -- orderChecklistId, inspectionChecklistid, equipmentChecklsitId
	@fromCustomerPortal int,
	@userId int,
	@checklistTemplateIds NVARCHAR(max),
	@controlTypeIds NVARCHAR(max),
	@inspectionFilterApplied int,
	@inspectionIds NVARCHAR(max)

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	 -- Construct the dynamic SQL query
	DECLARE @SqlQuery NVARCHAR(MAX)
 
	SET @SqlQuery = N'
    -- Insert statements for procedure here
	Select 
		Results2.*,
		[Customer].Name  As Customer_Name
		from 
	(select  Results.Id, 
		Results.ChecklistModule, 
		Results.Checklist_Id, 
		Results.Form_Id, 
		Results.Status,
		Results.SharePoint_Id,
		Results.AzureSharePath,
		Results.Name, 
		Results.IncludeFillAndDrain,
		Results.HasOpenDeviation,
		Results.ChecklistProgressPercentage,
		Results.ShowWarningForOverview,
		Results.OrderOverviewProducts,
		Results.NameEdited,
		Results.Created_On,
		Results.Created_By,
		Results.Updated_On,
		Results.Updated_By,
		Results.Created_By_CertificateNumber,
		Results.DeviationId,
		Results.Checklist_Template_Id,
		Results.Order_Id,
		Results.Offer_Id,
		Results.Equipment_Id,
		Results.Inspection_Id,
		Results.Inspection_Status,
		Results.IsInspectionFinalized,
		Results.MachineServiceRadioStatus,
		Results.Category_Id,
		Results.Period_Id,
		Results.Assigned_To,
		Results.Deadline_Date,
		Results.DrainFill_DrainQty,
		Results.DrainFill_FillQty,
		Results.DrainFill_DrainProductNumber,
		Results.DrainFill_FillProductNumber,
		Results.ControlTypeId,
		Results.LastInspected,
		Results.NextInspection,
		Deviation.AutoNumber as DeviationNumber,
		Deviation.Title as DeviationTitle,
		CreatedByUser.Name as Created_By_Name,
		CreatedByUser.Initial as Created_By_Initial,
		UpdatedByUser.Name as Updated_By_Name,
		UpdatedByUser.Initial as Updated_By_Initial,
		AssignedToUser.Name as Assigned_To_Name,
		[ChecklistCategory].Name as Category_Name,
		[ChecklistPeriod].Name as Period_Name,
		[CheckList].PdfTemplatePath as PdfTemplatePath,
		[CheckList].IsMachineServiceChecklist as IsMachineServiceChecklist,
		[CheckList].ChecklistHeader as ChecklistHeader,
		[CheckList].ChecklistFooter as ChecklistFooter,
		[CheckList].IsBlikraComponent as IsBlikraComponent,
		[CheckList].UpdateOrderOverview as UpdateOrderOverview,
		[CheckList].IsManualSave as IsManualSave,
		[CheckList].AllowCustomizedChecklistDownloadName,
		[CheckList].CustomizedChecklistDownloadName,
		[CheckList].ShowCompleteActionOnInspection,
		[CheckList].EnableVersion,
		[CheckList].VersionDate,
		[CheckList].VersionNumber,
		[CheckList].VersionDocumentNumber,
		[CheckList].CertificateNumber,
		[CheckList].AllowFlexibleHeaderAndFooter,
		[CheckList].CheckPointLabels,
		[CheckList].HeaderId,
		[CheckList].FooterId,
		[CheckList].CertificateId,
		[SystemCertificate].CertificateLogo,
		[CheckList].IsPdfLandscape,
		[Equipment].Machine as Equipment_Name,
		[Equipment].Info as Equipment_Info,
		[Equipment].Pnr as Equipment_Pnr,
		[Equipment].Number as Equipment_Number,
		[Equipment].Serial_Number as Equipment_Serial_Number,
		[Equipment].Barcode as Equipment_Barcode,
		[Equipment].SharePoint_Id as Equipment_SharePoint_Id,
		[Equipment].HourMeter as Equipment_HourMeter,
		[EquipmentModel].Name as Equipment_Model_Name,
		[EquipmentFabricate].Name as Equipment_Fabricate_Name,
		CASE 
			WHEN Results.ChecklistModule = 1 THEN [Order].CustomerId
			WHEN Results.ChecklistModule = 2 THEN Results.Customer_Id
			WHEN Results.ChecklistModule = 3 THEN [Equipment].Customer_Id
			WHEN Results.ChecklistModule = 4 THEN [Offer].Customer_Id
			ELSE 0
		END AS Customer_Id,
		[Order].Name AS Order_Name,
		[Order].Number AS Order_Number,
		[Offer].Name AS Offer_Name,
		[Offer].Number AS Offer_Number,
		IIF (Order_Id is not null and Order_Id > 0, 
						(IIF([Order].Responsible_Id = @user_id, 1, 
							IIF([Order].ProjectLead_Id = @user_id, 1,
								IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), '','')), 1, 0)
						))),
						(IIF (Offer_Id is not null and Order_Id > 0, IIF([Offer].ProjectLead_Id = @user_id, 1, 0), 0))) as Is_User_Included_In_Order,
		count(*) over() as Total
		from (
				SELECT 
					OrderChecklist.Id, 
					1 as ChecklistModule, 
					OrderChecklist.Checklist_Id, 
					OrderChecklist.Form_Id, 
					OrderChecklist.Status,
					OrderChecklist.SharePoint_Id,
					OrderChecklist.AzureSharePath,
					OrderChecklist.Name, 
					OrderChecklist.IncludeFillAndDrain,
					OrderChecklist.HasOpenDeviation,
					OrderChecklist.ChecklistProgressPercentage,
					OrderChecklist.ShowWarningForOverview,
					OrderChecklist.OrderOverviewProducts,
					OrderChecklist.NameEdited,
					OrderChecklist.Created_On,
					OrderChecklist.Created_By,
					OrderChecklist.Updated_On,
					OrderChecklist.Updated_By,
					OrderChecklist.Created_By_CertificateNumber,
					OrderChecklist.DeviationId,
					OrderChecklist.Checklist_Template_Id,
					OrderChecklist.Order_Id,
					0 as Offer_Id,
					0 as Equipment_Id,
					0 as Inspection_Id,
					0 as Customer_Id,
					'''' as Inspection_Status,
					NULL as IsInspectionFinalized,
					0 as Category_Id,
					0 as Period_Id,
					0 as Assigned_To,
					NULL as Deadline_Date,
					OrderChecklist.MachineServiceRadioStatus,
					
					0 as DrainFill_DrainQty,
					0 as DrainFill_FillQty,
					'''' as DrainFill_DrainProductNumber,
					'''' as DrainFill_FillProductNumber,
					0 as ControlTypeId,
					NULL as LastInspected,
					NULL as NextInspection

					FROM OrderChecklist
					where (@module = 0 OR @module = 1 AND ((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = OrderChecklist.Order_Id))
 
				UNION ALL
				SELECT 
					OfferChecklist.Id, 
					4 as ChecklistModule,
					OfferChecklist.Checklist_Id, 
					OfferChecklist.Form_Id, 
					OfferChecklist.Status,
					OfferChecklist.SharePoint_Id,
					OfferChecklist.AzureSharePath,
					OfferChecklist.Name, 
					OfferChecklist.IncludeFillAndDrain,
					OfferChecklist.HasOpenDeviation,
					OfferChecklist.ChecklistProgressPercentage,
					OfferChecklist.ShowWarningForOverview,
					OfferChecklist.OrderOverviewProducts,
					OfferChecklist.NameEdited,
					OfferChecklist.Created_On,
					OfferChecklist.Created_By,
					OfferChecklist.Updated_On,
					OfferChecklist.Updated_By,
					OfferChecklist.Created_By_CertificateNumber,
					OfferChecklist.DeviationId,
					OfferChecklist.Checklist_Template_Id,
					0 as Order_Id,
					OfferChecklist.Offer_Id,
					0 as Equipment_Id,
					0 as Inspection_Id,
					0 as Customer_Id,
					'''' as Inspection_Status,
					NULL as IsInspectionFinalized,
					0 as Category_Id,
					0 as Period_Id,
					0 as Assigned_To,
					NULL as Deadline_Date,
					OfferChecklist.MachineServiceRadioStatus,
					0 as DrainFill_DrainQty,
					0 as DrainFill_FillQty,
					'''' as DrainFill_DrainProductNumber,
					'''' as DrainFill_FillProductNumber,
					0 as ControlTypeId,
					NULL as LastInspected,
					NULL as NextInspection

					FROM OfferChecklist
					where (@module = 0 OR @module = 4 AND ((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = OfferChecklist.Offer_Id))
 
				UNION ALL
 
				SELECT 
					EquipmentChecklist.Id, 
					3 as ChecklistModule, 
					EquipmentChecklist.Checklist_Id, 
					EquipmentChecklist.Form_Id, 
					EquipmentChecklist.Status,
					EquipmentChecklist.SharePoint_Id,
					EquipmentChecklist.AzureSharePath,
					EquipmentChecklist.Name, 
					EquipmentChecklist.IncludeFillAndDrain,
					EquipmentChecklist.HasOpenDeviation,
					EquipmentChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'''' as OrderOverviewProducts,
					EquipmentChecklist.NameEdited,
					EquipmentChecklist.Created_On,
					EquipmentChecklist.Created_By,
					EquipmentChecklist.Updated_On,
					EquipmentChecklist.Updated_By,
					EquipmentChecklist.Created_By_CertificateNumber,
					EquipmentChecklist.DeviationId,
					EquipmentChecklist.Checklist_Template_Id,
					EquipmentChecklist.Order_Id,
					EquipmentChecklist.Offer_Id,
					EquipmentChecklist.Equipment_Id,
					0 as Inspection_Id,
					0 as Customer_Id,
					'''' as Inspection_Status,
					NULL as IsInspectionFinalized,
					0 as Category_Id,
					0 as Period_Id,
					0 as Assigned_To,
					NULL as Deadline_Date,
					EquipmentChecklist.MachineServiceRadioStatus,
					[DrainFill].DrainQty as DrainFill_DrainQty,
					[DrainFill].FillQty as DrainFill_FillQty,
					DrainProduct.Number as DrainFill_DrainProductNumber,
					FillProduct.Number as DrainFill_FillProductNumber,
					0 as ControlTypeId,
					NULL as LastInspected,
					NULL as NextInspection

					FROM EquipmentChecklist
					OUTER APPLY (SELECT TOP 1 * FROM DrainFill WHERE DrainFill.ChecklistId = EquipmentChecklist.Id AND DrainFill.[ModuleId] = 3 ORDER BY DrainFill.Id) DrainFill
					LEFT JOIN [Product] as DrainProduct on DrainProduct.Id = [DrainFill].DrainProductId
					LEFT JOIN [Product] as FillProduct on FillProduct.Id = [DrainFill].FillProductId
					where (@module = 0 OR
						(@module = 3 AND 
							((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = EquipmentChecklist.Equipment_Id)) OR
						(@module = 1 AND
							(Equipment_Id IN (SELECT Equipment_Id FROM [OrderEquipment] Where Order_Id = @module_record_id)
							AND (EquipmentChecklist.Order_Id = 0 OR EquipmentChecklist.Order_Id = @module_record_id))) OR
						(@module = 4 AND 
							(Equipment_Id IN (SELECT Equipment_Id FROM [OfferEquipment] Where Offer_Id = @module_record_id)
							AND (EquipmentChecklist.Offer_Id = 0 OR EquipmentChecklist.Offer_Id = @module_record_id)))
					)
 
				UNION ALL
				SELECT 
					HseChecklist.Id, 
					11 as ChecklistModule, 
					HseChecklist.Checklist_Id, 
					HseChecklist.Form_Id, 
					HseChecklist.Status,
					HseChecklist.SharePoint_Id,
					HseChecklist.AzureSharePath,
					HseChecklist.Name, 
					HseChecklist.IncludeFillAndDrain,
					HseChecklist.HasOpenDeviation,
					HseChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'''' as OrderOverviewProducts,
					HseChecklist.NameEdited,
					HseChecklist.Created_On,
					HseChecklist.Created_By,
					HseChecklist.Updated_On,
					HseChecklist.Updated_By,
					HseChecklist.Created_By_CertificateNumber,
					HseChecklist.DeviationId,
					HseChecklist.Checklist_Template_Id,
					0 as Order_Id,
					0 as Offer_Id,
					0 as Equipment_Id,
					0 as Inspection_Id,
					0 as Customer_Id,
					'''' as Inspection_Status,
					NULL as IsInspectionFinalized,
					HseChecklist.Category_Id,
					HseChecklist.Period_Id,
					HseChecklist.Assigned_To,
					HseChecklist.Deadline_Date,
					HseChecklist.MachineServiceRadioStatus,
					0 as DrainFill_DrainQty,
					0 as DrainFill_FillQty,
					'''' as DrainFill_DrainProductNumber,
					'''' as DrainFill_FillProductNumber,
					0 as ControlTypeId,
					NULL as LastInspected,
					NULL as NextInspection

					FROM HseChecklist
					where (@module = 11)
 
				UNION ALL
				SELECT 
					CustomerChecklist.Id, 
					2 as ChecklistModule, 
					CustomerChecklist.Checklist_Id, 
					CustomerChecklist.Form_Id, 
					CustomerChecklist.Status,
					CustomerChecklist.SharePoint_Id,
					CustomerChecklist.AzureSharePath,
					CustomerChecklist.Name, 
					CustomerChecklist.IncludeFillAndDrain,
					CustomerChecklist.HasOpenDeviation,
					CustomerChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'''' as OrderOverviewProducts,
					CustomerChecklist.NameEdited,
					CustomerChecklist.Created_On,
					CustomerChecklist.Created_By,
					CustomerChecklist.Updated_On,
					CustomerChecklist.Updated_By,
					CustomerChecklist.Created_By_CertificateNumber,
					CustomerChecklist.DeviationId,
					CustomerChecklist.Checklist_Template_Id,
					0 as Order_Id,
					0 as Offer_Id,
					0 as Equipment_Id,
					0 as Inspection_Id,
					CustomerChecklist.Customer_Id as Customer_Id,
					'''' as Inspection_Status,
					NULL as IsInspectionFinalized,
					0 as Category_Id,
					0 as Period_Id,
					0 as Assigned_To,
					NULL as Deadline_Date,
					CustomerChecklist.MachineServiceRadioStatus,
					0 as DrainFill_DrainQty,
					0 as DrainFill_FillQty,
					'''' as DrainFill_DrainProductNumber,
					'''' as DrainFill_FillProductNumber,
					0 as ControlTypeId,
					NULL as LastInspected,
					NULL as NextInspection

					FROM CustomerChecklist
					where (@module = 0 OR @module = 2 AND ((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = CustomerChecklist.Customer_Id))
 
				UNION ALL
				SELECT 
					InspectionChecklist.Id, 
					20 as ChecklistModule, 
					InspectionChecklist.Checklist_Id, 
					InspectionChecklist.Form_Id, 
					InspectionChecklist.Status,
					InspectionChecklist.SharePoint_Id,
					InspectionChecklist.AzureSharePath,
					InspectionChecklist.Name, 
					InspectionChecklist.IncludeFillAndDrain as IncludeFillAndDrain,
					0 as HasOpenDeviation,
					InspectionChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'''' as OrderOverviewProducts,
					InspectionChecklist.NameEdited,
					InspectionChecklist.Created_On,
					InspectionChecklist.Created_By,
					InspectionChecklist.Updated_On,
					InspectionChecklist.Updated_By,
					InspectionChecklist.Created_By_CertificateNumber,
					0 as DeviationId,
					InspectionChecklist.Checklist_Template_Id,
					0 as Order_Id,
					0 as Offer_Id,
					Inspection.EquipmentId as Equipment_Id,
					InspectionChecklist.Inspection_Id,
					0 as Customer_Id,
					Inspection.Status as Inspection_Status,
					Inspection.isFinalized as IsInspectionFinalized,
					0 as Category_Id,
					0 as Period_Id,
					0 as Assigned_To,
					NULL as Deadline_Date,
					InspectionChecklist.MachineServiceRadioStatus,
					[DrainFill].DrainQty as DrainFill_DrainQty,
					[DrainFill].FillQty as DrainFill_FillQty,
					DrainProduct.Number as DrainFill_DrainProductNumber,
					FillProduct.Number as DrainFill_FillProductNumber,
					Inspection.TypeId as ControlTypeId,
					Inspection.Date as LastInspected,
					Inspection.NextInspection as NextInspection

					FROM InspectionChecklist
					LEFT JOIN SystemConfiguration as sysConfig on sysConfig.Id != 0
					LEFT JOIN Inspection on Inspection.Id = InspectionChecklist.Inspection_Id
					OUTER APPLY (SELECT TOP 1 * FROM DrainFill WHERE DrainFill.ChecklistId = InspectionChecklist.Id AND DrainFill.[ModuleId] = 20 ORDER BY DrainFill.Id) DrainFill
					LEFT JOIN [Product] as DrainProduct on DrainProduct.Id = [DrainFill].DrainProductId
					LEFT JOIN [Product] as FillProduct on FillProduct.Id = [DrainFill].FillProductId
					where (
						@module = 0
						OR (@module = 20 AND ((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = InspectionChecklist.Inspection_Id))
						OR (@module = 3 AND sysConfig.InspectionBy = ''default_inspection'' AND ((@module_record_id is null OR @module_record_id = 0) OR @module_record_id = (Select Equipment.Id From Equipment where Equipment.Id = Inspection.EquipmentId)))
					)
				)
 
			As Results
			LEFT JOIN [User] as CreatedByUser on CreatedByUser.Id = Results.Created_By
			LEFT JOIN [User] as UpdatedByUser on UpdatedByUser.Id = Results.Updated_By
			LEFT JOIN [User] as AssignedToUser on AssignedToUser.Id = Results.Assigned_To
			LEFT JOIN [Event] as Deviation on Deviation.Id = Results.DeviationId
			LEFT JOIN [CheckList] on [CheckList].Id = Results.Checklist_Template_Id
			LEFT JOIN [SystemCertificate] on [SystemCertificate].Id = [CheckList].CertificateId
			LEFT JOIN [Order] on [Order].Id = Results.Order_Id
			LEFT JOIN [Offer] on [Offer].Id = Results.Offer_Id
			LEFT JOIN [Equipment] on [Equipment].Id = Results.Equipment_Id
			
			LEFT JOIN [EquipmentModel] on [EquipmentModel].Id = [Equipment].Model_Id
			LEFT JOIN [EquipmentFabricate] on [EquipmentFabricate].Id = [Equipment].Fabricate_Id
			LEFT JOIN [ChecklistCategory] on ChecklistCategory.Id = Results.Category_Id
			LEFT JOIN [ChecklistPeriod] on ChecklistPeriod.Id = Results.Period_Id
			WHERE
			(
				Results.Name LIKE ''%''+@search+''%''
				AND (@categoryIds = '''' OR (Results.Category_Id IN (SELECT value FROM OPENJSON(@categoryIds)))) -- category filter
				AND (@periodIds = '''' OR (Results.Period_Id IN (SELECT value FROM OPENJSON(@periodIds)))) -- period filter
				AND ((@status = -1) OR (@status = 1 AND (Results.[Status] = 1 OR Results.[Status] = 0 OR Results.[Status] is null)) OR (@status = 2 AND Results.[Status] = 2)) -- status filter

				AND ((@inspectionType = -1) OR (@inspectionType = 1 AND Results.ChecklistModule = 20) OR (@inspectionType = 2 AND [Equipment].Daily_Checklist_Id = Results.Checklist_Template_Id)) -- status filter

				AND (@module_checklist_id = 0
						OR (@module = Results.ChecklistModule AND @module_checklist_id = Results.Id))

				AND (@fromCustomerPortal = 0 
						OR (Results.Status = 2 OR Results.Created_By = @userId))
				
				AND (@createdByIds = '''' OR (Results.Created_By IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
				AND (@updatedByIds = '''' OR (Results.Updated_By IN (SELECT value FROM OPENJSON(@updatedByIds)))) -- updated by filter
				AND (@assignedToIds = '''' OR (Results.Assigned_To IN (SELECT value FROM OPENJSON(@assignedToIds)))) -- assigned to by filter
				AND ((@created_from = CAST(''1753-01-01 00:00:00.000'' AS DATETIME) AND @created_till = CAST(''9999-12-31 23:59:59'' AS DATETIME)) OR (Results.Created_On >= @created_from AND Results.Created_On <= @created_till))
				AND ((@updated_from = CAST(''1753-01-01 00:00:00.000'' AS DATETIME) AND @updated_till = CAST(''9999-12-31 23:59:59'' AS DATETIME)) OR (Results.Updated_On >= @updated_from AND Results.Updated_On <= @updated_till))
				AND (((@deadline_from = CAST(''1753-01-01 00:00:00.000'' AS DATETIME) AND @deadline_till = CAST(''9999-12-31 23:59:59'' AS DATETIME)) OR (Results.Deadline_Date >= @deadline_from AND Results.Deadline_Date <= @deadline_till)) OR @module != 11)
				AND (@checklistTemplateIds = '''' OR (Results.Checklist_Template_Id IN (SELECT value FROM OPENJSON(@checklistTemplateIds)))) -- checklist_template_id filter
			)
		)
		AS Results2
		LEFT JOIN [Customer] on [Customer].Id = Results2.Customer_Id
		Where 
			(@customerId = 0 OR Results2.Customer_Id = @customerId)
			AND (@controlTypeIds = '''' OR Results2.ControlTypeId In (SELECT value FROM OPENJSON(@controlTypeIds)))
			AND (@inspectionFilterApplied = 0 OR (@inspectionFilterApplied = 1 AND Results2.Inspection_Id In (SELECT value FROM OPENJSON(@inspectionIds))))
		ORDER BY ' + QUOTENAME(@sortcolumn) + N' ' + @sortOrder + N'
		OFFSET @offset ROWS  
		FETCH NEXT @limit ROWS ONLY'
 
	EXEC sp_executesql @SqlQuery, 
    N'@offset int, @limit int, @search NVARCHAR(255), @sortcolumn NVARCHAR(MAX), @sortOrder NVARCHAR(MAX), @user_id int, @customerId int, @module int, @categoryIds NVARCHAR(max), 
	@periodIds NVARCHAR(max), @status int, @inspectionType int, @createdByIds NVARCHAR(max), @updatedByIds NVARCHAR(max), @assignedToIds NVARCHAR(max), 
	@created_from datetime, @created_till datetime, @updated_from datetime, @updated_till datetime, @deadline_from datetime, @deadline_till datetime,
	@module_record_id int, @module_checklist_id int, @checklistTemplateIds NVARCHAR(max), @fromCustomerPortal int, @userId int, @controlTypeIds NVARCHAR(max), @inspectionFilterApplied int, @inspectionIds NVARCHAR(max)',
    @offset, @limit, @search, @sortcolumn, @sortOrder, @user_id, @customerId, @module, @categoryIds,
	@periodIds, @status, @inspectionType, @createdByIds, @updatedByIds, @assignedToIds, 
	@created_from, @created_till, @updated_from, @updated_till, @deadline_from, @deadline_till,
	@module_record_id, @module_checklist_id, @checklistTemplateIds, @fromCustomerPortal, @userId, @controlTypeIds, @inspectionFilterApplied, @inspectionIds;
 
	EXEC sp_recompile P_PaginateModuleChecklists
 
END
