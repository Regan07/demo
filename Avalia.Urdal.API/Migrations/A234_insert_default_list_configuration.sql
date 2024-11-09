Delete From [ListConfiguration] Where [Module] = 'customer_portal_equipments_list';

Go

DECLARE @inspectionControlType NVARCHAR(MAX);
SET @inspectionControlType = 'inspectionControlType_' + CAST((SELECT Top (1) Id FROM InspectionControlType) AS NVARCHAR);

INSERT [dbo].[ListConfiguration] ([VisibleColumns], [Module], [UserId]) VALUES (N'["number","serial_number","customer_name","fabricate_name","model_name","type_name","category_name","' + @inspectionControlType + '"]', N'customer_portal_equipments_list', -1);

GO