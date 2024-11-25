IF NOT EXISTS (select [Key] from [dbo].[Translation] where [SectionKey] = 'order' AND [Key] = 'totalParticipantAssigned')
BEGIN
    INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'order', N'totalParticipantAssigned', N'Total participants assigned this order', N'Total participants assigned this order', N'Total participants assigned this order', N'Total participants assigned this order')
END;
