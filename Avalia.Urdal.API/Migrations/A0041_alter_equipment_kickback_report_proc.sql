ALTER PROCEDURE [dbo].[P_GetEquipmentKickbackReport]
@customerids varchar(max),
@categoryids varchar(max),
@typeids varchar(max),
@fabricates varchar(max),
@kickbackfrom decimal,
@kickbackto decimal,
@iskickback bit

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	Select 
		Equipment.*,
		Customer.Name As CustomerName,
		EquipmentCategory.Name As CategoryName,
		EquipmentType.Name As TypeName,
		EquipmentFabricate.Name As FabricateName,
		Equipment.Machine As EquipmentName,
		Equipment.Serial_Number AS SerialNumber,
		Equipment.Id AS Id
		from Equipment
		LEFT JOIN Customer ON Customer.Id = Equipment.Customer_Id
		LEFT JOIN EquipmentCategory ON EquipmentCategory.Id = Equipment.CategoryId
		LEFT JOIN EquipmentType ON EquipmentType.Id = Equipment.Type_Id
		LEFT JOIN EquipmentFabricate ON EquipmentFabricate.Id = Equipment.Fabricate_Id
		WHERE
		(@customerids = '' OR (Equipment.Customer_Id IN (SELECT value FROM OPENJSON(@customerids))))
		AND (@categoryids = '' OR (Equipment.CategoryId IN (SELECT value FROM OPENJSON(@categoryids))))
		AND (@typeids = '' OR (Equipment.Type_Id IN (SELECT value FROM OPENJSON(@typeids))))
		AND (@fabricates = '' OR (Equipment.Fabricate_Id IN (SELECT value FROM OPENJSON(@fabricates))))
		AND (@fabricates = '' OR (Equipment.Fabricate_Id IN (SELECT value FROM OPENJSON(@fabricates))))
		AND (
		 (@iskickback = 1 AND Equipment.IsKickback = 1)
		 OR (@iskickback = 0 AND (Equipment.IsKickback = 0 OR Equipment.IsKickback IS NULL))
		)
		AND ((@kickbackfrom > 0 AND @kickbackto > 0 AND (Equipment.Kickback >= @kickbackfrom AND Equipment.Kickback <= @kickbackfrom))
		OR (@kickbackfrom > 0 AND @kickbackto = 0 AND Equipment.Kickback >= @kickbackfrom)
		OR (@kickbackto > 0 AND @kickbackfrom = 0 AND Equipment.Kickback <= @kickbackto)
		OR (@kickbackto = 0 AND @kickbackfrom = 0))

EXEC sp_recompile P_GetEquipmentKickbackReport

END
Go