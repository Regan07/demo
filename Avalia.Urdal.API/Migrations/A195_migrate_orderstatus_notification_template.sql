
Update OrderStatusList  Set CanSendNotification =  (Select CanSendNotification from OrderStatusNotification Where OrderStatusList.Status = OrderStatusNotification.DefaultId);

Update OrderStatusList  Set MailTemplate =  (Select NotificationTemplate from OrderStatusNotification Where OrderStatusList.Status = OrderStatusNotification.DefaultId);


Delete From WebPage Where Path  = '/order_status' And Is_Setting_Page = 1;