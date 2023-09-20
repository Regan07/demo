
UPDATE  WebPage SET ModuleId = 'checklist' where [Path] = '/checklist_forms' and Is_Setting_Page = 1

UPDATE  WebPage SET ModuleId = 'checklist' where [Path] = '/properties' and Is_Setting_Page = 1

UPDATE  WebPage SET ModuleId = 'checklist' where [Path] = '/checklist_category' and Is_Setting_Page = 1

UPDATE  WebPage SET ModuleId = 'checklist' where [Path] = '/checklist_period' and Is_Setting_Page = 1

UPDATE  WebPage SET ModuleId = 'checklist' where Id = (Select TOP (1) Parent_Id from WebPage where [Path] = '/checklist_period' and Is_Setting_Page = 1)