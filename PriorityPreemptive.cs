using System.Collections.Generic;

namespace CpuScheduler
{
  
    public class PriorityPreemptive
    {
        public static GanttChart Run(List<MyProcess> processes)
        {
            GanttChart gantt = new GanttChart();
            int time = 0;
            int done = 0;

            while (done < processes.Count)
            {
                
                MyProcess best = null;
                for (int i = 0; i < processes.Count; i++)
                {
                    MyProcess p = processes[i];
                    if (p.RemainingTime > 0 && p.ArrivalTime <= time)
                    {
                        if (best == null)
                        {
                            best = p;
                        }
                        else if (p.Priority < best.Priority)
                        {
                            best = p;
                        }
                        else if (p.Priority == best.Priority && p.ArrivalTime < best.ArrivalTime)
                        {
                            best = p;
                        }
                    }
                }

                if (best == null)
                {
                    
                    gantt.Add("IDLE", time, time + 1);
                    time = time + 1;
                }
                else
                {
                   
                    gantt.Add("P" + best.PID, time, time + 1);
                    best.RemainingTime = best.RemainingTime - 1;
                    time = time + 1;

                    if (best.RemainingTime == 0)
                    {
                        best.CompletionTime = time;
                        done++;
                    }
                }
            }
            return gantt;
        }
    }
}
