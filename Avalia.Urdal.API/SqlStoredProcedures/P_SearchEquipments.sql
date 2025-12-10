CREATE OR ALTER PROCEDURE [dbo].[P_SearchEquipments]
    @searchTerm NVARCHAR(255) = '',
    @customerId INT = 0,
    @limit INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@limit)
        E.Id AS Id,
        E.Machine AS Machine,
        E.Number AS Number,
        E.Pnr AS Pnr,
        E.Serial_Number AS Serial_Number,
        E.Model_Id AS Model_Id,
        E.Fabricate_Id AS Fabricate_Id,
        EM.Name AS Model_Name,
        EF.Name AS Fabricate_Name,
        E.Customer_Id AS Customer_Id
    FROM Equipment E
    LEFT JOIN EquipmentModel EM ON E.Model_Id = EM.Id
    LEFT JOIN EquipmentFabricate EF ON E.Fabricate_Id = EF.Id
    WHERE E.IsActive = 1
        AND (@customerId = 0 OR E.Customer_Id = @customerId)
        AND (
            @searchTerm = ''
            OR E.Machine LIKE '%' + @searchTerm + '%'
            OR E.Number LIKE '%' + @searchTerm + '%'
            OR E.Serial_Number LIKE '%' + @searchTerm + '%'
            OR EM.Name LIKE '%' + @searchTerm + '%'
            OR EF.Name LIKE '%' + @searchTerm + '%'
        )
    ORDER BY E.Machine, E.Number;

    EXEC sp_recompile N'[dbo].[P_SearchEquipments]';
END
