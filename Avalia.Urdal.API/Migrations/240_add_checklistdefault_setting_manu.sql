Update WebPage Set TranslationKey = 'layout.checklistDefaults' where Path = '/checklist_defaults'
Update WebPage Set Order_No = 44 where Path = '/checklist_defaults'
Update WebPage Set Parent_Id = (Select WebPage.Parent_Id FROM WebPage WHERE Path = '/standard-type') where Path = '/checklist_defaults'