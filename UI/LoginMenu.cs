using System;
using ProjectManagementSystem.Services;
using ProjectManagementSystem.UI;

namespace ProjectManagementSystem.UI
{
    public static class LoginMenu
    {
        public static void Show()
        {
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            var service = new UserService();
            var user = service.Login(email);

            if (user == null)
            {
                Console.WriteLine("Invalid login.");
                return;
            }

            if (user.Role == "Admin")
                AdminMenu.Show();
            else
                Console.WriteLine($"Welcome {user.Name} ({user.Role})");
        }
    }
}
