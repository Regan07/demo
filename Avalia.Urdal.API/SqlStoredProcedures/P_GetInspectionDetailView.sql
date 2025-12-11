CREATE OR ALTER PROCEDURE [dbo].[P_GetInspectionDetailView]
	-- Add the parameters for the stored procedure here
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	Inspection.*,
	[Contact].Email as Contact_Email,
	[Contact].FirstName as Contact_FirstName,
	[Contact].LastName as Contact_LastName,
	[Contact].MobilePhone as Contact_Phone,
	[Contact].Phone_Dialcode as Contact_Phone_Dialcode,
	[Customer].Name as CustomerName,
	[Customer].Custom_Number as Customer_Custom_Number,
	CreatedBy.Name as CreatedByName,
	CreatedBy.Initial as CreatedByInitial,
	ModifiedBy.Name as ModifieddByName,
	ModifiedBy.Initial as ModifiedByInitial,
	InspectedBy.Name as InspectedByName,
	[Order].Name as OrderName,
	[Order].Number as OrderNumber,
	[Equipment].Number as EquipmentNumber,
	[Equipment].Pnr as EquipmentPnr,
	[Equipment].Machine as EquipmentName,
	[Equipment].Serial_Number as EquipmentSerialNumber,
	[Equipment].Barcode as Barcode,
	[Equipment].ServiceInterval as ServiceInterval,
	[Equipment].CategoryId as EquipmentCategoryId,
	[Equipment].Building_Id as EquipmentBuilding_Id,
	[EquipmentFabricate].Name as EquipmentFabricate_Name,
	[EquipmentModel].Name as EquipmentModel_Name,
	[Building].Address as EquipmentFacilityAddress,
	(Select COUNT(*) from InspectionChecklist where InspectionChecklist.Inspection_Id = Inspection.Id) As InspectionChecklistsCount,
	(Select COUNT(*) from InspectionChecklist where InspectionChecklist.Inspection_Id = Inspection.Id AND InspectionChecklist.Status != 2) As NotCompletedChecklistsCount,
	(Select SUM(DefectCounts) from InspectionChecklist where InspectionChecklist.Inspection_Id = Inspection.Id) As ChecklistsDefectCount,
	(Select SUM(DefectsApproved) from InspectionChecklist where InspectionChecklist.Inspection_Id = Inspection.Id) As ChecklistsDefectsApproved,
	(SELECT IIF(COUNT(*) > 0, 1, 0) AS HasIncompleteChecklists
		FROM InspectionChecklist
		JOIN Checklist ON InspectionChecklist.Checklist_Template_Id = Checklist.Id
		WHERE InspectionChecklist.Inspection_Id = Inspection.Id
			AND Checklist.IsMachineServiceChecklist = 1
			AND (
				(CheckList.ShowCompleteActionOnInspection = 1 AND InspectionChecklist.Status = 1) 
				OR 
				((CheckList.ShowCompleteActionOnInspection is null OR CheckList.ShowCompleteActionOnInspection = 0) AND (InspectionChecklist.ChecklistProgressPercentage < 100 OR InspectionChecklist.ChecklistProgressPercentage IS NULL))
				)
			) As HasIncompleteChecklists
	FROM Inspection
	LEFT JOIN [Customer] On Customer.Id = Inspection.CustomerId
	LEFT JOIN [Contact] On [Contact].Id = Inspection.ContactId
	LEFT JOIN [User] CreatedBy on CreatedBy.Id = Inspection.CreatedBy
	LEFT JOIN [User] ModifiedBy on ModifiedBy.Id = Inspection.ModifiedBy
	LEFT JOIN [User] InspectedBy on InspectedBy.Id = Inspection.InspectedBy
	LEFT JOIN [Equipment] ON Equipment.Id = Inspection.EquipmentId
	LEFT JOIN [EquipmentFabricate] ON EquipmentFabricate.Id = Equipment.Fabricate_Id
	LEFT JOIN [EquipmentModel] ON EquipmentModel.Id = Equipment.Model_Id
	LEFT JOIN [Order] ON [Order].Id = Inspection.OrderId
	LEFT JOIN [Building] ON [Building].Id = Equipment.Building_Id

	WHERE Inspection.Id = @id


EXEC sp_recompile [P_GetInspectionDetailView]
END