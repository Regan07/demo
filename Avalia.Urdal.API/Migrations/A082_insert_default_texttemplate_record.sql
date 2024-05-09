INSERT [dbo].[TextTemplate] ([Action], [Content]) VALUES (N'equipment_order_description', N'<p> Serienummer : {Serial_Number}<br>Timeteller : {HourMeter}<br>Produsent : {FabricateName}<br>Modell : {ModelName}<br>Pnr : {Pnr}</p>')
GO

DECLARE @serialNoTranslation varchar(max);
DECLARE @hourMeterTranslation varchar(max);
DECLARE @fabricateTranslation varchar(max);
DECLARE @modelTranslation varchar(max);
DECLARE @pnrTranslation varchar(max);

Select @serialNoTranslation = No_Value from Translation Where SectionKey = 'equipment' and [Key] = 'serialNumber'
Select @hourMeterTranslation = No_Value from Translation Where SectionKey = 'equipment' and [Key] = 'hourmeter' 
Select @fabricateTranslation = No_Value from Translation Where SectionKey = 'equipment' and [Key] = 'producer' 
Select @modelTranslation = No_Value from Translation Where SectionKey = 'products' and [Key] = 'model' 
Select @pnrTranslation = No_Value from Translation Where SectionKey = 'equipment' and [Key] = 'pnr'

Update [TextTemplate] 
		Set 
			Content = '<p> '+ @serialNoTranslation+' : {Serial_Number}<br>'+@hourMeterTranslation +' : {HourMeter}<br>'+@fabricateTranslation +' : {FabricateName}<br>'+@modelTranslation+' : {ModelName}<br>'+@pnrTranslation+' : {Pnr}</p>' 
		Where 
			[Action] = 'equipment_order_description'