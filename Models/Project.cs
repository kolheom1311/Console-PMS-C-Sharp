using System.Collections.Generic;

namespace ProjectManagementSystem.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ManagerName { get; set; }
        public List<string> Employees { get; set; } = new List<string>();
    }
}
