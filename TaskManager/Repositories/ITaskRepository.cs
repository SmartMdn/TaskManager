using TaskManager.Models;

namespace TaskManager.Repositories;

public interface ITaskRepository
{
    Task<int> AddTaskAsync(TaskItem task);
    Task<IEnumerable<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<bool> UpdateTaskStatusAsync(int id, bool isCompleted);
    Task<bool> DeleteTaskAsync(int id);
}
