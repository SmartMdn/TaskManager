using TaskManager.Common;
using TaskManager.Models;

namespace TaskManager.UI;

public class ConsoleOutputWriter
{
    private const int TaskSeparatorLength = 50;

    public void ShowHeader()
    {
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("║   СИСТЕМА УПРАВЛЕНИЯ ЗАДАЧАМИ         ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
    }

    public void ShowMenu()
    {
        Console.WriteLine("1. Добавить новую задачу");
        Console.WriteLine("2. Просмотреть все задачи");
        Console.WriteLine("3. Обновить статус задачи");
        Console.WriteLine("4. Удалить задачу");
        Console.WriteLine("5. Выход");
        Console.Write("\nВыберите действие: ");
    }

    public void ShowSectionHeader(string title)
    {
        Console.WriteLine($" {title} ");
    }

    public void ShowTasks(IEnumerable<TaskItem> tasks)
    {
        var taskList = tasks.ToList();

        if (!taskList.Any())
        {
            ShowMessage(Constants.Messages.TaskListEmpty);
            return;
        }

        foreach (var task in taskList)
        {
            ShowTask(task);
        }

        Console.WriteLine($"\nВсего задач: {taskList.Count}");
    }

    public void ShowTask(TaskItem task)
    {
        var status = task.IsCompleted ? "[X] Выполнена" : "[ ] Не выполнена";
        Console.WriteLine($"ID: {task.Id}");
        Console.WriteLine($"Название: {task.Title}");
        Console.WriteLine($"Описание: {task.Description}");
        Console.WriteLine($"Статус: {status}");
        Console.WriteLine($"Дата создания: {task.CreatedAt:dd.MM.yyyy HH:mm}");
        Console.WriteLine(new string('-', TaskSeparatorLength));
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowError(string error)
    {
        Console.WriteLine($"\nОшибка: {error}");
    }

    public void ShowSuccess(string message)
    {
        Console.WriteLine($"\n{message}");
    }

    public void Clear()
    {
        Console.Clear();
    }
}
