UPDATE WebPage
SET Parent_Id = (Select Id from WebPage where Name_NO = 'Malverk')
WHERE Path in (
  '/default_mail_contents',
  '/default_sms_contents',
  '/mail_templates',
  '/first_page_template',
  '/sms_templates',
  '/default_term_contents',
  '/notification_template'
);

UPDATE WebPage SET Order_No = 19 WHERE Name_EN = 'General Settings' and Parent_Id = 0;
UPDATE WebPage SET Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and Parent_Id = 0 and Is_Setting_Page = 1) WHERE Name_EN = 'System configuration' and Parent_Id = 0 and Is_Setting_Page = 1;
UPDATE WebPage SET Parent_Id = (Select Id from WebPage where Name_EN = 'System settings' and Parent_Id = 0 and Is_Setting_Page = 1) WHERE Name_EN = 'Iframe dashaboard' and Parent_Id = 0 and Is_Setting_Page = 1;
UPDATE WebPage SET Parent_Id = (Select Id from WebPage where Name_EN = 'Order' and Parent_Id = 0 and Is_Setting_Page = 1)  WHERE Name_EN = 'Order Status Notification' and Parent_Id = 0 and Is_Setting_Page = 1;
UPDATE WebPage SET Parent_Id = (Select Id from WebPage where Name_EN = 'User' and Parent_Id = 0 and Is_Setting_Page = 1)  WHERE Name_EN = 'Expertise Type' and Parent_Id = 0 and Is_Setting_Page = 1;
UPDATE WebPage SET Name_NO = 'Bruker' WHERE Name_NO = 'User' and Parent_Id = 0 and Is_Setting_Page = 1;