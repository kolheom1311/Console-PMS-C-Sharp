using System.Collections.Generic;
using ProjectManagementSystem.DataAccess;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class ProjectService
    {
        private readonly ProjectRepository repo = new ProjectRepository();

        public void Create(string name, int managerId)
            => repo.CreateProject(name, managerId);

        public void AssignEmployee(int projectId, int userId)
            => repo.AssignEmployee(projectId, userId);

        public List<Project> GetAll()
            => repo.GetProjects();
    }
}
