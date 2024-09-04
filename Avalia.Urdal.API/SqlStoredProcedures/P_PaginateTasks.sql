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
    SET NOCOUNT ON;

    -- Filter tasks based on AssignedTo user and other parameters
    WITH TaskRecords AS
    (
        SELECT
            tDo.Id,
            tDo.Title,
            tDo.DueDate,
            tDo.AssignedTo,
            tDo.TaskStatusId,
            tDo.IsNotificationSent,
            tDo.ProjectId,
            [project].Number AS OrderNumber,
            [project].Name AS OrderName,
            [project].Id AS OrderId,
            tDo.CustomerId,
            tDo.EquipmentId,
            tDo.InternalEquipment_Id,
            tDo.Comments,
            TaskType.Name AS TypeName,
            Customer.Name AS CustomerName,
            Equipment.Machine AS EquipmentName,
            InternalEquipment.Machine AS InternalEquipmentName,
            taskStatus.name AS TaskStatus,
            hseCircle.Id AS HSECircleId,
            hseCircle.Name AS HSECircleName,
            hseWheel.Name AS HSEWheelName,
            IIF(@AssignedTo = 0, @AssignedTo, ta.UserId) AS AssignedFilter, -- Filter based on AssignedTo
            IIF(@TaskStatus = '', @TaskStatus, tDo.TaskStatusId) AS TaskStatusFilter,
            IIF(@hseCircleIds = '', @hseCircleIds, tDo.HSECircleId) AS HSECircleFilter,
            IIF(@DueDate = '1900-01-01', CAST(@DueDate AS DATE), tDo.DueDate) AS DueDateFilter
        FROM [dbo].[ToDo] AS tDo
        LEFT JOIN TaskAssignee AS ta ON ta.TaskId = tDo.Id -- Join TaskAssignee table
        LEFT JOIN [dbo].[User] AS usr ON usr.Id = ta.UserId -- Join User table to get names
        LEFT JOIN [dbo].[Order] AS project ON project.Id = tDo.ProjectId
        LEFT JOIN Customer ON Customer.Id = tDo.CustomerId
        LEFT JOIN Equipment ON Equipment.Id = tDo.EquipmentId
        LEFT JOIN InternalEquipment ON InternalEquipment.Id = tDo.InternalEquipment_Id
        LEFT JOIN ToDoStatusType AS taskStatus ON taskStatus.id = tDo.TaskStatusId
        LEFT JOIN TaskType ON TaskType.id = tDo.TypeId
        LEFT JOIN HSECircle AS hseCircle ON hseCircle.Id = tDo.HSECircleId
        LEFT JOIN HSEWheel AS hseWheel ON hseWheel.Id = hseCircle.HSEWheelId
        WHERE
            (@projectId = 0 OR @projectId = tDo.ProjectId)
            AND (@customerId = 0 OR @customerId = tDo.CustomerId)
            AND (@internalequipmentId = 0 OR @internalequipmentId = tDo.InternalEquipment_Id)
            AND (@equipmentId = 0 OR @equipmentId = tDo.EquipmentId)
            AND (@AssignedTo = 0 OR ta.UserId = @AssignedTo) -- Filter based on AssignedTo
        GROUP BY
            tDo.Id, 
            tDo.Title, 
            tDo.DueDate, 
            tDo.AssignedTo, 
            tDo.TaskStatusId, 
            tDo.IsNotificationSent,
            tDo.ProjectId, 
            [project].Number,
            [project].Name,
            [project].Id,
            tDo.CustomerId,
            tDo.EquipmentId,
            tDo.InternalEquipment_Id,
            tDo.Comments,
            TaskType.Name,
            Customer.Name,
            Equipment.Machine,
            InternalEquipment.Machine,
            taskStatus.name,
            hseCircle.Id,
            hseCircle.Name,
            hseWheel.Name,
            IIF(@AssignedTo = 0, @AssignedTo, ta.UserId),
            IIF(@TaskStatus = '', @TaskStatus, tDo.TaskStatusId),
            IIF(@hseCircleIds = '', @hseCircleIds, tDo.HSECircleId),
            IIF(@DueDate = '1900-01-01', CAST(@DueDate AS DATE), tDo.DueDate)
    ),
    AggregatedRecords AS
    (
        SELECT
            r.Id,
            r.Title,
            STRING_AGG(usr.[Name], ', ') AS AssignedToName, -- Aggregate names without filtering
            r.DueDate,
            r.AssignedTo,
            r.TaskStatusId,
            r.IsNotificationSent,
            r.ProjectId,
            r.OrderNumber,
            r.OrderName,
            r.OrderId,
            r.CustomerId,
            r.EquipmentId,
            r.InternalEquipment_Id,
            r.Comments,
            r.TypeName,
            r.CustomerName,
            r.EquipmentName,
            r.InternalEquipmentName,
            r.TaskStatus,
            r.HSECircleId,
            r.HSECircleName,
            r.HSEWheelName,
            r.TaskStatusFilter,
            r.HSECircleFilter,
            r.DueDateFilter
        FROM TaskRecords r
        LEFT JOIN TaskAssignee ta ON ta.TaskId = r.Id
        LEFT JOIN [dbo].[User] usr ON usr.Id = ta.UserId
        GROUP BY
            r.Id, r.Title, r.DueDate, r.AssignedTo, r.TaskStatusId, r.IsNotificationSent,
            r.ProjectId, r.OrderNumber, r.OrderName, r.OrderId, r.CustomerId,
            r.EquipmentId, r.InternalEquipment_Id, r.Comments, r.TypeName,
            r.CustomerName, r.EquipmentName, r.InternalEquipmentName,
            r.TaskStatus, r.HSECircleId, r.HSECircleName, r.HSEWheelName,
            r.TaskStatusFilter, r.HSECircleFilter, r.DueDateFilter
    )
    SELECT
        Id,
        Title,
        AssignedToName,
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
        COUNT(Id) OVER() AS Total
    FROM AggregatedRecords
    WHERE
        (@AssignedTo = 0 OR AssignedToName LIKE '%' + (SELECT Name FROM [dbo].[User] WHERE Id = @AssignedTo) + '%')
        AND (TaskStatusFilter IN (SELECT * FROM SplitString(@TaskStatus, ',')))
        AND (HSECircleFilter IN (SELECT * FROM SplitString(@hseCircleIds, ',')))
        AND DueDateFilter = @DueDate
        AND
        (
            Title LIKE '%' + @search + '%'
            OR Comments LIKE '%' + @search + '%'
            OR AssignedToName LIKE '%' + @search + '%'
            OR TaskStatus LIKE '%' + @search + '%'
            OR OrderName LIKE '%' + @search + '%'
            OR OrderNumber LIKE '%' + @search + '%'
            OR EquipmentName LIKE '%' + @search + '%'
            OR CustomerName LIKE '%' + @search + '%'
            OR COALESCE(FORMAT(DueDate, 'dd.MM.yyyy'), NULL) LIKE '%' + @search + '%'
        )
    ORDER BY
        CASE WHEN @sortcolumn = 'id' AND @order = 0 THEN Id END ASC,
        CASE WHEN @sortcolumn = 'id' AND @order = 1 THEN Id END DESC,
        CASE WHEN @sortcolumn = 'title' AND @order = 0 THEN Title END ASC,
        CASE WHEN @sortcolumn = 'title' AND @order = 1 THEN Title END DESC,
        CASE WHEN @sortcolumn = 'duedate' AND @order = 0 THEN DueDate END ASC,
        CASE WHEN @sortcolumn = 'duedate' AND @order = 1 THEN DueDate END DESC,
        CASE WHEN @sortcolumn = 'assignedtoname' AND @order = 0 THEN AssignedToName END ASC,
        CASE WHEN @sortcolumn = 'assignedtoname' AND @order = 1 THEN AssignedToName END DESC,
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
    OFFSET @offset ROWS
    FETCH NEXT @limit ROWS ONLY;

    EXEC sp_recompile P_PaginateTasks;
END