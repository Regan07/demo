CREATE OR ALTER  PROCEDURE [dbo].[P_UpdateEquipmentLastVisit_FromInspection]
    @EquipmentId INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	DECLARE @lastVisitDate datetime = null;
    
	-- Insert statements for trigger here
	IF EXISTS (Select * From SystemConfiguration where SystemConfiguration.Id != 0 AND SystemConfiguration.InspectionBy = 'default_inspection')
	BEGIN
		Update EquipmentInspectionDetail 

						SET CalculatedLastVisitDate = (Select TOP(1) [Inspection].[Date] FROM [Inspection] 
														WHERE
															[Inspection].TypeId = EquipmentInspectionDetail.ControlTypeId
															AND ([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
															AND [Inspection].EquipmentId = @EquipmentId
																	Order By [Inspection].[Date] DESC
														)
						WHERE 
							EquipmentId = @EquipmentId;
		
		--SET @lastVisitDate = (Select TOP(1) [Inspection].[Date] FROM [Inspection] 
		--		WHERE
		--			([Inspection].Status = 'approved' OR [Inspection].[Status] = 'not_approved' OR [Inspection].Status = 'repaired_approved')
		--			AND [Inspection].EquipmentId = @EquipmentId
		--					Order By [Inspection].[Date] DESC);

		--Update dbo.[Equipment] SET CalculatedLastVisitDate = @lastVisitDate WHERE [Equipment].Id = @EquipmentId;
	END

	EXEC sp_recompile P_UpdateEquipmentLastVisit_FromInspection

END