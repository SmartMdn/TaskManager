namespace TaskManager.Abstractions;

public interface IExceptionHandler
{
    void HandleException(Exception exception, string context);
    void HandleUnhandledException(Exception exception);
    void HandleTaskException(Exception exception);
}
