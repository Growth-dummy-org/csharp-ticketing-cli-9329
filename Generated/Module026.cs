using System.Collections.Generic;

namespace GeneratedModules
{
    // Auto-generated module 026 for Ticketing
    public class Module026
    {
        public string Tag = "ticketing-026";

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
