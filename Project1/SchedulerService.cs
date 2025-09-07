using System;
using System.Collections.Generic;

namespace Project1
{
    public static class SchedulerService
    {
        public static void PrintTasks(List<TaskItem> tasks)
        {
            Console.WriteLine("=== Список завдань ===");
            foreach (var task in tasks)
            {
                Console.WriteLine(task.ToString());
            }
        }
    }
}