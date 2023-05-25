
Update WebPage Set 
Parent_Id = (Select Parent_Id from WebPage Where Path = '/customer_priority')
,Order_No = (Select Order_No from WebPage Where Path = '/customer_priority') Where Path = '/customersaletypes'
