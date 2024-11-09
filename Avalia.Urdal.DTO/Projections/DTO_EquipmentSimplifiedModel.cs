using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Projections
{
    public class DTO_EquipmentSimplifiedModel : DTO_IdEntity
    {
        public virtual string Number { get; set; }
        public virtual string Serial_Number { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithMachine : DTO_EquipmentSimplifiedModel
    {
    }

    public class DTO_EquipmentSimplifiedModelWithPnr : DTO_EquipmentSimplifiedModel
    {
        public virtual int? Pnr { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithBarcodeAndMachine : DTO_EquipmentSimplifiedModel
    {
        public virtual string Machine { get; set; }

        public virtual string Barcode { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelForOverAllReport : DTO_EquipmentSimplifiedModelWithBarcodeAndMachine
    {
        public virtual int? Customer_Id { get; set; }
        public virtual int? Building_Id { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId : DTO_EquipmentSimplifiedModelWithBarcodeAndMachine
    {
        public virtual int? Fabricate_Id { get; set; }
        public virtual int? Model_Id { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithMachineAndSharePointId : DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId
    {
        public virtual string SharePoint_Id { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithMachineAndHourMeter : DTO_EquipmentSimplifiedModelWithMachineAndSharePointId
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? HourMeter { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWitOnlyCustomerId : DTO_IdEntity
    {
        public virtual int? Customer_Id { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithOnlyBuildingId : DTO_IdEntity
    {
        public virtual int? Building_Id { get; set; }
    }

    public class DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId : DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId
    {
        public virtual int? Customer_Id { get; set; }


        public class DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerIdWithAreaId : DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateIdAndCustomerId
        {
            public virtual int? EquipmentAreaId { get; set; }
        }

        public class DTO_EquipmentSosTrackingSimplifiedModel
        {
            public virtual int Id { get; set; }
            public virtual int? Customer_Id { get; set; }
            public virtual string Machine { get; set; }
            public virtual string TrackingDevice_Id { get; set; }
            public virtual int? TrackingDevice_Sos { get; set; }
            public virtual DateTime? TrackingDevice_SosDate { get; set; }
            public virtual string TrackingDevice_Sos_Data { get; set; }
        }
    }
}
