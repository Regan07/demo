CREATE OR ALTER  PROCEDURE [dbo].[P_ReadEquipmentInspectionDetails]
	-- Add the parameters for the stored procedure here
	@equipmentId int
	--@controlTypeId int

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH PreAggregatedInspection AS (
        SELECT 
            EquipmentId,
            TypeId,
            Id AS LatestInspectionId,
            Status,
            ROW_NUMBER() OVER (
                PARTITION BY EquipmentId, TypeId 
                ORDER BY Date DESC
            ) AS RowNum
        FROM Inspection
		WHERE @equipmentId = 0 OR @equipmentId = Inspection.EquipmentId
    )
    SELECT 
        EID.Id,
        EID.EquipmentId,
        EID.ControlTypeId,
        EID.CalculatedLastVisitDate,
        EID.ServiceInterval,
        EID.ChecklistId,
 
        -- Calculate Next Visit Date
        COALESCE(
            EID.CalculatedNextVisitDate,
            CASE 
                WHEN EID.CalculatedLastVisitDate IS NOT NULL THEN
                    CASE 
                        WHEN InspectionControlType.SetDueDateToEndOfMonth = 1 THEN 
                            EOMONTH(DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate))
                        ELSE -
                            DATEADD(MONTH, COALESCE(EID.ServiceInterval, 0), EID.CalculatedLastVisitDate)
                    END
                ELSE NULL
            END
        ) AS CalculatedNextVisitDate,
 
        InspectionControlType.Name AS ControlTypeName,
 
        -- Latest Inspection ID and Status
        IFS.LatestInspectionId AS InspectionId,
        CASE 
            WHEN COALESCE(EID.CalculatedNextVisitDate, GETDATE()) < CAST(GETDATE() AS DATE) THEN 'overdue'
            ELSE IFS.Status
        END AS Status
 
    FROM EquipmentInspectionDetail AS EID
    LEFT JOIN InspectionControlType 
        ON InspectionControlType.Id = EID.ControlTypeId
    LEFT JOIN PreAggregatedInspection AS IFS 
        ON IFS.EquipmentId = EID.EquipmentId
        AND IFS.TypeId = EID.ControlTypeId
        AND IFS.RowNum = 1 -- Only take the latest inspection
    WHERE 
	(@equipmentId = 0 OR @equipmentId = EID.EquipmentId);
	--AND (@controlTypeId = 0 OR EID.ControlTypeId = @controlTypeId);


EXEC sp_recompile P_ReadEquipmentInspectionDetails

END