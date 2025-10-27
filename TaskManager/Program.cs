using System.Text;
using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Configuration;
using TaskManager.Data;
using TaskManager.Infrastructure;
using TaskManager.Repositories;
using TaskManager.Services;
using TaskManager.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var exceptionHandler = new ConsoleExceptionHandler();
GlobalExceptionHandler.Initialize(exceptionHandler);

try
{
    Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
    Console.WriteLine("║  TaskManager - Система управления задачами            ║");
    Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");

    IAppConfiguration config = new AppConfiguration();
    var connectionString = config.GetConnectionString();

    Console.WriteLine($"Подключение к: {config.GetDatabaseHost()}");
    Console.WriteLine($"База данных: {config.GetDatabaseName()}\n");

    var dbLogger = new ConsoleDatabaseLogger();
    var databaseInitializer = new DatabaseInitializer(connectionString, dbLogger);
    Console.WriteLine(Constants.Messages.DatabaseInitStarted);

    try
    {
        await databaseInitializer.InitializeDatabaseAsync();
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        GlobalExceptionHandler.Handle(ex, "Инициализация базы данных");
        Console.WriteLine($"\n{Constants.Messages.CriticalError}");
        Console.WriteLine(ex.Message);
        Console.WriteLine("\nУбедитесь, что:");
        Console.WriteLine("PostgreSQL сервер запущен");
        Console.WriteLine("Строка подключения корректна");
        Console.WriteLine("У пользователя есть права на создание БД");
        Console.WriteLine($"\n{Constants.Messages.PressKeyToExit}");
        Console.ReadKey();
        return;
    }

    IDbConnectionFactory connectionFactory = new PostgreSqlConnectionFactory(connectionString);
    ITaskRepository taskRepository = new TaskRepository(connectionFactory);
    ITimeProvider timeProvider = new SystemTimeProvider();
    ITaskService taskService = new TaskService(taskRepository, timeProvider);
    var consoleUI = new ConsoleUI(taskService);

    await consoleUI.RunAsync();
}
catch (Exception ex)
{
    GlobalExceptionHandler.Handle(ex, "Главный цикл приложения");
    Console.WriteLine($"\n{Constants.Messages.PressKeyToExit}");
    Console.ReadKey();
}
