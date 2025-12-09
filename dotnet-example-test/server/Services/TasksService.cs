using ProjectServer.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProjectServer.Services
{
    public class TasksService
    {
        private readonly List<TaskItem> _tasks = new()
        {
            new TaskItem { Id = 1, Title = "Create base project" },
            new TaskItem { Id = 2, Title = "Setup Angular client" }
        };

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public TaskItem? GetById(int id) => _tasks.FirstOrDefault(t => t.Id == id);

        public TaskItem Add(TaskItem task)
        {
            task.Id = _tasks.Max(t => t.Id) + 1;
            _tasks.Add(task);
            return task;
        }
    }
}