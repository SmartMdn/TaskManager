using TaskManager.Abstractions;

namespace TaskManager.Infrastructure;

public static class GlobalExceptionHandler
{
    private static IExceptionHandler? _handler;

    public static void Initialize(IExceptionHandler handler)
    {
        _handler = handler ?? throw new ArgumentNullException(nameof(handler));
        
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            _handler?.HandleUnhandledException(exception);
        }
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        _handler?.HandleTaskException(e.Exception);
        e.SetObserved();
    }

    public static void Handle(Exception exception, string context)
    {
        _handler?.HandleException(exception, context);
    }
}
