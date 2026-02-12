With Records as (
	SELECT 
		CASE j.value
			WHEN 1 THEN 'order'
			WHEN 2 THEN 'customer'
			WHEN 3 THEN 'equipment'
			WHEN 4 THEN 'offer'
		END AS Module,
		'custom_tile_' + CONVERT(VARCHAR(20), m.Id) AS FieldName,
		m.Name as Label,
		1 as IsVisible,
		0 as IsRequired,
		'tab' as Type
	FROM [Urdal].[dbo].[Modules] m
	CROSS APPLY OPENJSON(m.Module_Ids) j
	WHERE m.Module_Ids IS NOT NULL
)

INSERT INTO FieldCustomization (Module, FieldName, Label, IsVisible, IsRequired, Type, OrderIndex)
select Records.*, (select MAX(OrderIndex) + 1 from FieldCustomization where Module = Records.Module AND Type = 'tab') as OrderIndex from Records
