using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class ClitaChecklisFormModel
    {
        public string modified_at { get; set; }
        public string form_id { get; set; }
        public int tab_order { get; set; }
        public string name { get; set; }
        public string label { get; set; }
        public int type { get; set; }
        public string validation { get; set; }

        // This property contains a JSON string; you can deserialize it further if needed.
        public string default_value { get; set; }

        public string placeholder { get; set; }
        public int columns { get; set; }
        public int columns_md { get; set; }
        public int columns_sm { get; set; }
        public int columns_xs { get; set; }
        public string html { get; set; }
        public string favourite { get; set; }
        public bool is_active { get; set; }
        public bool fielddisplaycondition { get; set; }
        public string fielddisplayconditionwhen { get; set; }
        public string fielddisplayconditionvalue { get; set; }
        public string conditionscript { get; set; }
        public List<ClitaLogicScript> logicscripts { get; set; }
        public string dynamicpanelkey { get; set; }
        public string _id { get; set; }
    }

    public class ClitaLogicScript
    {
        public string logicname { get; set; }
        public string logicevent { get; set; }
        public string logicscript { get; set; }
    }

    //-- Model for the inner default_value JSON string --//
    public class ClitaDefaultValue
    {
        public int panelId { get; set; }
        public ClitaGridData grid_data { get; set; }
        public int rowsToAutoCreate { get; set; }
        public bool isHideAddNew { get; set; }
        public bool activateIndexNumbers { get; set; }
    }

    public class ClitaGridData
    {
        public List<ClitaGridLabel> labels { get; set; }
        public List<ClitaGridDataRow> data { get; set; }
        public List<ClitaActionTaken> actions_taken_by { get; set; }
    }

    public class ClitaGridLabel
    {
        public string value { get; set; }
        public string label { get; set; }
        public string colWidth { get; set; }
        public string width { get; set; }
        public ClitaField field { get; set; }
    }

    public class ClitaField
    {
        public object conditionaldata { get; set; }
        public ClitaLogicalData logicaldata { get; set; }
        public string type { get; set; }
        public object typedata { get; set; }
    }

    public class ClitaLogicalData
    {
        public List<object> logicscripts { get; set; }
    }

    public class ClitaGridDataRow
    {
        public string id { get; set; }
        public ClitaRowType rowtype { get; set; }
        public string SLNO { get; set; }
        public string Type { get; set; }
        public string What { get; set; }
        public string Standards { get; set; }
        public string Description { get; set; }
        public string Frequency { get; set; }
    }

    public class ClitaRowType
    {
        public string type { get; set; }
        public List<ClitaOption> options { get; set; }
        public List<object> logicscripts { get; set; }
        public string validationscript { get; set; }
    }

    public class ClitaOption
    {
        public string text { get; set; }
        public string value { get; set; }
    }

    public class ClitaActionTaken
    {
        public string label { get; set; }
        public string value { get; set; }
    }

    public class ClitaChartData
    {
        public string Checkpoint { get; set; }
        public int Day { get; set; }
        public double Value { get; set; }
        public bool SelectValue { get; set; }
    }


    public class ClitaChecklistData
    {
        public string modified_at { get; set; }
        public string form_id { get; set; }
        public string title { get; set; }

        // "data" is initially a string, so we will deserialize it manually
        public string data { get; set; }

        public object cust_prop1 { get; set; }
        public object cust_prop2 { get; set; }
        public object cust_prop3 { get; set; }
        public string _id { get; set; }
    }

    public class ChecklistDataInner
    {
        public MachineChecklistHeaderFooter MachineChecklistHeaderFooter { get; set; }
        public Dictionary<string, Dictionary<string, object>> TATACLITAcomponent1 { get; set; }
        public Dictionary<string, Dictionary<string, object>> TATACLITAchecklist { get; set; }
        public List<object> values { get; set; }
        public object DataGrid { get; set; }
    }

    public class MachineChecklistHeaderFooter
    {
        public Dictionary<string, string> firstpage { get; set; }
        public Dictionary<string, string> footerpage { get; set; }
    }
}
