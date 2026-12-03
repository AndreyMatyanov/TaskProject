using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskProject.DTOs;
using TaskProject.Helpers;
using TaskProject.Services;

namespace TaskProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService) => _taskService = taskService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskResponseDto>>> GetAll([FromQuery] TaskQueryParams queryParams, CancellationToken ct)
        {
            var userId = CurrentUserHelper.GetUserId(User);
            var result = await _taskService.GetAllTasksAsync(userId, queryParams, ct);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskResponseDto>> GetById(int id, CancellationToken ct)
        {
            var task = await _taskService.GetTaskByIdAsync(id, CurrentUserHelper.GetUserId(User), ct);
            return task == null ? NotFound(new { message = "Задача не найдена" }) : Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskResponseDto>> Create([FromBody] CreateTaskDto dto, CancellationToken ct)
        {
            var task = await _taskService.CreateTaskAsync(dto, CurrentUserHelper.GetUserId(User), ct);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskResponseDto>> Update(int id, [FromBody] UpdateTaskDto dto, CancellationToken ct)
        {
            var task = await _taskService.UpdateTaskAsync(id, dto, CurrentUserHelper.GetUserId(User), ct);
            return task == null ? NotFound(new { message = "Задача не найдена" }) : Ok(task);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
            => await _taskService.DeleteTaskAsync(id, CurrentUserHelper.GetUserId(User), ct)
                ? NoContent()
                : NotFound(new { message = "Задача не найдена" });
    }
}
