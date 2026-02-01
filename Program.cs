using ProjectManagementSystem.DataAccess;
using ProjectManagementSystem.UI;

namespace ProjectManagementSystem
{
    internal class Program
    {
        static void Main()
        {
            DbInitializer.Initialize();
            LoginMenu.Show();
        }
    }
}
