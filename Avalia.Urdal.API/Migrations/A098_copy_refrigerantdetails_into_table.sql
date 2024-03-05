INSERT INTO EquipmentRefrigerantDetail (
    [EquipmentId],
    [CircleNo],
    [Refrigerant_Id],
    [Refrigerant_Volume],
    [Cooling_Performance],
    [Heat_Performance],
    [GWP],
    [CO2],
    [Leak_Check]
)
SELECT
    [Id] AS [EquipmentId],
    1 AS [CircleNo],
    [Refrigerant_Id],
    [Refrigerant_Volume],
    [Cooling_Performance],
    [Heat_Performance],
    [GWP],
    [CO2],
    [Leak_Check]
FROM
    [Equipment]
WHERE
    [Refrigerant_Id] IS NOT NULL
    OR [Refrigerant_Volume] IS NOT NULL
    OR [Cooling_Performance] IS NOT NULL
    OR [Heat_Performance] IS NOT NULL
    OR [GWP] IS NOT NULL
    OR [CO2] IS NOT NULL
    OR [Leak_Check] IS NOT NULL;