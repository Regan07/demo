CREATE OR ALTER PROCEDURE [dbo].[P_PaginateExpertiseMatrixView]
    -- Add the parameters for the stored procedure here
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

	SELECT
    ET.Id as ExpertiseId,
	U.Id as UserId,
    CASE 
		WHEN E.ExpertiseType IS NOT NULL 
			THEN
				CASE WHEN E.Expires is not null AND E.Expires >= CAST(GETDATE() AS DATE)
					THEN 'green'
					ELSE 'red'
				END
		ELSE '' 
	END AS ExpertiseStatus,
	IIF(E.ExpertiseType IS NOT NULL, 1, 0) As HasExpertise
	FROM
		ExpertiseType ET
	CROSS JOIN
	 (SELECT * FROM [User] WHERE [User].Is_Active = 1 AND ([User].IsSystemUser is null OR [User].IsSystemUser = 0)) U
	LEFT JOIN
		Expertise E ON ET.Id = E.ExpertiseType AND U.Id = E.UserId
	ORDER BY
		ET.Id, Username; 
END