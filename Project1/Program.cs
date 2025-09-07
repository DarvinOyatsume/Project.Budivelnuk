using Project1;
using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var project = new Project("Ремонт квартири");

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Планувальник ремонтних робіт ===");
            Console.WriteLine("1. Додати кімнату");
            Console.WriteLine("2. Додати підрядника");
            Console.WriteLine("3. Додати завдання");
            Console.WriteLine("4. Показати завдання");
            Console.WriteLine("5. Розрахувати бюджет");
            Console.WriteLine("6. Вийти");
            Console.Write("Ваш вибір: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.Write("Назва кімнати: ");
                    project.Rooms.Add(new Room(Console.ReadLine()));
                    break;

                case "2":
                    Console.Write("Ім'я підрядника: ");
                    string name = Console.ReadLine();
                    Console.Write("Вартість роботи за день: ");
                    decimal rate = decimal.Parse(Console.ReadLine());
                    project.Contractors.Add(new Contractor(name, rate));
                    break;

                case "3":
                    Console.Write("Опис завдання: ");
                    string desc = Console.ReadLine();
                    Console.Write("Тривалість (днів): ");
                    int duration = int.Parse(Console.ReadLine());

                    Console.WriteLine("Оберіть кімнату:");
                    for (int i = 0; i < project.Rooms.Count; i++)
                        Console.WriteLine($"{i + 1}. {project.Rooms[i].Name}");
                    int roomIndex = int.Parse(Console.ReadLine()) - 1;

                    Console.WriteLine("Оберіть підрядника:");
                    for (int i = 0; i < project.Contractors.Count; i++)
                        Console.WriteLine($"{i + 1}. {project.Contractors[i].Name}");
                    int contractorIndex = int.Parse(Console.ReadLine()) - 1;

                    project.Tasks.Add(new TaskItem(desc, duration, project.Rooms[roomIndex], project.Contractors[contractorIndex]));
                    break;

                case "4":
                    SchedulerService.PrintTasks(project.Tasks);
                    Console.ReadKey();
                    break;

                case "5":
                    Console.WriteLine($"Загальний бюджет: {BudgetService.CalculateBudget(project.Tasks)} грн");
                    Console.ReadKey();
                    break;

                case "6":
                    return;
            }
        }
    }
}