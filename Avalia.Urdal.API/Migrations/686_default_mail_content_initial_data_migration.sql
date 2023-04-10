INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'offer_send_offer', 'Hei {CustomerName}, <br/>
Vedlagt finner du tilbud fra oss
Du kan velge å akseptere eller avslå ved hjelp av knappene under
Dersom du avslår vil det hjelpe oss veldig at du gir oss en kommentar på hvorfor')

GO


INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'order_order_confirmation', '
      Hei {contactname}, <br/>

      Takk for ordren. Vedlagt finner du vår ordrebekreftelse {Number}, salgs og leveringsbetingelser, samt eventuelle datablader og sertifikater.<br/>
      Skulle det være noe mer vi kan bistå med, så ikke nøl med å ta kontakt.<br/>
      Håper du er fornøyd, og ser frem til å høre fra deg snart igjen.<br/><br/>{standard_footer}')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'order_service_report', '
      Hei {contactname}, <br/>

      Takk for ordren. Vedlagt finner du vår ordrebekreftelse {Number}, salgs og leveringsbetingelser, samt eventuelle datablader og sertifikater.<br/>
      Skulle det være noe mer vi kan bistå med, så ikke nøl med å ta kontakt.<br/>
      Håper du er fornøyd, og ser frem til å høre fra deg snart igjen.<br/><br/>{standard_footer}')
GO


INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'order_service_report_with_checklists', '
      Hei {contactname}, <br/>

      Takk for ordren. Vedlagt finner du vår ordrebekreftelse {Number}, salgs og leveringsbetingelser, samt eventuelle datablader og sertifikater.<br/>
      Skulle det være noe mer vi kan bistå med, så ikke nøl med å ta kontakt.<br/>
      Håper du er fornøyd, og ser frem til å høre fra deg snart igjen.<br/><br/>{standard_footer}')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'order_proforma_invoice', '
      Hei {contactname}, <br/>

      Takk for ordren. Vedlagt finner du vår ordrebekreftelse {Number}, salgs og leveringsbetingelser, samt eventuelle datablader og sertifikater.<br/>
      Skulle det være noe mer vi kan bistå med, så ikke nøl med å ta kontakt.<br/>
      Håper du er fornøyd, og ser frem til å høre fra deg snart igjen.<br/><br/>{standard_footer}')
GO


INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'invoice_send_invoice', CONCAT((Select Top(1) [dbo].[InvoiceSetting].Mail_Body from [dbo].[InvoiceSetting]), '<br/><br/><br/>', (Select Top(1) REPLACE([dbo].[InvoiceSetting].Mail_Signature, Char(10), '<br/>') from [dbo].[InvoiceSetting])))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'invoice_send_invoice_reminder', CONCAT((Select Top(1) [dbo].[InvoiceSetting].Mail_Body from [dbo].[InvoiceSetting]), '<br/><br/><br/>', (Select Top(1) REPLACE([dbo].[InvoiceSetting].Mail_Signature, Char(10), '<br/>') from [dbo].[InvoiceSetting])))
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'warehouse_supplier_order', N'{standard_footer}')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'warehouse_adjustment_order', N'{standard_footer}')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'warehouse_return_order', N'{standard_footer}')
GO

INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'warehouse_transfer_order', N'{standard_footer}')
GO


INSERT [dbo].[DefaultMailContent] ([Action], [Content]) VALUES (N'standard_footer', CONCAT('
<br/><br/>Vennlig hilsen / Best regards<br/> Ditt ',(Select Top(1) CommonSetting.PartyName from CommonSetting),'<br/><img src="',(Select Top(1) CommonSetting.Report_Logo from CommonSetting),'" /><br/>T: ',(Select Top(1) CommonSetting.ContactTelephone from CommonSetting),
'<br/>',(Select Top(1) CommonSetting.ContactName from CommonSetting),'<br/>',(Select Top(1) CommonSetting.WebSite_Url from CommonSetting),'
'))

GO
