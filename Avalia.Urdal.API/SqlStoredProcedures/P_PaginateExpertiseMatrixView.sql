CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateExpertiseMatrixView]
    -- Add the parameters for the stored procedure here
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  

	SELECT ET.Id AS ExpertiseId,
       U.Id AS UserId,
       CASE
           WHEN E.Expires IS NOT NULL
                AND E.Expires >= CAST(GETDATE() AS DATE) THEN 'green'
           ELSE 'red'
       END AS ExpertiseStatus,
       IIF(E.ExpertiseType IS NOT NULL, 1, 0) AS HasExpertise
	FROM ExpertiseType ET
	CROSS JOIN
		(SELECT *
		FROM [User]
		WHERE [User].Is_Active = 1
			AND ([User].IsSystemUser IS NULL
				OR [User].IsSystemUser = 0)) U
	LEFT JOIN
		(SELECT E.UserId,
				E.ExpertiseType,
				E.Expires,
				ROW_NUMBER() OVER (PARTITION BY E.UserId,
												E.ExpertiseType
									ORDER BY E.Expires DESC) AS RowNum
		FROM Expertise E) E ON ET.Id = E.ExpertiseType
	AND U.Id = E.UserId
	AND E.RowNum = 1
	WHERE E.ExpertiseType IS NOT NULL
	ORDER BY ET.Id,
				Username;

	EXEC sp_recompile P_PaginateExpertiseMatrixView
END