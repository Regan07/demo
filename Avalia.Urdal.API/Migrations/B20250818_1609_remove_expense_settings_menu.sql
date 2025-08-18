DELETE FROM WebPage
WHERE ModuleId = 'expenses'
  AND Is_Setting_Page = 1
  AND NOT EXISTS (
        SELECT 1
        FROM WebPage wpChild
        WHERE wpChild.Parent_Id = WebPage.Id
    );