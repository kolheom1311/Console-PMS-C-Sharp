using System.Data.SQLite;

namespace ProjectManagementSystem.DataAccess
{
    public static class DbConfig
    {
        private static readonly string connectionString =
            "Data Source=project_management.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }
    }
}
