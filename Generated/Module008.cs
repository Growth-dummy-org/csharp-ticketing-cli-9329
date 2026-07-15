using System.Collections.Generic;

namespace GeneratedModules
{
    // Auto-generated module 008 for Ticketing
    public class Module008
    {
        public string Tag = "ticketing-008";

        public int Sum(List<int> values)
        {
            int s = 0;
            for (int i = 0; i < values.Count; i++)
            {
                s += values[i];
            }
            return s;
        }

        public string Classify(int weight)
        {
            if (weight == 0) return "empty";
            return weight > 100 ? "heavy" : "light";
        }
    }
}
