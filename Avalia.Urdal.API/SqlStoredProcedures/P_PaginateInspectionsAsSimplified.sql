CREATE OR ALTER PROCEDURE P_PaginateInspectionsAsSimplified
	-- Add the parameters for the stored procedure here
	 @offset int,  
    @limit int,  
    @search varchar(255)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT

	 Inspection.Id,    
	Inspection.[ControlNumber],
	Inspection.[Status],
	Equipment.Machine as Equipment_Name
	FROM [Inspection]
	LEFT JOIN Equipment ON Equipment.Id = Inspection.EquipmentId
	 WHERE [ControlNumber] LIKE '%'+@search+'%'
        OR [Name] LIKE '%'+@search+'%'
        OR Equipment.Machine LIKE '%'+@search+'%'
	ORDER BY ControlNumber ASC
	offset @offset rows  
    FETCH NEXT @limit rows only  
END
GO
