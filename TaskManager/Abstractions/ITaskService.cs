using TaskManager.Models;

namespace TaskManager.Abstractions;

public interface ITaskService
{
    Task<int> AddTaskAsync(string title, string description);
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<bool> UpdateTaskStatusAsync(int id, bool isCompleted);
    Task<bool> DeleteTaskAsync(int id);
    Task<bool> TaskExistsAsync(int id);
}
