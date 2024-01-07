Update WebPage 
	Set ModuleId = 'hms_settings'
Where Is_Setting_Page = 1 AND (Parent_Id = (Select Top(1) Parent_Id From WebPage Where Path = 'hms_wheel_settings') OR Id = (Select Top(1) Parent_Id From WebPage Where Path = 'hms_wheel_settings'))

Go