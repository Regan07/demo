CREATE OR ALTER PROCEDURE P_PaginateInspectionsAsSimplified
	-- Add the parameters for the stored procedure here
	 @offset int,  
    @limit int,  
    @search varchar(255),
	@id int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH CombinedResults AS (
    SELECT
        Inspection.Id,    
        Inspection.[ControlNumber],
        Inspection.[Status],
        Equipment.Machine AS Equipment_Name,
		Inspection.ModifiedAt
    FROM [Inspection]
    LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
    WHERE [ControlNumber] LIKE '%' + @search + '%'
       OR [Name] LIKE '%' + @search + '%'
       OR Equipment.Machine LIKE '%' + @search + '%'
    
    UNION
    
    SELECT
        Inspection.Id,    
        Inspection.[ControlNumber],
        Inspection.[Status],
        Equipment.Machine AS Equipment_Name,
		Inspection.ModifiedAt
    FROM [Inspection]
    LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
    WHERE Inspection.Id = @id
    )

    -- Apply OFFSET and FETCH NEXT on the final result
    SELECT *
    FROM CombinedResults
    ORDER BY ModifiedAt DESC
    OFFSET @offset ROWS
    FETCH NEXT @limit ROWS ONLY;

END
GO