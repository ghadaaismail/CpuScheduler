using System.Collections.Generic;

namespace CpuScheduler
{
    
    public class GanttChart
    {
        public List<string> Names = new List<string>();
        public List<int> Starts = new List<int>();
        public List<int> Ends = new List<int>();

        public void Add(string name, int start, int end)
        {
            int last = Names.Count - 1;
            if (last >= 0 && Names[last] == name && Ends[last] == start)
            {
                Ends[last] = end;
            }
            else
            {
                Names.Add(name);
                Starts.Add(start);
                Ends.Add(end);
            }
        }

        public int TotalTime()
        {
            return Ends[Ends.Count - 1];
        }
    }
}
