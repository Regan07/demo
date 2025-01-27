 INSERT INTO UserIntegrationReference (UserId, PowerOfficeId)
SELECT 
    Id AS UserId,
    PowerOfficeCode AS PowerOfficeId
FROM 
    [User]
WHERE 
    PowerOfficeCode IS NOT NULL; 