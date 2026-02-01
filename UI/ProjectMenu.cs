using System;
using ProjectManagementSystem.Services;

namespace ProjectManagementSystem.UI
{
    public static class ProjectMenu
    {
        public static void Show()
        {
            var projectService = new ProjectService();

            while (true)
            {
                Console.WriteLine("\n--- PROJECT MENU ---");
                Console.WriteLine("1. Create Project");
                Console.WriteLine("2. Assign Employee to Project");
                Console.WriteLine("3. View Projects");
                Console.WriteLine("0. Back");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Project Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Manager ID: ");
                        int mid = int.Parse(Console.ReadLine());
                        projectService.Create(name, mid);
                        break;

                    case "2":
                        Console.Write("Project ID: ");
                        int pid = int.Parse(Console.ReadLine());
                        Console.Write("Employee ID: ");
                        int eid = int.Parse(Console.ReadLine());
                        projectService.AssignEmployee(pid, eid);
                        break;

                    case "3":
                        foreach (var p in projectService.GetAll())
                        {
                            Console.WriteLine($"\nProject: {p.Name}");
                            Console.WriteLine($"Manager: {p.ManagerName}");
                            Console.WriteLine("Employees:");
                            foreach (var e in p.Employees)
                                Console.WriteLine($" - {e}");
                        }
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
