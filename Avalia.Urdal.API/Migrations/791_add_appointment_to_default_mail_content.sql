INSERT INTO [dbo].[DefaultSmsContent] ([Action])
    VALUES ('calendar_appointment_created'),
		   ('calendar_appointment_updated'),
		   ('calendar_appointment_reminder')
GO

INSERT INTO [dbo].[DefaultMailContent] ([Action] ,[Content])
    VALUES ('calendar_appointment_created' ,'<p>{standard_footer}</p>'),
		   ('calendar_appointment_updated' ,'<p>{standard_footer}</p>'),
		   ('calendar_appointment_reminder' ,'<p>{standard_footer}</p>')
GO
