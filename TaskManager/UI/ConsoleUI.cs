using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Infrastructure;

namespace TaskManager.UI;

public class ConsoleUI
{
    private readonly TaskOperations _operations;
    private readonly ConsoleInputReader _input;
    private readonly ConsoleOutputWriter _output;

    public ConsoleUI(ITaskService taskService)
    {
        _input = new ConsoleInputReader();
        _output = new ConsoleOutputWriter();
        _operations = new TaskOperations(taskService, _input, _output);
    }

    public async Task RunAsync()
    {
        bool running = true;
        
        while (running)
        {
            try
            {
                _output.ShowHeader();
                _output.ShowMenu();
                
                var choice = _input.ReadLine();
                Console.WriteLine();

                running = await ProcessMenuChoice(choice);

                if (running)
                {
                    _input.WaitForKey();
                    _output.Clear();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex, "Главный цикл UI");
                _output.ShowError($"Произошла непредвиденная ошибка: {ex.Message}");
                _input.WaitForKey();
                _output.Clear();
            }
        }
    }

    private async Task<bool> ProcessMenuChoice(string? choice)
    {
        try
        {
            switch (choice)
            {
                case "1":
                    await _operations.AddTaskAsync();
                    return true;
                case "2":
                    await _operations.ViewAllTasksAsync();
                    return true;
                case "3":
                    await _operations.UpdateTaskStatusAsync();
                    return true;
                case "4":
                    await _operations.DeleteTaskAsync();
                    return true;
                case Constants.UserInput.ExitChoice:
                    _output.ShowMessage(Constants.Messages.Goodbye);
                    return false;
                default:
                    _output.ShowMessage(Constants.Messages.InvalidChoice);
                    return true;
            }
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Обработка выбора меню");
            _output.ShowError($"Ошибка при выполнении операции: {ex.Message}");
            return true;
        }
    }
}
