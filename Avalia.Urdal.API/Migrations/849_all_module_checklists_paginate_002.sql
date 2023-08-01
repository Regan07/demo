CREATE OR ALTER PROCEDURE [dbo].[P_PaginateModuleChecklists]
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search NVARCHAR(255),
    @sortcolumn NVARCHAR(MAX),
    @sortOrder NVARCHAR(MAX),
	@user_id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	select  Results.Id, 
		Results.ChecklistModule, 
		Results.Checklist_Id, 
		Results.Form_Id, 
		Results.Status, 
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
		Results.DeviationId,
		Results.Checklist_Template_Id,
		Results.Order_Id,
		Results.Offer_Id,
		Results.Equipment_Id,
		Deviation.AutoNumber as DeviationNumber,
		Deviation.Title as DeviationTitle,
		CreatedByUser.Name as Created_By_Name,
		CreatedByUser.Initial as Created_By_Initial,
		UpdatedByUser.Name as Updated_By_Name,
		UpdatedByUser.Initial as Updated_By_Initial,
		[CheckList].PdfTemplatePath as PdfTemplatePath,
		[CheckList].IsMachineServiceChecklist as IsMachineServiceChecklist,
		[CheckList].ChecklistHeader as ChecklistHeader,
		[CheckList].ChecklistFooter as ChecklistFooter,
		[CheckList].IsBlikraComponent as IsBlikraComponent,
		[CheckList].UpdateOrderOverview as UpdateOrderOverview,
		[CheckList].IsManualSave as IsManualSave,
		[Equipment].Machine as Equipment_Name,
		[Equipment].Number as Equipment_Number,
		[Equipment].Serial_Number as Equipment_Serial_Number,
		[Equipment].Barcode as Equipment_Barcode,
		[Equipment].SharePoint_Id as Equipment_SharePoint_Id,
		[Equipment].HourMeter as Equipment_HourMeter,
		[EquipmentModel].Name as Equipment_Model_Name,
		[EquipmentModel].Name as Equipment_Model_Name,
		[EquipmentFabricate].Name as Equipment_Fabricate_Name,
		[DrainFill].DrainQty as DrainFill_DrainQty,
		[DrainFill].FillQty as DrainFill_FillQty,
		DrainProduct.Number as DrainFill_DrainProductNumber,
		FillProduct.Number as DrainFill_FillProductNumber,
		[Order].Name AS Order_Name,
		[Order].Number AS Order_Number,
		[Offer].Name AS Offer_Name,
		[Offer].Number AS Offer_Number,
		IIF (Order_Id is not null and Order_Id > 0, 
						(IIF([Order].Responsible_Id = @user_id, 1, 
							IIF([Order].ProjectLead_Id = @user_id, 1,
								IIF(@user_id IN (Select * from  SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ',')), 1, 0)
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
					OrderChecklist.DeviationId,
					OrderChecklist.Checklist_Template_Id,
					OrderChecklist.Order_Id,
					0 as Offer_Id,
					0 as Equipment_Id
					FROM OrderChecklist
	
				UNION ALL
				SELECT 
					OfferChecklist.Id, 
					4 as ChecklistModule, 
					OfferChecklist.Checklist_Id, 
					OfferChecklist.Form_Id, 
					OfferChecklist.Status, 
					OfferChecklist.Name, 
					OfferChecklist.IncludeFillAndDrain,
					OfferChecklist.HasOpenDeviation,
					OfferChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'' as OrderOverviewProducts,
					OfferChecklist.NameEdited,
					OfferChecklist.Created_On,
					OfferChecklist.Created_By,
					OfferChecklist.Updated_On,
					OfferChecklist.Updated_By,
					OfferChecklist.DeviationId,
					OfferChecklist.Checklist_Template_Id,
					0 as Order_Id,
					OfferChecklist.Offer_Id,
					0 as Equipment_Id
					FROM OfferChecklist
				UNION ALL

				SELECT 
					EquipmentChecklist.Id, 
					3 as ChecklistModule, 
					EquipmentChecklist.Checklist_Id, 
					EquipmentChecklist.Form_Id, 
					EquipmentChecklist.Status, 
					EquipmentChecklist.Name, 
					EquipmentChecklist.IncludeFillAndDrain,
					EquipmentChecklist.HasOpenDeviation,
					EquipmentChecklist.ChecklistProgressPercentage,
					0 as ShowWarningForOverview,
					'' as OrderOverviewProducts,
					EquipmentChecklist.NameEdited,
					EquipmentChecklist.Created_On,
					EquipmentChecklist.Created_By,
					EquipmentChecklist.Updated_On,
					EquipmentChecklist.Updated_By,
					EquipmentChecklist.DeviationId,
					EquipmentChecklist.Checklist_Template_Id,
					EquipmentChecklist.Order_Id,
					EquipmentChecklist.Offer_Id,
					EquipmentChecklist.Equipment_Id
					FROM EquipmentChecklist) 

			As Results
			LEFT JOIN [User] as CreatedByUser on CreatedByUser.Id = Results.Created_By
			LEFT JOIN [User] as UpdatedByUser on UpdatedByUser.Id = Results.Updated_By
			LEFT JOIN [Event] as Deviation on Deviation.Id = Results.DeviationId
			LEFT JOIN [CheckList] on [CheckList].Id = Results.Checklist_Template_Id
			LEFT JOIN [Order] on [Order].Id = Results.Order_Id
			LEFT JOIN [Offer] on [Offer].Id = Results.Offer_Id
			LEFT JOIN [Equipment] on [Equipment].Id = Results.Equipment_Id
			LEFT JOIN [EquipmentModel] on [EquipmentModel].Id = [Equipment].Model_Id
			LEFT JOIN [EquipmentFabricate] on [EquipmentFabricate].Id = [Equipment].Fabricate_Id
			LEFT JOIN [DrainFill] on [DrainFill].ChecklistId = Results.Id
			LEFT JOIN [Product] as DrainProduct on DrainProduct.Id = [DrainFill].DrainProductId
			LEFT JOIN [Product] as FillProduct on FillProduct.Id = [DrainFill].FillProductId
			WHERE
			(
				Results.Name LIKE '%'+@search+'%'
			)
			ORDER BY Id
			OFFSET @offset ROWS  
			FETCH NEXT @limit ROWS ONLY

END
