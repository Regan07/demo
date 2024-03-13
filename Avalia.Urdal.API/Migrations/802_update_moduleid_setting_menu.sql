Update WebPage
Set ModuleId = 'timer'
WHERE TranslationKey = 'layout.timer' and Is_Setting_Page = 1
Go

UPDATE WebPage
SET ModuleId = 'timer'
WHERE Parent_Id = (
    SELECT ID
    FROM WebPage
    WHERE TranslationKey = 'layout.timer' and Is_Setting_Page = 1
)
Go

Update WebPage
Set ModuleId = 'projects'
WHERE Icon = 'mdi-order-bool-ascending' and Is_Setting_Page = 1
Go

UPDATE WebPage
SET ModuleId = 'projects'
WHERE Parent_Id = (
    SELECT ID
    FROM WebPage
    WHERE Icon = 'mdi-order-bool-ascending' and Is_Setting_Page = 1 and Parent_Id = 0
)
Go

Update WebPage
Set ModuleId = 'offers'
WHERE Icon = 'mdi-tag-multiple' and Is_Setting_Page = 1 and Parent_Id = 0
Go

UPDATE WebPage
SET ModuleId = 'offers'
WHERE Parent_Id = (
    SELECT ID
    FROM WebPage
    WHERE Icon = 'mdi-tag-multiple' and Is_Setting_Page = 1 and Parent_Id = 0
)

Update WebPage
Set ModuleId = 'warehouse'
WHERE TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Parent_Id = 0
Go

UPDATE WebPage
SET ModuleId = 'warehouse'
WHERE Parent_Id = (
    SELECT ID
    FROM WebPage
    WHERE TranslationKey = 'layout.warehouse' and Is_Setting_Page = 1 and Parent_Id = 0
)
Go

Update WebPage
Set ModuleId = 'expenses'
WHERE Icon = 'mdi-wallet-outline' and Is_Setting_Page = 1 and Parent_Id = 0
Go

UPDATE WebPage
SET ModuleId = 'expenses'
WHERE Parent_Id = (
    SELECT ID
    FROM WebPage
    WHERE Icon = 'mdi-wallet-outline' and Is_Setting_Page = 1 and Parent_Id = 0
)
Go