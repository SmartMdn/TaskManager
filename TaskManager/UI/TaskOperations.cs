using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Helpers;
using TaskManager.Infrastructure;

namespace TaskManager.UI;

public class TaskOperations
{
    private readonly ITaskService _taskService;
    private readonly ConsoleInputReader _input;
    private readonly ConsoleOutputWriter _output;

    public TaskOperations(ITaskService taskService, ConsoleInputReader input, ConsoleOutputWriter output)
    {
        _taskService = taskService ?? throw new ArgumentNullException(nameof(taskService));
        _input = input ?? throw new ArgumentNullException(nameof(input));
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public async Task AddTaskAsync()
    {
        _output.ShowSectionHeader("Добавление новой задачи");

        var (title, description) = _input.ReadTaskInput();

        if (!InputValidator.IsValidTitle(title))
        {
            _output.ShowError(Constants.Messages.TitleCannotBeEmpty);
            return;
        }

        try
        {
            var id = await _taskService.AddTaskAsync(title!, description);
            _output.ShowSuccess($"Задача успешно добавлена с ID: {id}");
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Добавление задачи");
            _output.ShowError($"При добавлении задачи: {ex.Message}");
        }
    }

    public async Task ViewAllTasksAsync()
    {
        _output.ShowSectionHeader("Список всех задач");
        Console.WriteLine();

        try
        {
            var tasks = await _taskService.GetAllTasksAsync();
            _output.ShowTasks(tasks);
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Просмотр задач");
            _output.ShowError($"При получении задач: {ex.Message}");
        }
    }

    public async Task UpdateTaskStatusAsync()
    {
        _output.ShowSectionHeader("Обновление статуса задачи");

        Console.Write("Введите ID задачи: ");
        if (!_input.TryReadId(out var id))
        {
            _output.ShowMessage(Constants.Messages.InvalidIdFormat);
            return;
        }

        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                _output.ShowMessage(string.Format(Constants.Messages.TaskNotFound, id));
                return;
            }

            Console.WriteLine($"\nТекущий статус: {(task.IsCompleted ? "Выполнена" : "Не выполнена")}");
            Console.Write("Отметить как выполненную? (y/n): ");
            
            var newStatus = _input.ReadConfirmation();
            var success = await _taskService.UpdateTaskStatusAsync(id, newStatus);

            if (success)
            {
                _output.ShowSuccess($"Статус задачи успешно обновлен на: {(newStatus ? "Выполнена" : "Не выполнена")}");
            }
            else
            {
                _output.ShowMessage("Не удалось обновить статус задачи.");
            }
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Обновление статуса задачи");
            _output.ShowError($"При обновлении статуса: {ex.Message}");
        }
    }

    public async Task DeleteTaskAsync()
    {
        _output.ShowSectionHeader("Удаление задачи");

        Console.Write("Введите ID задачи для удаления: ");
        if (!_input.TryReadId(out var id))
        {
            _output.ShowMessage(Constants.Messages.InvalidIdFormat);
            return;
        }

        try
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                _output.ShowMessage(string.Format(Constants.Messages.TaskNotFound, id));
                return;
            }

            Console.WriteLine($"\nЗадача: {task.Title}");
            Console.Write("Вы уверены, что хотите удалить эту задачу? (y/n): ");
            
            if (!_input.ReadConfirmation())
            {
                _output.ShowMessage(Constants.Messages.DeletionCancelled);
                return;
            }

            var success = await _taskService.DeleteTaskAsync(id);
            if (success)
            {
                _output.ShowSuccess("Задача успешно удалена.");
            }
            else
            {
                _output.ShowMessage("Не удалось удалить задачу.");
            }
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Удаление задачи");
            _output.ShowError($"При удалении задачи: {ex.Message}");
        }
    }
}
