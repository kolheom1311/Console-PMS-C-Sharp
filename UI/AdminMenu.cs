using System;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;

namespace ProjectManagementSystem.UI
{
    public static class AdminMenu
    {
        public static void Show()
        {
            var service = new UserService();

            while (true)
            {
                Console.WriteLine("\n--- ADMIN MENU ---");
                Console.WriteLine("1. Add User");
                Console.WriteLine("2. View Users");
                Console.WriteLine("3. Update User");
                Console.WriteLine("4. Delete User");
                Console.WriteLine("5. Project Management");
                Console.WriteLine("0. Logout");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Name: ");
                        string n = Console.ReadLine();
                        Console.Write("Email: ");
                        string e = Console.ReadLine();
                        Console.Write("Role: ");
                        string r = Console.ReadLine();
                        service.Add(new User { Name = n, Email = e, Role = r });
                        break;

                    case "2":
                        foreach (var u in service.All())
                            Console.WriteLine($"{u.Id} {u.Name} {u.Email} {u.Role}");
                        break;

                    case "3":
                        Console.Write("User ID: ");
                        int uid = int.Parse(Console.ReadLine());
                        Console.Write("New Name: ");
                        n = Console.ReadLine();
                        Console.Write("New Email: ");
                        e = Console.ReadLine();
                        Console.Write("New Role: ");
                        r = Console.ReadLine();
                        service.Update(new User { Id = uid, Name = n, Email = e, Role = r });
                        break;

                    case "4":
                        Console.Write("User ID: ");
                        service.Delete(int.Parse(Console.ReadLine()));
                        break;

                    case "5":
                        ProjectMenu.Show();
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
