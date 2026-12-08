using System;
using System.Collections.Generic;

class Program
{
 static void PrintTasks(List<TodoTask> tasks)
 {
    Console.Clear();

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine(tasks[i].ToString(i));
        Console.WriteLine();
    }
 }

 static void Main()
 {
    TaskManager manager = new TaskManager();
    bool menu = true;

    List<TodoTask> tasks = new()
    {
        new TodoTask("Fix login", "Fix authentication bypass", false),
        new TodoTask("Database crash", "Investigate random database crashes", true),
        new TodoTask("Memory leak", "Find memory leaks in production", false),
        new TodoTask("Update API", "Migrate API to version 2", false),
        new TodoTask("Delete production", "Accidentally delete production database", true)
    };

    foreach (TodoTask task in tasks)
    {
        manager.AddTask(task);
    }

    while (menu)
    {
        Console.Clear();
        Console.WriteLine("==============================");
        Console.WriteLine("       TASK MANAGER");
        Console.WriteLine("==============================");
        Console.WriteLine();
        Console.WriteLine("[1] List all tasks");
        Console.WriteLine("[2] List completed tasks");
        Console.WriteLine("[3] List pending tasks");
        Console.WriteLine("[4] Add task");
        Console.WriteLine("[5] Complete task");
        Console.WriteLine("[6] Delete task");
        Console.WriteLine("[0] Exit");
        Console.WriteLine();
        Console.Write("Select an option: ");

        try
        {
            int option = int.Parse(Console.ReadLine()!);

            if (option == 0)
            {
                menu = false;
                Console.WriteLine("Goodbye!");
            }
            else if (option == 1)
            {
                PrintTasks(manager.tasks);
                Console.Write("Press Enter to go back...");
                Console.ReadLine();
            }
            else if (option == 2)
            {
                PrintTasks(manager.GetDoneTasks());
                Console.Write("Press Enter to go back...");
                Console.ReadLine();
            }
            else if (option == 3)
            {
                PrintTasks(manager.GetPendingTasks());
                Console.Write("Press Enter to go back...");
                Console.ReadLine();
            }
            else if (option == 4)
            {
                Console.Clear();

                Console.Write("Insert the title for the task: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Insert the description for the task: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Did you already do this task? (y/n): ");
                bool isDone = Console.ReadLine()?.ToLower() == "y";

                manager.AddTask(new TodoTask(title, description, isDone));
            }
            else if (option == 5)
            {
                Console.Clear();
                PrintTasks(manager.tasks);

                Console.Write("Select the task index to complete: ");
                int task_id = int.Parse(Console.ReadLine()!);

                if (task_id >= 0 && task_id < manager.tasks.Count)
                    manager.tasks[task_id].done = true;
                else
                    Console.WriteLine("Invalid choice!");
            }
            else if (option == 6)
            {
                Console.Clear();
                PrintTasks(manager.tasks);

                Console.Write("Select the task index to delete: ");
                int task_id = int.Parse(Console.ReadLine()!);

                if (task_id >= 0 && task_id < manager.tasks.Count)
                    manager.TrashTask(task_id);
                else
                    Console.WriteLine("Invalid choice!");

                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Invalid option!");
                Console.ReadLine();
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a valid number!");
            Console.ReadLine();
        }
        catch (OverflowException)
        {
            Console.WriteLine("Number is too large!");
            Console.ReadLine();
        }
    }
 }
}