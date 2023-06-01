UPDATE [dbo].[ListConfiguration]
SET VisibleColumns = '["name","email","mobilenumber","startdate","startat", "endat"]'
WHERE Module = 'appointment_list';