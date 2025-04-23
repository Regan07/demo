UPDATE [dbo].[Translation] SET [No_Value] = N'Ikke salgsvare' WHERE [SectionKey] = 'product' AND [Key] = 'notASaleProduct';
UPDATE [dbo].[Translation] SET [No_Value] = N'Provisjon' WHERE [SectionKey] = 'product' AND [Key] = 'provision';
UPDATE [dbo].[Translation] SET [No_Value] = N'Provisjon ' WHERE [SectionKey] = 'product' AND [Key] = 'provisionrateby';
UPDATE [dbo].[Translation] SET [No_Value] = N'Provisjon verdi' WHERE [SectionKey] = 'product' AND [Key] = 'provisionValue';
UPDATE [dbo].[Translation] SET [No_Value] = N'Provisjon rate' WHERE [SectionKey] = 'product' AND [Key] = 'provisionRate';
UPDATE [dbo].[Translation] SET [No_Value] = N'Provisjonsrapport' WHERE [SectionKey] = 'product' AND [Key] = 'provisionReport';

INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'last', N'Last', N'Siste', N'Last', N'Last')
GO

INSERT [dbo].[Translation] ([SectionKey], [Key], [En_Value], [No_Value], [Po_Value], [Sw_Value]) VALUES (N'common', N'moreInformationAt', N'More information at', N'Mer informasjon hos ', N'More information at', N'More information at')
GO
