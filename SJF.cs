using System.Collections.Generic;

namespace CpuScheduler
{
    // Shortest Job First (Non-Preemptive): the process with the smallest burst time runs first
    public class SJF
    {
        public static GanttChart Run(List<MyProcess> processes)
        {
            GanttChart gantt = new GanttChart();
            int time = 0;
            int done = 0;

            while (done < processes.Count)
            {
                // find the best process among the processes that already arrived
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
                        else if (p.BurstTime < best.BurstTime)
                        {
                            best = p;
                        }
                        else if (p.BurstTime == best.BurstTime && p.ArrivalTime < best.ArrivalTime)
                        {
                            best = p;
                        }
                    }
                }

                // nobody arrived yet: CPU is idle until the next arrival
                if (best == null)
                {
                    int next = 1000000;
                    for (int i = 0; i < processes.Count; i++)
                    {
                        if (processes[i].RemainingTime > 0 && processes[i].ArrivalTime < next)
                        {
                            next = processes[i].ArrivalTime;
                        }
                    }
                    gantt.Add("IDLE", time, next);
                    time = next;
                }
                else
                {
                    // run the best process until it finishes
                    int start = time;
                    time = time + best.BurstTime;
                    best.RemainingTime = 0;
                    best.CompletionTime = time;
                    gantt.Add("P" + best.PID, start, time);
                    done++;
                }
            }
            return gantt;
        }
    }
}
