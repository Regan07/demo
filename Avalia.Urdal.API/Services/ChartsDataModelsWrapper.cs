using System.Collections.Generic;

namespace Avalia.Urdal.API.Services
{
    public class ChartsDataModelsWrapper
    {
    }


    public class BarChart
    {
        public List<string> Labels { get; set; }
        public List<object> Values { get; set; }
    }

    public class LineChart
    {
        public List<string> Labels { get; set; }
        public List<LineChartItem> LineChartItems { get; set; }
    }

    public class LineChartItem
    {
        public string Name { get; set; }
        public List<decimal> Data { get; set; }
    }

    public class RecordsByStatus
    {
        public string Label { get; set; } /* Labels will be date, week text, month name or year based on the view type */
        public List<RecordsCountByStatus> Values { get; set; }
    }
    public class RecordsCountByStatus
    {
        public int Total { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string StatusColor { get; set; }
    }
}
