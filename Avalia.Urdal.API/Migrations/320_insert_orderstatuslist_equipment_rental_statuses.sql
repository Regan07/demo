INSERT INTO [dbo].[OrderStatusList]
           ([Status]
           ,[IsDefault]
           ,[SetsEndDate]
           ,[UserRolesAccess]
           ,[Color])
     VALUES
           (6,0,null,null,'#F44336'),
           (7,0,null,null,'#FB8C00')

UPDATE [OrderStatusList] Set Color = '#00796B' Where Id = 1;
UPDATE [OrderStatusList] Set Color = '#FFEE58' Where Id = 2;
UPDATE [OrderStatusList] Set Color = '#66BB6A' Where Id = 3;
UPDATE [OrderStatusList] Set Color = '#455A64' Where Id = 4;
UPDATE [OrderStatusList] Set Color = '#448AFF' Where Id = 5;