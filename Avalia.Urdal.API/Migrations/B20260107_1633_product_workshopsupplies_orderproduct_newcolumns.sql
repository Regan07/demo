ALTER TABLE OrderProduct
    ADD IsWorkshopMaterialProduct bit NULL;

ALTER TABLE OrderOverview
    ADD IsWorkshopMaterialProduct bit NULL;