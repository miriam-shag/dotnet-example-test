using Microsoft.AspNetCore.Mvc;
using ProjectServer.Models;
using ProjectServer.Services;

namespace ProjectServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TasksService _service;

        public TasksController(TasksService service)
        {
            _service = service;
        }

        [HttpGet]
        public IEnumerable<TaskItem> GetAll() => _service.GetAll();

        [HttpPost]
        public ActionResult<TaskItem> Add(TaskItem task)
        {
            var newTask = _service.Add(task);
            return CreatedAtAction(nameof(GetAll), new { id = newTask.Id }, newTask);
        }

        // 🔧 משימה למועמד: להוסיף PUT לעדכון משימה
    }
}