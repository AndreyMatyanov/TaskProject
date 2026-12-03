using TaskProject.DTOs;

namespace TaskProject.Services
{
    public interface ITaskService
    {
        Task<PagedResponseDto<TaskResponseDto>> GetAllTasksAsync(int userId, TaskQueryParams queryParams, CancellationToken ct = default);
        Task<TaskResponseDto?> GetTaskByIdAsync(int id, int userId, CancellationToken ct = default);
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto, int userId, CancellationToken ct = default);
        Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteTaskAsync(int id, int userId, CancellationToken ct = default);
    }
}
