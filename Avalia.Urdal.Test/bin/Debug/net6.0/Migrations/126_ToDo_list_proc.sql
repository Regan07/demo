Create PROCEDURE [dbo].[P_ToDoPaginate] -- P_ToDoPaginate 1,10,'','id',1
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    ;WITH CTE_Results AS  
    (  
        SELECT  
            tDo.Id,  
            tDo.Title,  
			usr.[Name] as assignedToName,
			tDo.DueDate,
            tDo.TaskStatus ,
            tDo.IsNotificationSent
			FROM ToDo  as tDo
			inner join
			[User] as usr on usr.Id=tDo.AssignedTo
			 and 
        (  
        Title LIKE '%'+@search+'%'  OR 
		TaskStatus LIKE '%'+@search+'%' OR
		usr.[Name] LIKE '%'+@search+'%'  
		)
  
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN tDo.Id END ASC,  
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN tDo.Id END DESC,  
    CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN tDo.Title END ASC,  
    CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN tDo.Title END DESC,  
    CASE WHEN @sortcolumn = 'taskStatus' AND @order = 0 THEN tDo.TaskStatus END ASC,  
    CASE WHEN @sortcolumn = 'taskStatus' AND @order = 1 THEN tDo.TaskStatus END DESC ,
	CASE WHEN @sortcolumn = 'assignedToName' AND @order = 0 THEN usr.[Name] END ASC,  
    CASE WHEN @sortcolumn = 'assignedToName' AND @order = 1 THEN usr.[Name] END DESC 
	offset @offset rows  
    FETCH NEXT @limit rows only  
   )
  
select * from CTE_Results
 
select count(tDo.ID) as TotalRows from ToDo as tDo 
    	inner join
			[User] as usr on usr.Id=tDo.AssignedTo
			 and 
        (  
        Title LIKE '%'+@search+'%'  
        OR TaskStatus LIKE '%'+@search+'%'
		OR usr.[Name] LIKE '%'+@search+'%'   )
END  