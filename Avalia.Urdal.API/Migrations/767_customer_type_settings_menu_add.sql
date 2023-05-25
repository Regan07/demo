INSERT INTO WebPage 
(Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey) VALUES
('Customer type', 'Customer type', 'Customer type', 'Customer type', 1, '/customer_priority', 'mdi-marker-check',
(select Order_No - 1 from WebPage where Path = '/discountgroups'), 0, (select Parent_Id from WebPage where Path = '/discountgroups' and Is_Setting_Page = 1),
1, 'layout.customerType')

INSERT INTO WebPage 
(Name_EN, Name_NO, Name_PO, Name_SW, IsEnabled, Path, Icon, Order_No, Is_Mobile_Page, Parent_Id, Is_Setting_Page, TranslationKey) VALUES
('Timer earning & discount', 'Timer earning & discount', 'Timer earning & discount', 'Timer earning & discount', 1, '/timer_discount_earning', 'mdi-percent',
(select Order_No + 1 from WebPage where Path = '/discountgroups'), 0, (select Parent_Id from WebPage where Path = '/discountgroups' and Is_Setting_Page = 1),
1, 'layout.timerEarningAndDiscount')