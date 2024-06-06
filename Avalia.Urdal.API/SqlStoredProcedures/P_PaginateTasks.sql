CREATE OR ALTER   PROCEDURE [dbo].[P_PaginateTasks]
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
	@equipmentId int,
	@internalequipmentId int,
	@hseCircleIds varchar(MAX)
AS  
BEGIN  
    -- SET NOCOUNT ON added to prevent extra result sets from  
    -- interfering with SELECT statements.  
    SET NOCOUNT ON;  
    WITH Records AS  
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
			tDo.InternalEquipment_Id,
			tDo.Comments,
			TaskType.Name as TypeName,
			Customer.Name as CustomerName,
			Equipment.Machine as EquipmentName,
			InternalEquipment.Machine as InternalEquipmentName,
			taskStatus.name as TaskStatus,
			hseCircle.Id as HSECircleId,
			hseCircle.Name as HSECircleName,
			hseWheel.Name as HSEWheelName,
		IIF(@AssignedTo = 0, @AssignedTo, tDo.AssignedTo) AS AssignedFilter,
		IIF(@TaskStatus = '',@TaskStatus, tDo.TaskStatusId) AS TaskStatusFilter,
		IIF(@hseCircleIds = '', @hseCircleIds, tDo.HSECircleId) AS HSECircleFilter,
		IIF(@DueDate ='1900-01-01', cast(@DueDate as date), tDo.DueDate) AS DueDateFilter
		FROM [dbo].[ToDo]  as tDo
		LEFT JOIN [dbo].[User] as usr on usr.Id=tDo.AssignedTo
		LEFT JOIN [dbo].[Order] as project on project.Id = tDo.ProjectId
		LEFT JOIN Customer ON Customer.Id = tDo.CustomerId
		LEFT JOIN Equipment ON Equipment.Id = tDo.EquipmentId
		LEFT JOIN InternalEquipment ON InternalEquipment.Id = tDo.InternalEquipment_Id
		LEFT JOIN ToDoStatusType as taskStatus on taskStatus.id= tDo.TaskStatusId
		LEFT JOIN TaskType on TaskType.id= tDo.TypeId
		LEFT JOIN HSECircle as hseCircle on hseCircle.Id= tDo.HSECircleId
		LEFT JOIN HSEWheel as hseWheel on hseWheel.Id= hseCircle.HSEWheelId
		WHERE
		(@projectId = 0 OR @projectId = tDo.ProjectId)
		AND (@customerId = 0 OR @customerId = tDo.CustomerId)
		AND (@internalequipmentId = 0 OR @internalequipmentId = tDo.InternalEquipment_Id)
		AND (@equipmentId = 0 OR @equipmentId = tDo.EquipmentId)
    )  
    SELECT  
        Id,  
        Title,  
        assignedToName,  
		DueDate,  
        AssignedTo,  
        TaskStatusId,  
        IsNotificationSent,
		ProjectId, 
		OrderNumber,
		OrderName,
		Comments,
		OrderId,
		CustomerId,
		EquipmentId,
		InternalEquipment_Id,
		TypeName,
		CustomerName,
		EquipmentName,
		InternalEquipmentName,
		TaskStatus,
		HSECircleId,
		HSECircleName,
		HSEWheelName,
		count(Id) over() as Total
    FROM Records  
    WHERE  
    AssignedFilter = @AssignedTo 
	AND (TaskStatusFilter IN (select * FROM SplitString(@TaskStatus, ',')))
	AND (HSECircleFilter IN (select * FROM SplitString(@hseCircleIds, ',')))
	And DueDateFilter= @DueDate
	AND
        (
        Title LIKE '%'+@search+'%'
        OR Comments LIKE '%'+@search+'%'
        OR assignedToName LIKE '%'+@search+'%'
        OR TaskStatus LIKE '%'+@search+'%'
		OR OrderName LIKE '%'+@search+'%'
		OR OrderNumber LIKE '%'+@search+'%'
        OR EquipmentName LIKE '%'+@search+'%'
        OR CustomerName LIKE '%'+@search+'%'
		OR COALESCE(FORMAT(DueDate, 'dd.MM.yyyy'), null) LIKE '%' + @search + '%'
    ) 
    ORDER BY  
    CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
    CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
	CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,
    CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC,
	CASE WHEN @sortcolumn = 'duedate' AND @order = 0 THEN DueDate END ASC,
    CASE WHEN @sortcolumn = 'duedate' AND @order = 1 THEN DueDate END DESC,
    CASE WHEN @sortcolumn = 'assignedtoname' AND @order = 0 THEN assignedToName END ASC,
    CASE WHEN @sortcolumn = 'assignedtoname' AND @order = 1 THEN assignedToName END DESC,
	CASE WHEN @sortcolumn = 'typename' AND @order = 0 THEN TypeName END ASC,
    CASE WHEN @sortcolumn = 'typename' AND @order = 1 THEN TypeName END DESC,
	CASE WHEN @sortcolumn = 'taskstatus' AND @order = 0 THEN TaskStatus END ASC,
    CASE WHEN @sortcolumn = 'taskstatus' AND @order = 1 THEN TaskStatus END DESC,
	CASE WHEN @sortcolumn = 'ordernumber' AND @order = 0 THEN OrderNumber END ASC,
    CASE WHEN @sortcolumn = 'ordernumber' AND @order = 1 THEN OrderNumber END DESC,
	CASE WHEN @sortcolumn = 'comments' AND @order = 0 THEN Comments END ASC,
    CASE WHEN @sortcolumn = 'comments' AND @order = 1 THEN Comments END DESC,
	CASE WHEN @sortcolumn = 'ordername' AND @order = 0 THEN OrderName END ASC,
    CASE WHEN @sortcolumn = 'ordername' AND @order = 1 THEN OrderName END DESC,
	CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN CustomerName END DESC,
	CASE WHEN @sortcolumn = 'equipmentname' AND @order = 0 THEN EquipmentName END ASC,
    CASE WHEN @sortcolumn = 'equipmentname' AND @order = 1 THEN EquipmentName END DESC,
	CASE WHEN @sortcolumn = 'internalequipmentname' AND @order = 0 THEN InternalEquipmentName END ASC,
    CASE WHEN @sortcolumn = 'internalequipmentname' AND @order = 1 THEN InternalEquipmentName END DESC,
	CASE WHEN @sortcolumn = 'hsewheelname' AND @order = 0 THEN HSEWheelName END ASC,
    CASE WHEN @sortcolumn = 'hsewheelname' AND @order = 1 THEN HSEWheelName END DESC,
	CASE WHEN @sortcolumn = 'hsecirclename' AND @order = 0 THEN HSECircleName END ASC,
    CASE WHEN @sortcolumn = 'hsecirclename' AND @order = 1 THEN HSECircleName END DESC,
	CASE WHEN @sortcolumn = 'hsecircleid' AND @order = 0 THEN HSECircleName END ASC,
    CASE WHEN @sortcolumn = 'hsecircleid' AND @order = 1 THEN HSECircleName END DESC
    offset @offset rows  
    FETCH NEXT @limit rows only  

EXEC sp_recompile P_PaginateTasks
END