namespace TaskManager.Abstractions;

public interface IAppConfiguration
{
    string GetConnectionString();
    string GetDatabaseHost();
    string GetDatabaseName();
}
