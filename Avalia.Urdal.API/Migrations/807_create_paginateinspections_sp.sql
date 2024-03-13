/****** Object:  StoredProcedure [dbo].[P_PaginateInspections]    Script Date: 19-06-2023 13:24:07 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[P_PaginateInspections]
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),
    @order int,
	@status varchar(50),
	@equipmentId int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
    SELECT  
            Inspection.Id,    
			Inspection.[Name],
			Inspection.[Date],
			Inspection.[ControlNumber],
			Inspection.InspectedBy,
			Inspection.EquipmentId,
			Inspection.LastInspected,
			Inspection.NextInspection,
			Inspection.TimeInterval,
			Inspection.[Status],
			Inspection.CreatedBy,
			Inspection.ModifiedBy,
			Inspection.CreatedAt,
			Inspection.ModifiedAt,
			Equipment.Machine as Equipment_Name,
			[User].Name as InspectedBy_Name,
			Customer.Name as Customer_Name,
			IIF(@status = '', @status, Inspection.Status) AS StatusFilter
			FROM [dbo].[Inspection]
		LEFT JOIN [dbo].[Equipment] ON Equipment.Id = Inspection.EquipmentId
		LEFT JOIN [dbo].[User] ON [User].Id = Inspection.InspectedBy
		LEFT JOIN [dbo].[Customer] ON Customer.Id = Inspection.CustomerId
    )  
    SELECT  
        Id,  
        [Name],
		[Date],
		ControlNumber,
		InspectedBy,
		EquipmentId,
		LastInspected,
		NextInspection,
		TimeInterval,
		[Status],
		CreatedBy,
		ModifiedBy,
		CreatedAt,
		ModifiedAt,
		Equipment_Name,
		InspectedBy_Name,
		Customer_Name,
		count(Id) over() as Total
    FROM Records  
    WHERE (@equipmentId = 0 OR (@equipmentId != 0 AND @equipmentId = EquipmentId))
	AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))
	AND
        (
		[ControlNumber] LIKE '%'+@search+'%'
        OR [Name] LIKE '%'+@search+'%'
        OR Equipment_Name LIKE '%'+@search+'%'
        OR InspectedBy_Name LIKE '%'+@search+'%'
        OR [Date] LIKE '%'+@search+'%'
        OR TimeInterval LIKE '%'+@search+'%'
        OR [Status] LIKE '%'+@search+'%'
        OR Customer_Name LIKE '%'+@search+'%'
    ) 
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN [Name] END ASC,
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN [Name] END DESC,
	CASE WHEN @sortcolumn = 'date' AND @order = 0 THEN [Date] END ASC,
    CASE WHEN @sortcolumn = 'date' AND @order = 1 THEN [Date] END DESC,
	CASE WHEN @sortcolumn = 'controlnumber' AND @order = 0 THEN ControlNumber END ASC,
    CASE WHEN @sortcolumn = 'controlnumber' AND @order = 1 THEN ControlNumber END DESC,
	CASE WHEN @sortcolumn = 'lastinspected' AND @order = 0 THEN LastInspected END ASC,
    CASE WHEN @sortcolumn = 'lastinspected' AND @order = 1 THEN LastInspected END DESC,
	CASE WHEN @sortcolumn = 'nextinspection' AND @order = 0 THEN NextInspection END ASC,
    CASE WHEN @sortcolumn = 'nextinspection' AND @order = 1 THEN NextInspection END DESC,
	CASE WHEN @sortcolumn = 'timeinterval' AND @order = 0 THEN TimeInterval END ASC,
    CASE WHEN @sortcolumn = 'timeinterval' AND @order = 1 THEN TimeInterval END DESC,
	CASE WHEN @sortcolumn = 'equipment_name' AND @order = 0 THEN Equipment_Name END ASC,
    CASE WHEN @sortcolumn = 'equipment_name' AND @order = 1 THEN Equipment_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 0 THEN InspectedBy_Name END ASC,
    CASE WHEN @sortcolumn = 'inspectedby_name' AND @order = 1 THEN InspectedBy_Name END DESC
    offset @offset rows  
    FETCH NEXT @limit rows only  
END