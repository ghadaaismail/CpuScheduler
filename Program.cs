using System;
using System.Collections.Generic;

namespace CpuScheduler
{
    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== CPU Scheduling Simulator ==========");
                Console.WriteLine("1. First Come First Served (FCFS)");
                Console.WriteLine("2. Shortest Job First (SJF) - Non-Preemptive");
                Console.WriteLine("3. Priority Scheduling - Non-Preemptive");
                Console.WriteLine("4. Priority Scheduling - Preemptive");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an algorithm: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 0)
                {
                    break;
                }

               
                bool needPriority = (choice == 3 || choice == 4);

               
                Console.Write("Number of processes: ");
                int n = int.Parse(Console.ReadLine());

                List<MyProcess> processes = new List<MyProcess>();
                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine("--- Process " + i + " ---");
                    MyProcess p = new MyProcess();

                    Console.Write("Process ID (PID): ");
                    p.PID = int.Parse(Console.ReadLine());

                    Console.Write("Arrival Time (AT): ");
                    p.ArrivalTime = int.Parse(Console.ReadLine());

                    Console.Write("Burst Time (BT): ");
                    p.BurstTime = int.Parse(Console.ReadLine());

                    if (needPriority)
                    {
                        Console.Write("Priority (smaller number = higher priority): ");
                        p.Priority = int.Parse(Console.ReadLine());
                    }

                    p.RemainingTime = p.BurstTime;
                    processes.Add(p);
                }

                
                string name = "";
                GanttChart gantt = null;

                if (choice == 1)
                {
                    name = "FCFS";
                    gantt = FCFS.Run(processes);
                }
                else if (choice == 2)
                {
                    name = "SJF (Non-Preemptive)";
                    gantt = SJF.Run(processes);
                }
                else if (choice == 3)
                {
                    name = "Priority Scheduling (Non-Preemptive)";
                    gantt = PriorityNonPreemptive.Run(processes);
                }
                else if (choice == 4)
                {
                    name = "Priority Scheduling (Preemptive)";
                    gantt = PriorityPreemptive.Run(processes);
                }

                
                for (int i = 0; i < processes.Count; i++)
                {
                    MyProcess p = processes[i];
                    p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
                    p.WaitingTime = p.TurnaroundTime - p.BurstTime;
                }

                ShowResults(name, needPriority, processes, gantt);
            }
        }

       
        public static void ShowResults(string name, bool needPriority, List<MyProcess> processes, GanttChart gantt)
        {
            Console.WriteLine();
            Console.WriteLine("Selected Algorithm: " + name);

            
            Console.WriteLine();
            Console.WriteLine("Process Input Table:");
            if (needPriority)
            {
                Console.WriteLine("{0,-8}{1,-8}{2,-8}{3,-10}", "PID", "AT", "BT", "Priority");
            }
            else
            {
                Console.WriteLine("{0,-8}{1,-8}{2,-8}", "PID", "AT", "BT");
            }
            for (int i = 0; i < processes.Count; i++)
            {
                MyProcess p = processes[i];
                if (needPriority)
                {
                    Console.WriteLine("{0,-8}{1,-8}{2,-8}{3,-10}", "P" + p.PID, p.ArrivalTime, p.BurstTime, p.Priority);
                }
                else
                {
                    Console.WriteLine("{0,-8}{1,-8}{2,-8}", "P" + p.PID, p.ArrivalTime, p.BurstTime);
                }
            }

            
            Console.WriteLine();
            Console.WriteLine("Gantt Chart:");
            string line1 = "";
            string line2 = "";
            for (int i = 0; i < gantt.Names.Count; i++)
            {
                string label = gantt.Names[i];
                int space = 6 - label.Length;
                int left = space / 2;
                int right = space - left;
                line1 = line1 + "|" + new string(' ', left) + label + new string(' ', right);
                line2 = line2 + gantt.Starts[i].ToString().PadRight(7);
            }
            line1 = line1 + "|";
            line2 = line2 + gantt.TotalTime();
            Console.WriteLine(line1);
            Console.WriteLine(line2);

            
            Console.WriteLine();
            Console.WriteLine("Results:");
            Console.WriteLine("{0,-8}{1,-8}{2,-8}{3,-8}{4,-8}{5,-8}", "PID", "AT", "BT", "CT", "TAT", "WT");

            int totalTAT = 0;
            int totalWT = 0;
            int totalBT = 0;
            for (int i = 0; i < processes.Count; i++)
            {
                MyProcess p = processes[i];
                Console.WriteLine("{0,-8}{1,-8}{2,-8}{3,-8}{4,-8}{5,-8}",
                    "P" + p.PID, p.ArrivalTime, p.BurstTime, p.CompletionTime, p.TurnaroundTime, p.WaitingTime);
                totalTAT = totalTAT + p.TurnaroundTime;
                totalWT = totalWT + p.WaitingTime;
                totalBT = totalBT + p.BurstTime;
            }

            double avgTAT = (double)totalTAT / processes.Count;
            double avgWT = (double)totalWT / processes.Count;
            double cpu = (double)totalBT / gantt.TotalTime() * 100;

            Console.WriteLine();
            Console.WriteLine("Average Turnaround Time = " + avgTAT.ToString("F2"));
            Console.WriteLine("Average Waiting Time    = " + avgWT.ToString("F2"));
            Console.WriteLine("CPU Utilization         = " + cpu.ToString("F2") + " %");
            Console.WriteLine();
        }
    }
}
