using System.Collections.Generic;

namespace OG_Fake_Parser.Models
{
    public class MdStats
    {
        public Dictionary<string, double> NbaStats { get; set; }
        public Dictionary<string, double> NutritionStats { get; set; }

        public MdStats()
        {
            NbaStats = new Dictionary<string, double>();
            NutritionStats = new Dictionary<string, double>();
        }
    }
}
