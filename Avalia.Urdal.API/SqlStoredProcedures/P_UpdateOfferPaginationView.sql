CREATE OR ALTER PROCEDURE [dbo].[P_UpdateOfferPaginationView]
    @OfferId INT = NULL -- If NULL, updates all offers; if specified, updates only that offer
AS
BEGIN
    SET NOCOUNT ON;

    IF @OfferId IS NULL
    BEGIN
        -- Full refresh of all offers
        TRUNCATE TABLE [OfferPaginationView];
        
        INSERT INTO [OfferPaginationView] (
            [OfferId], [Number], [Name], [StartDate], [EndDate], [Customer_Id], [CustomerName],
            [LeadId], [LeadName], [ProjectLead_Id], [ProjectLead_Name], [OurReference_Id], [OurReference_Name],
            [Description], [Status], [Status_Name], [Status_Color], [Type], [Type_Name],
            [ParentOrderId], [Parent_OrderNumber], [ChildOrderId], [Child_OrderNumber],
            [DeliveryTime], [DeliveryTerm], [InvoiceCurrencyId], [ServiceContractId],
            [Equipment_Id], [Equipment_Fabricate_Id], [Equipment_Model_Id], [Equipment_Serial_Number],
            [Equipment_Fabricate_Name], [Equipment_Model_Name], [Buildings],
            [Total_Ex_Vat], [Total_Incl_Vat], [Total_Cost], [Total_Invoiced_Cost], [Created_On]
        )
        SELECT  
            [Offer].Id AS OfferId,
            [Offer].Number,  
            [Offer].Name,  
            [Offer].StartDate,  
            [Offer].EndDate,  
            [Offer].Customer_Id,  
            CP.Name AS CustomerName,  
            [Offer].LeadId,
            LD.Name as LeadName,
            [Offer].ProjectLead_Id,
            Emp.Name AS ProjectLead_Name,
            [Offer].Our_Reference AS OurReference_Id,
            OurReference.Name as OurReference_Name,
            [Offer].Description,  
            [Offer].Status,   
            OfferStatusList.Name As Status_Name,
            OfferStatusList.Color As Status_Color,
            [Offer].Type,   
            OfferType.Name As Type_Name,
            [Offer].ParentOrderId, 
            ParentOrder.Number As Parent_OrderNumber,
            [Offer].ChildOrderId,
            ChildOrder.Number As Child_OrderNumber,
            [Offer].DeliveryTime,
            [Offer].DeliveryTerm,
            [Offer].InvoiceCurrencyId,
            [Offer].ServiceContractId,
            Equipment.Id As Equipment_Id,
            Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
            Equipment.Model_Id AS Equipment_Model_Id,
            Equipment.Serial_Number AS Equipment_Serial_Number,
            EF.Name As Equipment_Fabricate_Name,
            EM.Name As Equipment_Model_Name,
            (SELECT TOP (1) Building.Address, Building.Short_Name FROM Building 
             WHERE Building.Id IN (SELECT OfferBuilding.Building_Id FROM OfferBuilding WHERE OfferBuilding.Offer_Id = [Offer].Id) 
             FOR JSON AUTO) AS Buildings,
            (SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Ex_Vat,
            (SELECT ISNULL(SUM(Price), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Incl_Vat,
            (SELECT ISNULL(SUM(Cost), 0) FROM [OfferOrderOverview]
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Cost,
            (SELECT ISNULL(SUM(Cost), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0)
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0)
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0) 
             AND ([OfferOrderOverview].Invoice_Id is not null OR [OfferOrderOverview].Invoice_Id != 0)) AS Total_Invoiced_Cost,
            [Offer].Created_On
        FROM [Offer]
        LEFT JOIN [dbo].Equipment ON Equipment.Id = (
            SELECT TOP(1) Equipment_Id FROM OfferEquipment WHERE OfferEquipment.Offer_Id = [Offer].Id
        )
        LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = [Offer].Customer_Id  
        LEFT JOIN [dbo].[Lead] LD ON LD.Id = [Offer].LeadId  
        LEFT JOIN [dbo].[User] Emp ON Emp.Id = [Offer].ProjectLead_Id
        LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Offer].Our_Reference
        LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
        LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
        LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
        LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId;
    END
    ELSE
    BEGIN
        -- Update specific offer
        DELETE FROM [OfferPaginationView] WHERE OfferId = @OfferId;
        
        INSERT INTO [OfferPaginationView] (
            [OfferId], [Number], [Name], [StartDate], [EndDate], [Customer_Id], [CustomerName],
            [LeadId], [LeadName], [ProjectLead_Id], [ProjectLead_Name], [OurReference_Id], [OurReference_Name],
            [Description], [Status], [Status_Name], [Status_Color], [Type], [Type_Name],
            [ParentOrderId], [Parent_OrderNumber], [ChildOrderId], [Child_OrderNumber],
            [DeliveryTime], [DeliveryTerm], [InvoiceCurrencyId], [ServiceContractId],
            [Equipment_Id], [Equipment_Fabricate_Id], [Equipment_Model_Id], [Equipment_Serial_Number],
            [Equipment_Fabricate_Name], [Equipment_Model_Name], [Buildings],
            [Total_Ex_Vat], [Total_Incl_Vat], [Total_Cost], [Total_Invoiced_Cost], [Created_On]
        )
        SELECT  
            [Offer].Id AS OfferId,
            [Offer].Number,  
            [Offer].Name,  
            [Offer].StartDate,  
            [Offer].EndDate,  
            [Offer].Customer_Id,  
            CP.Name AS CustomerName,  
            [Offer].LeadId,
            LD.Name as LeadName,
            [Offer].ProjectLead_Id,
            Emp.Name AS ProjectLead_Name,
            [Offer].Our_Reference AS OurReference_Id,
            OurReference.Name as OurReference_Name,
            [Offer].Description,  
            [Offer].Status,   
            OfferStatusList.Name As Status_Name,
            OfferStatusList.Color As Status_Color,
            [Offer].Type,   
            OfferType.Name As Type_Name,
            [Offer].ParentOrderId, 
            ParentOrder.Number As Parent_OrderNumber,
            [Offer].ChildOrderId,
            ChildOrder.Number As Child_OrderNumber,
            [Offer].DeliveryTime,
            [Offer].DeliveryTerm,
            [Offer].InvoiceCurrencyId,
            [Offer].ServiceContractId,
            Equipment.Id As Equipment_Id,
            Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
            Equipment.Model_Id AS Equipment_Model_Id,
            Equipment.Serial_Number AS Equipment_Serial_Number,
            EF.Name As Equipment_Fabricate_Name,
            EM.Name As Equipment_Model_Name,
            (SELECT TOP (1) Building.Address, Building.Short_Name FROM Building 
             WHERE Building.Id IN (SELECT OfferBuilding.Building_Id FROM OfferBuilding WHERE OfferBuilding.Offer_Id = [Offer].Id) 
             FOR JSON AUTO) AS Buildings,
            (SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Ex_Vat,
            (SELECT ISNULL(SUM(Price), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Incl_Vat,
            (SELECT ISNULL(SUM(Cost), 0) FROM [OfferOrderOverview]
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0) 
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0) 
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0)) AS Total_Cost,
            (SELECT ISNULL(SUM(Cost), 0) FROM [OfferOrderOverview] 
             WHERE Offer_Id = [Offer].Id 
             AND ([OfferOrderOverview].Is_Excluded is null OR [OfferOrderOverview].Is_Excluded = 0)
             AND ([OfferOrderOverview].Parent_Row is null OR [OfferOrderOverview].Parent_Row = 0)
             AND ([OfferOrderOverview].PackageId is null OR [OfferOrderOverview].PackageId = 0)
             AND ([OfferOrderOverview].MainPackageId is null OR [OfferOrderOverview].MainPackageId = 0) 
             AND ([OfferOrderOverview].Invoice_Id is not null OR [OfferOrderOverview].Invoice_Id != 0)) AS Total_Invoiced_Cost,
            [Offer].Created_On
        FROM [Offer]
        LEFT JOIN [dbo].Equipment ON Equipment.Id = (
            SELECT TOP(1) Equipment_Id FROM OfferEquipment WHERE OfferEquipment.Offer_Id = [Offer].Id
        )
        LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
        LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
        LEFT JOIN [dbo].[Customer] CP ON CP.Id = [Offer].Customer_Id  
        LEFT JOIN [dbo].[Lead] LD ON LD.Id = [Offer].LeadId  
        LEFT JOIN [dbo].[User] Emp ON Emp.Id = [Offer].ProjectLead_Id
        LEFT JOIN [dbo].[User] OurReference ON OurReference.Id = [Offer].Our_Reference
        LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
        LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
        LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
        LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
        WHERE [Offer].Id = @OfferId;
    END
END
