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
}
