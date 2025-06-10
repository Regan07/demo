CREATE OR ALTER PROCEDURE P_GetModulePropertyValueForHistory
    @TableName NVARCHAR(255),
    @PropertyName NVARCHAR(255),
    @Value NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Result NVARCHAR(MAX);

    -- Determine the table and associated logic
    SELECT 
        CASE @TableName
                    WHEN 'Order' THEN
                        CASE 
                            WHEN @PropertyName = 'CustomerId' THEN (SELECT Name FROM Customer WHERE Id = @Value)
                            WHEN @PropertyName = 'Contact_Id' THEN (SELECT FirstName FROM Contact WHERE Id = @Value)
                            WHEN @PropertyName = 'Type_Id' THEN (SELECT Name FROM OrderType WHERE Id = @Value)
                            WHEN @PropertyName = 'InvoiceTo' THEN (SELECT Name FROM Customer WHERE Id = @Value)
                            WHEN @PropertyName = 'ChecklistDefaultId' THEN (SELECT Name FROM ChecklistDefault WHERE Id = @Value)
                            WHEN @PropertyName = 'Project_Id' THEN (SELECT Name FROM Project WHERE Id = @Value)
                            WHEN @PropertyName = 'Standard_Id' THEN (SELECT Name FROM OrderStandard WHERE Id = @Value)
                            WHEN @PropertyName = 'DepartmentId' THEN (SELECT Name FROM Department WHERE Id = @Value)
                            WHEN @PropertyName = 'ProjectLead_Id' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'Status' THEN (SELECT Name FROM OrderStatusList WHERE Status = @Value)
                            WHEN @PropertyName = 'Category_Id' THEN (SELECT Name FROM ProductCategory WHERE Id = @Value)
                            WHEN @PropertyName = 'FieldOfExpertiseId' THEN (SELECT Name FROM FieldOfExpertise WHERE Id = @Value)
                            WHEN @PropertyName = 'ShipmentId' THEN (SELECT Name FROM Shipment WHERE Id = @Value)
                            WHEN @PropertyName = 'Responsible_Id' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'Updated_By' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'CompletedBy' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'Participant' THEN (
                                SELECT STRING_AGG(Name, ', ') 
                                FROM [User] 
                                WHERE Id IN (
                                    SELECT VALUE 
                                    FROM STRING_SPLIT(REPLACE(REPLACE(@Value, '[', ''), ']', ''), ',')
                                )
                            )
                            WHEN @PropertyName = 'Participant_Status' AND ISJSON(@Value) = 1 THEN 
                                (SELECT STRING_AGG(CONCAT(u.Name, '(', s.Name, ')'), ', ') 
                                 FROM OPENJSON(@Value) 
                                 WITH (
                                     userid INT '$.userid',
                                     state INT '$.state'
                                 ) p
                                 JOIN [User] u ON p.userid = u.Id
                                 JOIN OrderStatusList s ON p.state = s.Status)
                            WHEN @PropertyName = 'Responsible_Status' AND ISJSON(@Value) = 1 THEN 
                                (SELECT CONCAT(u.Name, '(', s.Name, ')') 
                                 FROM OPENJSON(@Value) 
                                 WITH (
                                     userid INT '$.userid',
                                     state INT '$.state'
                                 ) p
                                 JOIN [User] u ON p.userid = u.Id
                                 JOIN OrderStatusList s ON p.state = s.Status)
                            ELSE NULL
                        END
                    WHEN 'Customer' THEN
                        CASE 
                            WHEN @PropertyName = 'CurrencyId' THEN (SELECT Name FROM CurrencyList WHERE Id = @Value)
                            WHEN @PropertyName = 'Company_Id' THEN (SELECT Name FROM Customer WHERE Id = @Value)
                            WHEN @PropertyName = 'SaleTypeId' THEN (SELECT Name FROM CustomerSaleType WHERE Id = @Value)
                            WHEN @PropertyName = 'ResponsibleId' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'SecondaryResponsibleId' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'UpdatedBy' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            WHEN @PropertyName = 'Priority' THEN (SELECT Name FROM CustomerPriority WHERE Id = @Value)
                            WHEN @PropertyName = 'RentalInvoicePeriod' THEN (SELECT Name FROM PricePeriodForRental WHERE Value = @Value)
                            ELSE NULL
                        END
                    WHEN 'ServiceContract' THEN
                        CASE 
                            WHEN @PropertyName = 'CustomerId' THEN (SELECT Name FROM [Customer] WHERE Id = @Value)
                            WHEN @PropertyName = 'EquipmentId' THEN (SELECT CONCAT(Number, IIF(Machine IS NOT NULL, CONCAT(' ', Machine), NULL)) FROM [Equipment] WHERE Id = @Value)
                            WHEN @PropertyName = 'FacilityId' THEN (SELECT IIF(Short_Name is not null AND Short_Name != '', CONCAT(Short_Name, ', ', Address), Address) FROM [Building] WHERE Id = @Value)
                            WHEN @PropertyName = 'Type' THEN (SELECT Name FROM [ServiceContractType] WHERE Id = @Value)
                            WHEN @PropertyName = 'ResponsibleId' THEN (SELECT Name FROM [User] WHERE Id = @Value)
                            ELSE NULL
                        END
                    ELSE NULL
                 END;
END;