using System.Collections.Generic;
using System.Data.SQLite;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.DataAccess
{
    public class ProjectRepository
    {
        public void CreateProject(string name, int managerId)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "INSERT INTO Projects (Name, ManagerId) VALUES (@n,@m)", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@m", managerId);
            cmd.ExecuteNonQuery();
        }

        public void AssignEmployee(int projectId, int userId)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "INSERT INTO ProjectUsers (ProjectId, UserId) VALUES (@p,@u)", conn);
            cmd.Parameters.AddWithValue("@p", projectId);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.ExecuteNonQuery();
        }

        public List<Project> GetProjects()
        {
            var projects = new List<Project>();
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(@"
                SELECT p.Id, p.Name, u.Name
                FROM Projects p
                LEFT JOIN Users u ON p.ManagerId = u.Id", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                projects.Add(new Project
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    ManagerName = reader.IsDBNull(2) ? "None" : reader.GetString(2)
                });
            }

            foreach (var project in projects)
            {
                var empCmd = new SQLiteCommand(@"
                    SELECT u.Name FROM ProjectUsers pu
                    JOIN Users u ON pu.UserId = u.Id
                    WHERE pu.ProjectId=@pid", conn);

                empCmd.Parameters.AddWithValue("@pid", project.Id);
                using var r = empCmd.ExecuteReader();

                while (r.Read())
                    project.Employees.Add(r.GetString(0));
            }

            return projects;
        }
    }
}
