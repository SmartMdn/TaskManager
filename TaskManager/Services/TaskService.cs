using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Models;
using TaskManager.Repositories;

namespace TaskManager.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ITimeProvider _timeProvider;

    public TaskService(ITaskRepository repository, ITimeProvider timeProvider)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<int> AddTaskAsync(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(Constants.Messages.TitleCannotBeEmpty, nameof(title));
        }

        if (title.Length > Constants.Database.TitleMaxLength)
        {
            throw new ArgumentException($"Название не может быть длиннее {Constants.Database.TitleMaxLength} символов.", nameof(title));
        }

        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            IsCompleted = false,
            CreatedAt = _timeProvider.Now
        };

        return await _repository.AddTaskAsync(task);
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        return await _repository.GetAllTasksAsync();
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        ValidateId(id);
        return await _repository.GetTaskByIdAsync(id);
    }

    public async Task<bool> UpdateTaskStatusAsync(int id, bool isCompleted)
    {
        ValidateId(id);
        
        if (!await TaskExistsInternalAsync(id))
        {
            return false;
        }

        return await _repository.UpdateTaskStatusAsync(id, isCompleted);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        ValidateId(id);
        
        if (!await TaskExistsInternalAsync(id))
        {
            return false;
        }

        return await _repository.DeleteTaskAsync(id);
    }

    public async Task<bool> TaskExistsAsync(int id)
    {
        ValidateId(id);
        return await TaskExistsInternalAsync(id);
    }

    private async Task<bool> TaskExistsInternalAsync(int id)
    {
        var task = await _repository.GetTaskByIdAsync(id);
        return task != null;
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID должен быть больше 0.");
        }
    }
}
