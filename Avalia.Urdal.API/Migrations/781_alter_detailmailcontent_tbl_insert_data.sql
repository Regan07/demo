Alter table DefaultMailContent
    Add [Subject] varchar(max)
Go



INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject]) VALUES (N'task_created_new', '
      Hi {AssignedTo}, <br /> <br /> &emsp;&emsp;&emsp; You have been assigned for new task <a href="{TaskUrl}">{Title}</a> by {CreatedBy}.', 'New Task Assigned')
GO



INSERT [dbo].[DefaultMailContent] ([Action], [Content], [Subject]) VALUES (N'task_status_closed', '
      Hi {CreatedBy}, <br /> <br /> &emsp;&emsp;&emsp; Task <a href="{TaskUrl}">{Title}</a>, status changed to {TaskStatus} by {UpdatedBy}.', 'Task {Title} status updated')
GO