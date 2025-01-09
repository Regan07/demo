CREATE OR ALTER  PROCEDURE [dbo].[P_GetEquipmentDetailView]
	-- Add the parameters for the stored procedure here
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT 
	[Equipment].*,
	[EquipmentFabricate].Name as Fabricate_Name,
	[EquipmentModel].Name as Model_Name,
	[EquipmentType].Name as Type_Name,
	[CheckList].Name as Checklist_Name,
	[Refrigerant].Name as Refrigerant_Name,
	[Customer].Name as Customer_Name,
	CONCAT([Building].Short_Name, ', ', [Building].Address, ', ', [Building].City, ', ', [Building].Zip) as Building_Name,
	[User].Name as Responsible_Name,
	[EquipmentCategory].Name as CategoryName,
	UpdatedByUser.Name as UpdatedByName,
	InspectionForStatus.Id as EquipmentInspectionId,
	InspectionForStatus.Status as EquipmentInspectionStatus
	FROM [Equipment]
	LEFT JOIN [EquipmentFabricate] On [EquipmentFabricate].Id = [Equipment].Fabricate_Id
	LEFT JOIN [EquipmentModel] On [EquipmentModel].Id = [Equipment].Model_Id
	LEFT JOIN [EquipmentType] On [EquipmentType].Id = [Equipment].Type_Id
	LEFT JOIN [CheckList] On [CheckList].Id = [Equipment].Checklist_Id
	LEFT JOIN [Refrigerant] On [Refrigerant].Id = [Equipment].Refrigerant_Id
	LEFT JOIN [Customer] On [Customer].Id = [Equipment].Customer_Id
	LEFT JOIN [Building] On [Building].Id = [Equipment].Building_Id
	LEFT JOIN [User] On [User].Id = [Equipment].Responsible_Id
	LEFT JOIN [EquipmentCategory] On [EquipmentCategory].Id = [Equipment].CategoryId
	LEFT JOIN [User] As UpdatedByUser On [User].Id = [Equipment].UpdatedBy
	LEFT JOIN Inspection As InspectionForStatus ON InspectionForStatus.Id = (
        SELECT TOP 1 Id
        FROM Inspection
        Where EquipmentId = Equipment.Id
        ORDER BY
            --CASE 
            --    WHEN Inspection.Status = 'not_approved' THEN 1
            --    WHEN Inspection.Status = 'not_controlled' THEN 2
            --    ELSE 3
            --END,
            --CASE 
            --    WHEN Inspection.Status IN ('repaired_approved', 'approved') THEN 0
            --    ELSE 1
            --END,
        Inspection.Date DESC
    )
	WHERE (@id = 0 OR [Equipment].Id = @id)


EXEC sp_recompile P_GetEquipmentDetailView

END