
CREATE OR ALTER PROCEDURE [dbo].[P_GetOffersWithFiltersForReport]  
    -- Add the parameters for the stored procedure here  
    @typeId int,  
    @projectLeadId int,  
	@status varchar(MAX),
	@customerIds varchar(MAX),
	@createdByIds varchar(MAX),
	@createdAtFrom varchar(50),
    @createdAtTill varchar(50)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
    SELECT  
        [Offer].Id,  
        [Offer].Number,  
        [Offer].Name,  
        [Offer].StartDate,  
		[Offer].Customer_Id,  
        CP.Name AS CustomerName,  
		CreatedBy.Name AS CreatedByName,
		CreatedBy.Initial AS CreatedByInitial,
		Emp.Name AS ProjectLead_Name,
		[Offer].Description,  
        [Offer].Status,   
        [Offer].Type, 
		OfferStatusList.Name As Status_Name,
		OfferStatusList.Color As Status_Color,
		OfferType.Name As TypeName,
		EquipmentFabricate.Name AS EquipmentFabricateName,
		EquipmentModel.Name AS EquipmentModelName,
		EquipmentCategory.Name AS EquipmentCategoryName,
		IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS BuildingName,
		(SELECT ISNULL(SUM(Base_Price), 0) FROM [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Sale_Price,
		(SELECT ISNULL(SUM(DB), 0) FROM [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Db,
		(SELECT ISNULL(SUM(Cost), 0) FROM [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Cost
        FROM [Offer]  
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = [Offer].Customer_Id  
		LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
		LEFT JOIN [dbo].[User] CreatedBy ON CreatedBy.Id = Created_By
		LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
		LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
		LEFT JOIN [dbo].[OfferEquipment] OfferEquipment ON OfferEquipment.Offer_Id = [Offer].Id
		LEFT JOIN [dbo].[Equipment] Equipment ON Equipment.Id = OfferEquipment.Equipment_Id
		LEFT JOIN [dbo].[EquipmentFabricate] EquipmentFabricate ON EquipmentFabricate.Id = [Equipment].Fabricate_Id
		LEFT JOIN [dbo].[EquipmentModel] EquipmentModel ON EquipmentModel.Id = [Equipment].Model_Id
		LEFT JOIN [dbo].[EquipmentCategory] EquipmentCategory ON EquipmentCategory.Id = [Equipment].CategoryId
		LEFT JOIN [dbo].[OfferBuilding] OfferBuilding ON OfferBuilding.Offer_Id = [Offer].Id 
		LEFT JOIN [dbo].[Building] Building ON Building.Id = [OfferBuilding].Building_Id
		WHERE 
		(@projectLeadId = 0 OR @projectLeadId = [Offer].ProjectLead_Id) -- projectLead filter
		AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
		AND ((@createdAtFrom = '1950-01-01 00:00:00' AND @createdAtTill = '9999-01-01 00:00:00') OR ([Offer].Created_On >= CONVERT(DATETIME, @createdAtFrom, 102) AND [Offer].Created_On <= CONVERT(DATETIME, @createdAtTill, 102))) -- date filter
		AND (@createdByIds = '' OR ([Offer].Created_By IN (SELECT value FROM OPENJSON(@createdByIds)))) -- created by filter
		AND (@status = '' OR ([Offer].Status IN (SELECT value FROM OPENJSON(@status)))) -- status filter
		AND (@customerIds = '' OR ([Offer].Customer_Id IN (SELECT value FROM OPENJSON(@customerIds)))) -- customer filter
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
		ProjectLead_Name,
		CreatedByName,
		CreatedByInitial,
        StartDate,  
        Status,
		Status_Name,
		Status_Color,
		Description, 
		TypeName,
		EquipmentFabricateName,
		EquipmentModelName,
		EquipmentCategoryName,
		BuildingName,
		Total_Sale_Price,
		Total_Db,
		Total_Cost
    FROM Records 
    

EXEC sp_recompile P_GetOffersWithFiltersForReport

END