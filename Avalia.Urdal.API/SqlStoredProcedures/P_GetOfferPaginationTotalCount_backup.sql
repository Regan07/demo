CREATE OR ALTER PROCEDURE [dbo].[P_GetOfferPaginationTotalCount]  
 -- Add the parameters for the stored procedure here  
	@offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn NVARCHAR(MAX),  
    @sortOrder NVARCHAR(MAX),
    @customerid int,  
    @leadId int,  
    @typeId int,  
	@status varchar(MAX),
	@createdOnFrom datetime,
	@projectLeadIds varchar(max),
	@ourreferenceids varchar(max),
	@createdOnTill datetime,
	@servicecontractid int
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
		Select count (*)
				from (
					(SELECT  
						CONCAT([Offer].Number, ' - ',[Offer].Name) As OfferNameNumber,
						[Offer].Id,  
						[Offer].Number,  
						[Offer].Name,  
						[Offer].StartDate,  
						[Offer].ProjectLead_Id,  
						[Offer].EndDate,  
						[Offer].Customer_Id,  
						LeadId,
						LD.Name as LeadName,
						CP.Name AS CustomerName,  
						Emp.Name AS ProjectLead_Name,
						[Offer].Description,  
						[Offer].Status,   
						[Offer].Type,   
						[Offer].ParentOrderId, 
						[Offer].ChildOrderId,
						OfferType.Name As Type_Name,
						OfferStatusList.Name As Status_Name,
						OfferStatusList.Color As Status_Color,
						ParentOrder.Number As Parent_OrderNumber,
						ChildOrder.Number As Child_OrderNumber,
						Equipment.Fabricate_Id AS Equipment_Fabricate_Id,
						Equipment.Model_Id AS Equipment_Model_Id,
						Equipment.Serial_Number AS Equipment_Serial_Number,
						EF.Name As Equipment_Fabricate_Name,
						EM.Name As Equipment_Model_Name,
						Equipment.Id As Equipment_Id,
						( Select TOP (1) Building.Address, Building.Short_Name FROM Building Where Building.Id 
								IN (Select OfferBuilding.Building_Id FROM OfferBuilding Where OfferBuilding.Offer_Id = [Offer].Id) FOR JSON AUTO
							) AS Buildings,
						(SELECT ISNULL(SUM(Sum_Ex_Vat), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Ex_Vat,
						(SELECT ISNULL(SUM(Price), 0) FROM  [OfferOrderOverview] WHERE Offer_Id = [Offer].Id) AS Total_Incl_Vat
						FROM [Offer] 
						LEFT JOIN  [dbo].Equipment ON 
						Equipment.Id = (
							SELECT TOP(1) Equipment_Id 
							FROM OfferEquipment 
							WHERE OfferEquipment.Offer_Id = [Offer].Id
						)
						LEFT JOIN [dbo].EquipmentFabricate EF ON EF.Id = Equipment.Fabricate_Id
						LEFT JOIN [dbo].EquipmentModel EM ON EM.Id = Equipment.Model_Id
						LEFT JOIN [dbo].[Customer] CP ON CP.Id = [Offer].Customer_Id  
						LEFT JOIN [dbo].[Lead] LD ON LD.Id = LeadId  
						LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id
						LEFT JOIN [dbo].[OfferType] OfferType ON OfferType.Id = [Offer].Type
						LEFT JOIN [dbo].[OfferStatusList] OfferStatusList ON OfferStatusList.Status = [Offer].Status
						LEFT JOIN [dbo].[Order] ParentOrder ON ParentOrder.Id = [Offer].ParentOrderId
						LEFT JOIN [dbo].[Order] ChildOrder ON ChildOrder.Id = [Offer].ChildOrderId
						WHERE 
						(@customerid = 0 OR @customerid = [Offer].Customer_Id) -- customer filter
						AND (@leadId = 0 OR @leadId = [Offer].LeadId) -- lead filter
						AND (@typeId = 0 OR @typeId = [Offer].Type) -- type filter
						AND (@status = '' OR ([Offer].Status IN (SELECT value FROM OPENJSON(@status))))
						AND (@projectLeadIds = '' OR ([Offer].ProjectLead_Id IN (SELECT value FROM OPENJSON(@projectLeadIds))))
						AND (@ourreferenceids = '' OR ([Offer].Our_Reference IN (SELECT value FROM OPENJSON(@ourreferenceids))))
						AND (@createdOnFrom IS NULL OR [Offer].Created_On >= @createdOnFrom)
						AND (@createdOnTill IS NULL OR [Offer].Created_On <= @createdOnTill)
						AND (@servicecontractid = 0 OR @servicecontractid = [Offer].ServiceContractId) -- service contract filter
						
					)) as Results_2
					WHERE  
						(  
							Number LIKE '%'+@search+'%'
							OR Name LIKE '%'+@search+'%'
							OR CustomerName LIKE '%'+@search+'%'
							OR LeadName LIKE '%'+@search+'%'
							OR Type_Name LIKE '%'+@search+'%'
							OR ProjectLead_Name LIKE '%'+@search+'%'
							OR CONVERT(VARCHAR(25), Results_2.StartDate, 126) LIKE '%'+@search+'%'
							OR Status LIKE '%'+@search+'%'
							OR Status_Name LIKE '%'+@search+'%'
							OR Description LIKE '%'+@search+'%'
							OR Equipment_Model_Name LIKE '%'+@search+'%'
							OR Equipment_Fabricate_Name LIKE '%'+@search+'%'
							OR Total_Ex_Vat LIKE '%'+@search+'%'
							OR Total_Incl_Vat LIKE '%'+@search+'%'
							OR Child_OrderNumber LIKE '%'+@search+'%'
							OR COALESCE(FORMAT(StartDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
							OR COALESCE(FORMAT(EndDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
						)

EXEC sp_recompile P_GetOfferPaginationTotalCount

END
