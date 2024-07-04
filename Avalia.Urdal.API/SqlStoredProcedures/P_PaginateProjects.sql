CREATE OR ALTER PROCEDURE [dbo].[P_PaginateProjects]  
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,  
    @customerid int,  
    @responsibleid  varchar(max),  
	@projectleadid int,  
	@status varchar(MAX)  
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
    (  
      SELECT  
       [Project].Id,  
       [Project].Number,  
       [Project].Name,  
       StartDate,  
       Customer_Id,  
       CP.Name AS CustomerName,  
       US.Initial AS ResponsibleName,  
       Emp.Name AS ProjectLead_Name,  
	   [Project].ProjectLead_Id,  
       [Project].Responsible_Id,  
       [Project].SharePoint_Id,  
       [Project].DepartmentId,  
	   [Project].Description,
       Department.Name as Department_Name,
	   ProjectStatusList.Name as Status_Name,
	   ProjectStatusList.Color as Status_Color,
       [Project].Status,  
       IIF(@customerid = 0, @customerid, Customer_Id) AS CustomerFilter,  
       IIF(@responsibleid = '', 0, Responsible_Id) AS ResponsibleFilter,  
	   IIF(@projectleadid = 0, @projectleadid, ProjectLead_Id) AS ProjectLeadFilter,  
	   IIF(@status = '', 0, Project.Status) AS StatusFilter  
	FROM [Project]  
	LEFT JOIN [dbo].[Customer] CP ON CP.Id = Customer_Id  
	LEFT JOIN [dbo].[User] US ON US.Id = Responsible_Id  
    LEFT JOIN [dbo].[User] Emp ON Emp.Id = ProjectLead_Id  
    LEFT JOIN Department ON Department.Id = [Project].DepartmentId
	LEFT JOIN ProjectStatusList ON ProjectStatusList.Status = Project.Status
    )  
    SELECT  
        Id,  
        Number,  
        Name,  
		Customer_Id,  
        CustomerName,  
        ResponsibleName,  
		ProjectLead_Name,  
		ProjectLead_Id,  
        Responsible_Id,  
        SharePoint_Id,  
        StartDate,
        Department_Name,
        Status,  
		Status_Name,
        Status_Color,
		Description,
		count(Records.Id) over() as Total
    FROM Records  
    WHERE  
    CustomerFilter = @customerid  
	AND ProjectLeadFilter = @projectleadid  
    AND ((ResponsibleFilter IN (select * FROM SplitString(@responsibleid, ','))))  
    AND  
        (  
        Number LIKE '%'+@search+'%'  
        OR Name LIKE '%'+@search+'%'  
        OR CustomerName LIKE '%'+@search+'%'  
        OR ResponsibleName LIKE '%'+@search+'%'  
		OR ProjectLead_Name LIKE '%'+@search+'%'  
        OR CONVERT(VARCHAR(25), Records.StartDate, 126) LIKE '%'+@search+'%'  
        OR Status_Name LIKE '%'+@search+'%'  
		OR Description LIKE '%'+@search+'%'  
       )  
 AND (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ',')))   
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 0 THEN Name END ASC,  
    CASE WHEN @sortcolumn = 'name' AND @order = 1 THEN Name END DESC,  
    CASE WHEN @sortcolumn = 'number' AND @order = 0 THEN Number END ASC,  
    CASE WHEN @sortcolumn = 'number' AND @order = 1 THEN Number END DESC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,  
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,  
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 0 THEN ResponsibleName END ASC,  
    CASE WHEN @sortcolumn = 'responsiblename' AND @order = 1 THEN ResponsibleName END DESC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 0 THEN StartDate END ASC,  
    CASE WHEN @sortcolumn = 'startdate' AND @order = 1 THEN StartDate END DESC,  
    CASE WHEN @sortcolumn = 'status' AND @order = 0 THEN Status END ASC,  
    CASE WHEN @sortcolumn = 'status' AND @order = 1 THEN Status END DESC,  
	CASE WHEN @sortcolumn = 'status_name' AND @order = 0 THEN Status_Name END ASC,  
    CASE WHEN @sortcolumn = 'status_name' AND @order = 1 THEN Status_Name END DESC,  
	CASE WHEN @sortcolumn = 'description' AND @order = 0 THEN Description END ASC,  
    CASE WHEN @sortcolumn = 'description' AND @order = 1 THEN Description END DESC,  
	CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 0 THEN ProjectLead_Name END ASC,  
    CASE WHEN @sortcolumn = 'projectlead_name' AND @order = 1 THEN ProjectLead_Name END DESC  
    offset @offset rows  
    FETCH NEXT @limit rows only  

	
EXEC sp_recompile P_PaginateProjects
END