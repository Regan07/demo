INSERT [dbo].[DefaultMailContent] ([Action], [Subject], [Content]) VALUES (
	N'offer_offer_notification',
	N'Tilbud: {Number}-{Status}', 
	N'Hei {CreatedByName},<br><br> tilbudsnr <a href="{NotificationUrl}">{Number}</a> er blitt {Status}'
)

GO