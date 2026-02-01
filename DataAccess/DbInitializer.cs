using System.Data.SQLite;

namespace ProjectManagementSystem.DataAccess
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            string query = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                Role TEXT NOT NULL
            );";

            string projectTable = @"
            CREATE TABLE IF NOT EXISTS Projects (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                ManagerId INTEGER,
                FOREIGN KEY (ManagerId) REFERENCES Users(Id)
            );";

            string projectUsersTable = @"
            CREATE TABLE IF NOT EXISTS ProjectUsers (
                ProjectId INTEGER,
                UserId INTEGER,
                FOREIGN KEY (ProjectId) REFERENCES Projects(Id),
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            );";

            using var cmd = new SQLiteCommand(query, conn);
            new SQLiteCommand(projectTable, conn).ExecuteNonQuery();
            new SQLiteCommand(projectUsersTable, conn).ExecuteNonQuery();
            cmd.ExecuteNonQuery();

            // Seed Admin
            string seed = @"
            INSERT OR IGNORE INTO Users (Id, Name, Email, Role)
            VALUES (1, 'Admin', 'admin@pms.com', 'Admin');";

            using var seedCmd = new SQLiteCommand(seed, conn);
            seedCmd.ExecuteNonQuery();
        }
    }
}
