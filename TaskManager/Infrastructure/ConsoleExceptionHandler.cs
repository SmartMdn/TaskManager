using TaskManager.Abstractions;

namespace TaskManager.Infrastructure;

public class ConsoleExceptionHandler : IExceptionHandler
{
    private const int SeparatorLength = 60;
    private readonly string _logFilePath;

    public ConsoleExceptionHandler()
    {
        var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        Directory.CreateDirectory(logDirectory);
        _logFilePath = Path.Combine(logDirectory, $"errors_{DateTime.Now:yyyyMMdd}.log");
    }

    public void HandleException(Exception exception, string context)
    {
        var errorMessage = FormatException(exception, context);
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n" + new string('=', SeparatorLength));
        Console.WriteLine("ОШИБКА");
        Console.WriteLine(new string('=', SeparatorLength));
        Console.WriteLine(errorMessage);
        Console.WriteLine(new string('=', SeparatorLength));
        Console.ResetColor();

        LogToFile(errorMessage);
    }

    public void HandleUnhandledException(Exception exception)
    {
        var errorMessage = FormatException(exception, "Необработанное исключение");
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\n" + new string('=', SeparatorLength));
        Console.WriteLine("КРИТИЧЕСКАЯ ОШИБКА - Приложение будет закрыто");
        Console.WriteLine(new string('=', SeparatorLength));
        Console.WriteLine(errorMessage);
        Console.WriteLine(new string('=', SeparatorLength));
        Console.ResetColor();

        LogToFile(errorMessage);
        
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
        Environment.Exit(1);
    }

    public void HandleTaskException(Exception exception)
    {
        var errorMessage = FormatException(exception, "Необработанное исключение в async задаче");
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n" + new string('=', SeparatorLength));
        Console.WriteLine("ПРЕДУПРЕЖДЕНИЕ - Ошибка в асинхронной задаче");
        Console.WriteLine(new string('=', SeparatorLength));
        Console.WriteLine(errorMessage);
        Console.WriteLine(new string('=', SeparatorLength));
        Console.ResetColor();

        LogToFile(errorMessage);
    }

    private static string FormatException(Exception exception, string context)
    {
        var message = $"""
            Контекст: {context}
            Время: {DateTime.Now:yyyy-MM-dd HH:mm:ss}
            Тип исключения: {exception.GetType().Name}
            Сообщение: {exception.Message}
            """;

        if (exception.StackTrace != null)
        {
            message += $"\n\nСтек вызовов:\n{exception.StackTrace}";
        }

        if (exception.InnerException != null)
        {
            message += $"\n\nВнутреннее исключение:\n{FormatException(exception.InnerException, "Inner Exception")}";
        }

        return message;
    }

    private void LogToFile(string errorMessage)
    {
        try
        {
            var logEntry = $"""
                
                ================================================================================
                {errorMessage}
                ================================================================================
                
                """;

            File.AppendAllText(_logFilePath, logEntry);
        }
        catch
        {
            // Игнорируем ошибки логирования, чтобы не создавать рекурсию
        }
    }
}
