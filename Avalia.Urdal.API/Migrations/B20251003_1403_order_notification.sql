INSERT [dbo].[DefaultMailContent] ([Action], [Subject], [Content], [Language]) VALUES (
	N'order_order_notification',
	N'Ordre: {Number}-{Status}', 
	N'Hei {CreatedByName},<br><br> tilbudsnr <a href="{NotificationUrl}">{Number}</a> er blitt {Status}',
	N'no'
)

GO