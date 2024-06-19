CREATE OR ALTER PROCEDURE [dbo].[P_PaginateProductionWorkList] 
	-- Add the parameters for the stored procedure here
	@offset int,
    @limit int,
    @search varchar(255),
    @sortcolumn varchar(50),
    @order int,
	@assignedToIds varchar(max),
	@typeIds varchar(max),
	@status varchar(MAX)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	WITH Records AS
    (
		SELECT
			po.[Id],
			po.Number,
			po.Order_Date,
			c.Name AS CustomerName,
			c.Phone as CustomerPhone,
			c.Phone_Dialcode as CustomerPhone_DailCode,
			(select CASE WHEN c.IsPrivateCustomer = 1 THEN c.Phone ELSE ct.MobilePhone END) as Mobile,
			ot.Name AS OrderTypeName,
			po.[Comments],
			o.EndDate AS OrderEndDate,
			po.SaleOrderId,
			o.SharePoint_Id as OrderSharepointId,
			o.Responsible_Id as OrderResponsibleId,
			o.Participant as OrderParticipant,
			o.ProjectLead_Id as OrderProjectLeadId,
			o.Status as OrderStatus,
			o.CustomerId,
			o.CustomerEmail,
			apo.StartDate as AppointmentDate,
			cmt.ShortName as AppointmentType,
			osl.Name AS OrderStatusName,
			(
				SELECT WorkOrderColumn.Id, WorkOrderColumn.Name, wfs.ShortName,
					(SELECT
						CASE
							WHEN jsonVal.Id = WorkOrderColumn.Id THEN jsonVal.Comments
							ELSE NULL
						END AS Comments) as Comments
				FROM WorkOrderColumn
				OUTER  APPLY (
					SELECT Id, Comments
					FROM OPENJSON(po.WorkOrderTypes) WITH (Id int, Comments varchar(max))
					WHERE Id = WorkOrderColumn.Id
				) AS jsonVal
				OUTER APPLY (
					SELECT TOP 1 pp.[Order_Id], (select WorkflowState.Id from WorkflowState where WorkflowState.IsFirstStep = 1) as Status
					FROM [ProductionProduct] AS pp
					LEFT JOIN Product ON Product.Id = pp.Product_Id
					WHERE pp.[Order_Id] = po.[Id] and Product.ProdDisplayWorkColumn = WorkOrderColumn.Id
					ORDER BY Status DESC

					UNION

					SELECT TOP 1 poi.[Order_Id], poi.Status FROM [ProductionOrderItem] AS poi
					LEFT JOIN Product ON Product.Id = poi.Product_Id
					WHERE poi.[Order_Id] = po.[Id] and Product.ProdDisplayWorkColumn = WorkOrderColumn.Id
					ORDER BY poi.Status DESC
				) AS poi
				LEFT JOIN WorkflowState as wfs ON wfs.Id = poi.Status
				ORDER BY wfs.Position asc
				FOR JSON PATH
			) AS WorkOrderColumnsTypes,
		IIF(@status = '', 0, o.Status) AS StatusFilter,
		(select TOP(1) * FROM SplitString(@assignedToIds, ',') Intersect (Select * FROM SplitString(SUBSTRING(Participant, 2, LEN(Participant) - 2), ','))) AS ParticipantCount,
		IIF(@assignedToIds = '', 0, o.Responsible_Id) AS ResponsibleFilter
		FROM [ProductionOrder] AS po
		LEFT JOIN [Order] AS o ON o.Id = po.SaleOrderId
		LEFT JOIN [Customer] AS c ON c.Id = o.CustomerId
		LEFT JOIN [Contact] AS ct ON ct.Id = c.Contact_Id
		LEFT JOIN [OrderType] AS ot ON ot.Id = o.Type_Id
		LEFT JOIN [OrderStatusList] AS osl ON osl.Id = o.Status
		LEFT JOIN (
			SELECT OrderId, MIN(StartDate) AS StartDate, Type as AppointmentType
			FROM [Appointment]
			GROUP BY OrderId, Type
		) AS apo ON o.Id = apo.OrderId
		LEFT JOIN [CalendarMeetingType] as cmt ON cmt.Id = AppointmentType
 		WHERE (@typeIds = '' OR (o.Type_Id IN (SELECT value FROM OPENJSON(@typeIds))))
	)
	select *, count(Records.Id) over() as Total from Records
	where (StatusFilter IN (SELECT * FROM [dbo].SplitString(@status, ','))) 
		AND ((ResponsibleFilter IN (select * FROM SplitString(@assignedToIds, ','))) OR  (ParticipantCount > 0))
		AND (
			Id LIKE '%'+@search+'%'
			OR CustomerName LIKE '%'+@search+'%'
			OR Mobile LIKE '%'+@search+'%'
			OR Comments LIKE '%'+@search+'%'
			OR OrderEndDate LIKE '%'+@search+'%'
			OR OrderTypeName LIKE '%'+@search+'%'
			OR AppointmentDate LIKE '%'+@search+'%'
		)

	ORDER BY
    CASE WHEN @sortcolumn = 'customername' AND @order = 0 THEN Records.CustomerName END ASC,
    CASE WHEN @sortcolumn = 'customername' AND @order = 1 THEN Records.CustomerName END DESC,
    CASE WHEN @sortcolumn = 'mobile' AND @order = 0 THEN Records.Mobile END ASC,
	CASE WHEN @sortcolumn = 'mobile' AND @order = 1 THEN Records.Mobile END DESC,
	CASE WHEN @sortcolumn = 'comments' AND @order = 0 THEN Records.Comments END ASC,
	CASE WHEN @sortcolumn = 'comments' AND @order = 1 THEN Records.Comments END DESC,
	CASE WHEN @sortcolumn = 'orderenddate' AND @order = 0 THEN Records.OrderEndDate END ASC,
	CASE WHEN @sortcolumn = 'orderenddate' AND @order = 1 THEN Records.OrderEndDate END DESC,
	CASE WHEN @sortcolumn = 'appointmentdate' AND @order = 0 THEN Records.AppointmentDate END ASC,
	CASE WHEN @sortcolumn = 'appointmentdate' AND @order = 1 THEN Records.AppointmentDate END DESC
    offset @offset rows
    FETCH NEXT @limit rows only
		
EXEC sp_recompile P_PaginateProductionWorkList

END