using System.Collections.Generic;

namespace CpuScheduler
{
    
    public class FCFS
    {
        public static GanttChart Run(List<MyProcess> processes)
        {
            GanttChart gantt = new GanttChart();

            
            List<MyProcess> sorted = new List<MyProcess>(processes);
            for (int i = 0; i < sorted.Count; i++)
            {
                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].ArrivalTime < sorted[i].ArrivalTime)
                    {
                        MyProcess temp = sorted[i];
                        sorted[i] = sorted[j];
                        sorted[j] = temp;
                    }
                }
            }

            int time = 0;
            for (int i = 0; i < sorted.Count; i++)
            {
                MyProcess p = sorted[i];

               
                if (time < p.ArrivalTime)
                {
                    gantt.Add("IDLE", time, p.ArrivalTime);
                    time = p.ArrivalTime;
                }

                int start = time;
                time = time + p.BurstTime;
                p.CompletionTime = time;
                gantt.Add("P" + p.PID, start, time);
            }
            return gantt;
        }
    }
}
