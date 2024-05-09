Delete from [dbo].[Translation] WHERE 
				[SectionKey] = 'order'
				AND [Key] = 'fillDescriptionFromProduct' 
				AND Id != (Select Top (1) Id from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'fillDescriptionFromProduct' Order By Id desc)