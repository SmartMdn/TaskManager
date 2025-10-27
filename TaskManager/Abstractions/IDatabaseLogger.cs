namespace TaskManager.Abstractions;

public interface IDatabaseLogger
{
    void LogDatabaseCreated(string databaseName);
    void LogDatabaseExists(string databaseName);
    void LogTableReady(string tableName);
    void LogIndexesCreated();
    void LogInitializationSuccess();
    void LogError(string message);
}
