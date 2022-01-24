ALTER PROCEDURE [dbo].[P_ToDoPaginate] -- P_ToDoPaginate 1,10,'','id',1,34,'' 
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@AssignedTo int,
	@TaskStatus varchar(200),
	@DueDate date=null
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
            tDo.IsNotificationSent,
		  IIF(@AssignedTo = 0, @AssignedTo, tDo.AssignedTo) AS AssignedFilter,
		  IIF(@TaskStatus = '', '', tDo.TaskStatus) AS TaskStatusFilter,
		  IIF(@DueDate = '', @DueDate, tDo.DueDate) AS DueDateFilter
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
 
 SELECT * INTO #TempSearchData 
  from CTE_Results   
   where AssignedFilter = @AssignedTo 
--and DueDate = @DueDate
	--AND TaskStatus LIKE '%'+@TaskStatus+'%'
		--AND (TaskStatus IN (SELECT * FROM [dbo].SplitString(@TaskStatus, ','))) 
--if @AssignedTo<>0	
--	begin
--	delete from #TempLocation where AssignedFilter<>@AssignedTo
--end
if @TaskStatus<>''	
	begin
	delete from #TempSearchData where (TaskStatus not in (SELECT * FROM [dbo].SplitString(@TaskStatus, ','))) 
	end
if @DueDate<>null	
	begin
	delete from #TempSearchData where DueDate<>@DueDate
	end
 
select * from #TempSearchData
drop table #TempSearchData

 SELECT tDo.Id,tDo.TaskStatus,tDo.DueDate INTO #TempCount  from ToDo as tDo 
    	inner join
			[User] as usr on usr.Id=tDo.AssignedTo
			 and 
        (  
        Title LIKE '%'+@search+'%'  
        OR TaskStatus LIKE '%'+@search+'%'
		OR usr.[Name] LIKE '%'+@search+'%'   )

if @TaskStatus<>''	
	begin
	delete from #TempCount where (TaskStatus not in (SELECT * FROM [dbo].SplitString(@TaskStatus, ','))) 
	end
if @DueDate<>null	
	begin
	delete from #TempCount where DueDate<>@DueDate
	end
	
select count(ID) as TotalRows from #TempCount
drop table #TempCount
END

-- P_ToDoPaginate 1,10,'','id',1,0,'','2022-01-20'