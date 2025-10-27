using Microsoft.Extensions.Configuration;
using Npgsql;
using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Infrastructure;

namespace TaskManager.Configuration;

public class AppConfiguration : IAppConfiguration
{
    private readonly IConfiguration _configuration;
    private readonly string _defaultConnectionString;

    public AppConfiguration()
    {
        try
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            _defaultConnectionString = BuildDefaultConnectionString();
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Загрузка конфигурации");
            throw new InvalidOperationException("Не удалось загрузить конфигурацию приложения.", ex);
        }
    }

    public string GetConnectionString()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        return string.IsNullOrEmpty(connectionString) ? _defaultConnectionString : connectionString;
    }

    public string GetDatabaseHost()
    {
        var builder = new NpgsqlConnectionStringBuilder(GetConnectionString());
        return builder.Host ?? Constants.Database.DefaultHost;
    }

    public string GetDatabaseName()
    {
        var builder = new NpgsqlConnectionStringBuilder(GetConnectionString());
        return builder.Database ?? Constants.Database.DefaultDatabase;
    }

    private static string BuildDefaultConnectionString()
    {
        return new NpgsqlConnectionStringBuilder
        {
            Host = Constants.Database.DefaultHost,
            Port = Constants.Database.DefaultPort,
            Database = Constants.Database.DefaultDatabase,
            Username = Constants.Database.DefaultUsername,
            Password = Constants.Database.DefaultPassword
        }.ToString();
    }
}
