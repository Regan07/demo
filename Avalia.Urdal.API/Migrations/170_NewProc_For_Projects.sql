Go
IF EXISTS (select * from dbo.sysobjects where id = object_id(N'[dbo].[P_GetMyProjectsWithGlobalState]') and OBJECTPROPERTY(id, N'IsProcedure') = 1)
DROP PROCEDURE [dbo].[P_GetMyProjectsWithGlobalState]
Go
-- =============================================  
-- Author:  <Author,,Name>  
-- Create date: <Create Date,,>  
-- Description: <Description,,>  
-- =============================================  
CREATE PROCEDURE [dbo].[P_GetMyProjectsWithGlobalState]  -- P_GetMyProjectsWithGlobalState 35
 -- Add the parameters for the stored procedure here  
 @user_id int  
AS  
BEGIN  
 -- SET NOCOUNT ON added to prevent extra result sets from  
 -- interfering with SELECT statements.  
 SET NOCOUNT ON;  
  
    -- Insert statements for procedure here  
 WITH Records AS (  
  SELECT   
 DISTINCT  
 [Project].Id,  
 [Project].Customer_Id,  
 [Project].Number,  
 [Project].Name,  
 [Project].StartDate,  
 [Project].EndDate,  
 [Project].Category_Id,  
 [Project].Status,  
 [Project].Responsible_Id,  
 [Project].Description,  
 [Project].Updated_On,  
 [Project].Updated_By,  
 [Project].SharePoint_Id,  
 [Project].SharePoint_Link,  
 [Project].ProjectLead_Id,  
 CP.Name AS CustomerName,  
 Responsible_Status,  
 (Select TOP(1) OrderParticipantStatus.State FROM OrderParticipantStatus WHERE OrderParticipantStatus.OrderId = [Project].Id AND OrderParticipantStatus.UserId = @user_id) AS Participant_State  
 FROM [Project]  
 LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
 WHERE  
 [Project].Responsible_Id = @user_id  
 OR  
 [Project].ProjectLead_Id = @user_id  
 )  
  
 SELECT  
 Records.Id,  
 Records.Customer_Id as CustomerId,  
 Records.Number,  
 Records.Name,  
 Records.StartDate,  
 Records.EndDate,  
 Records.Category_Id,  
 Records.Status,  
 Records.Responsible_Id,  
 Records.Description,  
 Records.Updated_On,  
 Records.Updated_By,  
 Records.SharePoint_Id,  
 Records.SharePoint_Link,  
 Records.ProjectLead_Id,  
 Records.CustomerName  
 FROM   
 Records  
 WHERE   
   
 Records.Status != 3 AND Records.Status != 4 AND Records.Status != 5  
END  

Go
