ALTER PROCEDURE [dbo].[P_PaginateOrderEquipments]
	-- Add the parameters for the stored procedure here
	@offset int,
	@limit int,
	@search varchar(255),
	@order_id int,
	@sortcolumn varchar(50),
	@order int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
	(
	SELECT 
	Equipment.Id,
	Equipment.Number,
	Equipment.Agreement_Number,
	Equipment.Barcode,
	Equipment.Serial_Number,
	Equipment.Refrigerant_Volume,
	Equipment.Install_Date,
	Equipment.Warrenty_Due,
	Equipment.Hours_Per_Visit,
	Equipment.SharePoint_Id,
    Equipment.SharePoint_Link,
	Equipment.Checklist_Id,
	Equipment.Machine,
    Building_Id,
	Equipment.Customer_Id,
	Equipment.Year,
	Equipment.HourMeter,
	IIF ((Select COUNT(ID) FROM [EquipmentChecklist] Where  [EquipmentChecklist].Equipment_Id = Equipment.Id AND [EquipmentChecklist].Order_Id = @order_id) > 0, 1, 0) AS IsChecklistCreated,
    IIF(Building.Short_Name is not null AND Building.Short_Name != '', CONCAT(Building.Short_Name, ', ', Building.Address), Building.Address) AS Building_Name,
	Customer.Name AS Customer_Name,
	EquipmentFabricate.Name As Fabricate_Name,
	EquipmentModel.Name AS Model_Name,
	(Select TOP(1) [Order].StartDate FROM [Order] Where [Order].StartDate < Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate desc
	) AS Planned_Visit,
	(Select TOP(1) DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) FROM [Order] 
	Where DATEADD(MONTH, IIF(Equipment.ServiceInterval is null, 0, Equipment.ServiceInterval), [Order].StartDate) >= Convert(date, getdate()) 
		AND [Order].Id IN (Select OrderEquipment.Order_Id FROM OrderEquipment Where OrderEquipment.Equipment_Id = Equipment.Id)
		Order By [Order].StartDate asc
	) AS Next_Visit,
	(SELECT TOP(1) [User].Name FROM [User] Where [User].Id In (SELECT [Order].ProjectLead_Id From [Order] Where [Order].Id = @order_id)) As Order_Project_Lead_Name,
	(Select TOP(1) OrderEquipment.StatusId FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id AND OrderEquipment.Equipment_Id = Equipment.Id) AS EquipmentStatusId
	FROM Equipment
	LEFT JOIN EquipmentFabricate ON Equipment.Fabricate_Id = EquipmentFabricate.Id
	LEFT JOIN EquipmentModel ON Equipment.Model_Id = EquipmentModel.Id
	LEFT JOIN Customer ON Equipment.Customer_Id = Customer.Id
	LEFT JOIN Building ON Equipment.Building_Id = Building.Id
	WHERE Equipment.Id in (Select OrderEquipment.Equipment_Id FROM OrderEquipment Where OrderEquipment.Order_Id = @order_id)
	)
	SELECT
		Id,
		Number,
		Agreement_Number,
		Barcode,
		Serial_Number,
		Refrigerant_Volume,
		Install_Date,
		Warrenty_Due,
		Hours_Per_Visit,
		Building_Name,
		Building_Id,
		Fabricate_Name,
		Model_Name,
		IsChecklistCreated,
		SharePoint_Id,
		SharePoint_Link,
		Checklist_Id,
		Customer_Id,
		Customer_Name,
		Planned_Visit,
		Order_Project_Lead_Name,
		Next_Visit,
		Machine,
		EquipmentStatusId,
		Year,
		HourMeter,
		(Select EquipmentStatusList.Name FROM EquipmentStatusList where EquipmentStatusList.Id = EquipmentStatusId) AS EquipmentStatus,
		count(Id) over() as Total
	FROM Records
	WHERE
		Number LIKE '%'+@search+'%'
		OR Agreement_Number LIKE '%'+@search+'%'
		OR Barcode LIKE '%'+@search+'%'
		OR Serial_Number LIKE '%'+@search+'%'
		OR Refrigerant_Volume LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Install_Date, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Planned_Visit, 126) LIKE '%'+@search+'%'
		OR CONVERT(VARCHAR(25), Next_Visit, 126) LIKE '%'+@search+'%'
		OR Warrenty_Due LIKE '%'+@search+'%'
		OR Hours_Per_Visit LIKE '%'+@search+'%'
		OR Building_Name LIKE '%'+@search+'%'
		OR Customer_Name LIKE '%'+@search+'%'
		OR Fabricate_Name LIKE '%'+@search+'%'
		OR Model_Name LIKE '%'+@search+'%'
		OR Machine LIKE '%'+@search+'%'
	ORDER BY 
	CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
	CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,
	CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 0 THEN Agreement_Number END ASC,
	CASE WHEN @sortcolumn = 'agreement_number' AND @order = 1 THEN Agreement_Number END DESC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 0 THEN Barcode END ASC,
	CASE WHEN @sortcolumn = 'barcode' AND @order = 1 THEN Barcode END DESC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 0 THEN Serial_Number END ASC,
	CASE WHEN @sortcolumn = 'serial_number' AND @order = 1 THEN Serial_Number END DESC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 0 THEN Refrigerant_Volume END ASC,
	CASE WHEN @sortcolumn = 'refrigerant_volume' AND @order = 1 THEN Refrigerant_Volume END DESC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 0 THEN Install_Date END ASC,
	CASE WHEN @sortcolumn = 'install_date' AND @order = 1 THEN Install_Date END DESC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 0 THEN Warrenty_Due END ASC,
	CASE WHEN @sortcolumn = 'warrenty_due' AND @order = 1 THEN Warrenty_Due END DESC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 0 THEN Hours_Per_Visit END ASC,
	CASE WHEN @sortcolumn = 'hours_per_visit' AND @order = 1 THEN Hours_Per_Visit END DESC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 0 THEN Building_Name END ASC,
	CASE WHEN @sortcolumn = 'building_name' AND @order = 1 THEN Building_Name END DESC,
	CASE WHEN @sortcolumn = 'customer_name' AND @order = 0 THEN Customer_Name END ASC,
    CASE WHEN @sortcolumn = 'customer_name' AND @order = 1 THEN Customer_Name END DESC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 0 THEN Fabricate_Name END ASC,
	CASE WHEN @sortcolumn = 'fabricate_name' AND @order = 1 THEN Fabricate_Name END DESC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 0 THEN Model_Name END ASC,
	CASE WHEN @sortcolumn = 'model_name' AND @order = 1 THEN Model_Name END DESC,
	CASE WHEN @sortcolumn = 'planned_visit' AND @order = 0 THEN Planned_Visit END ASC,
    CASE WHEN @sortcolumn = 'planned_visit' AND @order = 1 THEN Planned_Visit END DESC,
	CASE WHEN @sortcolumn = 'next_visit' AND @order = 0 THEN Next_Visit END ASC,
    CASE WHEN @sortcolumn = 'next_visit' AND @order = 1 THEN Next_Visit END DESC,
	CASE WHEN @sortcolumn = 'machine' AND @order = 0 THEN Machine END ASC,
    CASE WHEN @sortcolumn = 'machine' AND @order = 1 THEN Machine END DESC
	offset @offset rows
	FETCH NEXT @limit rows only
END