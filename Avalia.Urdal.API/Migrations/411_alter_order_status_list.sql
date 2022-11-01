-- uncheck if the status is not internal
Update [OrderStatusList] Set [IsInternal] = 0 Where [Status] = 0;

-- update the internal status names
UPDATE [OrderStatusList] Set Name = 'toBeAssigned' Where Status = 1;
UPDATE [OrderStatusList] Set Name = 'onGoing' Where Status = 2;
UPDATE [OrderStatusList] Set Name = 'completed' Where Status = 3;
UPDATE [OrderStatusList] Set Name = 'controlled' Where Status = 4;
UPDATE [OrderStatusList] Set Name = 'invoiced' Where Status = 5;
UPDATE [OrderStatusList] Set Name = 'onService' Where Status = 6;
UPDATE [OrderStatusList] Set Name = 'paused' Where Status = 7;

-- set the id value to status
Update [OrderStatusList] Set [Status] = [Id] Where [Status] = 0;