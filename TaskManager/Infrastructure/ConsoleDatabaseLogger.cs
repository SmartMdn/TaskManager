using TaskManager.Abstractions;

namespace TaskManager.Infrastructure;

public class ConsoleDatabaseLogger : IDatabaseLogger
{
    public void LogDatabaseCreated(string databaseName)
    {
        Console.WriteLine($"База данных '{databaseName}' создана");
    }

    public void LogDatabaseExists(string databaseName)
    {
        Console.WriteLine($"База данных '{databaseName}' уже существует");
    }

    public void LogTableReady(string tableName)
    {
        Console.WriteLine($"Таблица '{tableName}' готова");
    }

    public void LogIndexesCreated()
    {
        Console.WriteLine("Индексы созданы");
    }

    public void LogInitializationSuccess()
    {
        Console.WriteLine("База данных и таблицы успешно инициализированы");
    }

    public void LogError(string message)
    {
        Console.WriteLine($"Ошибка инициализации базы данных: {message}");
    }
}
