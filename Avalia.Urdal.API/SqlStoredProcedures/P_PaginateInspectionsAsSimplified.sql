CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateInspectionsAsSimplified]
    @offset INT,  
    @limit INT,  
    @search VARCHAR(255),
    @id INT
AS
BEGIN
    -- Prevent extra result sets from interfering with the SELECT statements.
    SET NOCOUNT ON;

    -- Main query with pagination and search filter.
    WITH PaginatedInspections AS (
        SELECT
            Inspection.Id,    
            Inspection.[ControlNumber],
            Inspection.[Status],
            Equipment.Machine AS Equipment_Name,
			Equipment.Id AS Equipment_Id,
            Inspection.ModifiedAt,
            COUNT(*) OVER() AS Total
        FROM [Inspection]
        LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
        WHERE ([ControlNumber] LIKE '%' + @search + '%'
           OR [Name] LIKE '%' + @search + '%'
           OR Equipment.Machine LIKE '%' + @search + '%')
        ORDER BY ModifiedAt DESC
        OFFSET @offset ROWS
        FETCH NEXT @limit + 1 ROWS ONLY
    )

    -- Return the combined results including the specific id record.
    SELECT *
    FROM PaginatedInspections

    UNION

    -- Ensure the specific id record is included even if it's outside the paginated results.
    SELECT
        Inspection.Id,    
        Inspection.[ControlNumber],
        Inspection.[Status],
        Equipment.Machine AS Equipment_Name,
		Equipment.Id AS Equipment_Id,
        Inspection.ModifiedAt,
        0 as Total
    FROM [Inspection]
    LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
    WHERE Inspection.Id = @id
        AND NOT EXISTS (
            SELECT 1
            FROM PaginatedInspections
            WHERE Id = @id
        )

    ORDER BY ModifiedAt DESC;
END