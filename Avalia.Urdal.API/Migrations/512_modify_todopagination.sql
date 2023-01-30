ALTER PROCEDURE [dbo].[P_ToDoPaginate] -- P_ToDoPaginate 0,10,'','id',1,0,'','' --2022-01-20
    -- Add the parameters for the stored procedure here  
    @offset int,  
    @limit int,  
    @search varchar(255),  
    @sortcolumn varchar(50),  
    @order int,
	@AssignedTo int,
	@TaskStatus varchar(200),
	@DueDate date=null,
	@projectId int,
	@customerId int,
	@equipmentId int
AS  
BEGIN  
 
---select @AssignedTo,@DueDate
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
			tDo.AssignedTo,
            tDo.TaskStatusId ,
            tDo.IsNotificationSent,
			tDo.ProjectId,
			[project].Number as OrderNumber,
			[project].Name as OrderName,
			[project].Id as OrderId,
			tDo.CustomerId,
			tDo.EquipmentId,
			Customer.Name as CustomerName,
			Equipment.Machine as EquipmentName,
		IIF(@AssignedTo = 0, @AssignedTo, tDo.AssignedTo) AS AssignedFilter,
		IIF(@TaskStatus = '',@TaskStatus, tDo.TaskStatusId) AS TaskStatusFilter,
		IIF(@DueDate ='1900-01-01', cast(@DueDate as date), tDo.DueDate) AS DueDateFilter
		FROM [dbo].[ToDo]  as tDo
		LEFT JOIN [dbo].[User] as usr on usr.Id=tDo.AssignedTo
		LEFT JOIN [dbo].[Order] as project on project.Id = tDo.ProjectId
		LEFT JOIN Customer ON Customer.Id = tDo.CustomerId
		LEFT JOIN Equipment ON Equipment.Id = tDo.EquipmentId
		
   )
 select cts.*,taskStatus.name as TaskStatus from CTE_Results as cts
 INNER JOIN
 ToDoStatusType as taskStatus on taskStatus.id=cts.TaskStatusId
    AND AssignedFilter = @AssignedTo 
	AND (@projectId = 0 OR (@projectId != 0 AND @projectId = ProjectId))
	AND (@customerId = 0 OR (@customerId != 0 AND @customerId = CustomerId))
	AND (@equipmentId = 0 OR (@equipmentId != 0 AND @equipmentId = EquipmentId))
	AND ( TaskStatusFilter IN (select * FROM SplitString(@TaskStatus, ',')))
	And DueDateFilter=@DueDate
	AND
        (
        Title LIKE '%'+@search+'%'
        --OR assignedToName LIKE '%'+@search+'%'
        --OR TaskStatus LIKE '%'+@search+'%'
        )
		 ORDER BY
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN cts.Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN cts.Id END DESC,
    CASE WHEN @sortcolumn = 'assignedToName' AND @order = 0 THEN assignedToName END ASC,
    CASE WHEN @sortcolumn = 'assignedToName' AND @order = 1 THEN assignedToName END DESC,
    CASE WHEN @sortcolumn = 'TaskStatus' AND @order = 0 THEN taskStatus.name END ASC,
    CASE WHEN @sortcolumn = 'TaskStatus' AND @order = 1 THEN taskStatus.name END DESC,
	CASE WHEN @sortcolumn = 'ordernumber' AND @order = 0 THEN cts.OrderNumber END ASC,
    CASE WHEN @sortcolumn = 'ordernumber' AND @order = 1 THEN cts.OrderNumber END DESC,
	CASE WHEN @sortcolumn = 'ordername' AND @order = 0 THEN cts.OrderName END ASC,
    CASE WHEN @sortcolumn = 'ordername' AND @order = 1 THEN cts.OrderName END DESC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN cts.CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN cts.CustomerName END DESC,
	CASE WHEN @sortcolumn = 'equipmentname' AND @order = 0 THEN cts.EquipmentName END ASC,
    CASE WHEN @sortcolumn = 'equipmentname' AND @order = 1 THEN cts.EquipmentName END DESC
  offset @offset rows
    FETCH NEXT @limit rows only
	 
 
 SELECT tDo.Id,tDo.TaskStatusId,tDo.DueDate INTO #TempCount  from ToDo as tDo 
    	INNER JOIN
			[User] as usr on usr.Id=tDo.AssignedTo
			 AND  ( Title LIKE '%'+@search+'%' )

if @TaskStatus<>''	
	begin
	delete from #TempCount where (TaskStatusId not in (SELECT * FROM [dbo].SplitString(@TaskStatus, ','))) 
	end
if @DueDate!=''		
	begin
	delete from #TempCount where DueDate<>@DueDate and DueDate is null
	end
	
select count(ID) as TotalRows from #TempCount
drop table #TempCount
END