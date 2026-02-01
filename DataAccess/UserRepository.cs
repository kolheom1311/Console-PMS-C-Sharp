using System.Collections.Generic;
using System.Data.SQLite;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.DataAccess
{
    public class UserRepository
    {
        public void Add(User user)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "INSERT INTO Users (Name, Email, Role) VALUES (@n,@e,@r)", conn);

            cmd.Parameters.AddWithValue("@n", user.Name);
            cmd.Parameters.AddWithValue("@e", user.Email);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.ExecuteNonQuery();
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand("SELECT * FROM Users", conn);
            using var r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new User
                {
                    Id = r.GetInt32(0),
                    Name = r.GetString(1),
                    Email = r.GetString(2),
                    Role = r.GetString(3)
                });
            }
            return list;
        }

        public void Update(User user)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "UPDATE Users SET Name=@n, Email=@e, Role=@r WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@n", user.Name);
            cmd.Parameters.AddWithValue("@e", user.Email);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.Parameters.AddWithValue("@id", user.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "DELETE FROM Users WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public User GetByEmail(string email)
        {
            using var conn = DbConfig.GetConnection();
            conn.Open();

            var cmd = new SQLiteCommand(
                "SELECT * FROM Users WHERE Email=@e", conn);
            cmd.Parameters.AddWithValue("@e", email);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new User
            {
                Id = r.GetInt32(0),
                Name = r.GetString(1),
                Email = r.GetString(2),
                Role = r.GetString(3)
            };
        }
    }
}
