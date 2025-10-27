using Dapper;
using Npgsql;
using TaskManager.Abstractions;
using TaskManager.Common;
using TaskManager.Infrastructure;

namespace TaskManager.Data;

public class DatabaseInitializer
{
    private readonly string _connectionString;
    private readonly string _databaseName;
    private readonly IDatabaseLogger _logger;

    public DatabaseInitializer(string connectionString, IDatabaseLogger logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString, nameof(connectionString));
        ArgumentNullException.ThrowIfNull(logger, nameof(logger));
        
        _connectionString = connectionString;
        _logger = logger;
        _databaseName = ExtractDatabaseName(connectionString);
    }

    public async Task InitializeDatabaseAsync()
    {
        try
        {
            await CreateDatabaseIfNotExistsAsync();
            await CreateTablesAsync();
            _logger.LogInitializationSuccess();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }
    }

    private async Task CreateDatabaseIfNotExistsAsync()
    {
        try
        {
            var masterConnectionString = GetMasterConnectionString();
            
            await using var connection = new NpgsqlConnection(masterConnectionString);
            await connection.OpenAsync();

            var exists = await CheckDatabaseExistsAsync(connection);

            if (!exists)
            {
                await CreateDatabaseAsync(connection);
                _logger.LogDatabaseCreated(_databaseName);
            }
            else
            {
                _logger.LogDatabaseExists(_databaseName);
            }
        }
        catch (NpgsqlException ex)
        {
            GlobalExceptionHandler.Handle(ex, "Создание базы данных");
            throw new InvalidOperationException($"Не удалось создать базу данных '{_databaseName}'. Проверьте права доступа и доступность PostgreSQL сервера.", ex);
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Создание базы данных");
            throw;
        }
    }

    private async Task CreateTablesAsync()
    {
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();

            await CreateTasksTableAsync(connection);
            await CreateIndexesAsync(connection);
        }
        catch (NpgsqlException ex)
        {
            GlobalExceptionHandler.Handle(ex, "Создание таблиц");
            throw new InvalidOperationException($"Не удалось создать таблицы в базе данных '{_databaseName}'.", ex);
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Создание таблиц");
            throw;
        }
    }

    private async Task<bool> CheckDatabaseExistsAsync(NpgsqlConnection connection)
    {
        const string checkDbSql = "SELECT 1 FROM pg_database WHERE datname = @DatabaseName";
        var exists = await connection.ExecuteScalarAsync<int?>(checkDbSql, new { DatabaseName = _databaseName });
        return exists.HasValue;
    }

    private async Task CreateDatabaseAsync(NpgsqlConnection connection)
    {
        var createDbSql = $"CREATE DATABASE {_databaseName}";
        await connection.ExecuteAsync(createDbSql);
    }

    private async Task CreateTasksTableAsync(NpgsqlConnection connection)
    {
        const string createTasksTableSql = @"
            CREATE TABLE IF NOT EXISTS tasks (
                id SERIAL PRIMARY KEY,
                title VARCHAR(200) NOT NULL,
                description TEXT,
                iscompleted BOOLEAN NOT NULL DEFAULT false,
                createdat TIMESTAMP NOT NULL
            )";

        await connection.ExecuteAsync(createTasksTableSql);
        _logger.LogTableReady(Constants.Sql.TableName);
    }

    private async Task CreateIndexesAsync(NpgsqlConnection connection)
    {
        const string createIndexesSql = @"
            CREATE INDEX IF NOT EXISTS idx_tasks_iscompleted ON tasks(iscompleted);
            CREATE INDEX IF NOT EXISTS idx_tasks_createdat ON tasks(createdat DESC);";

        await connection.ExecuteAsync(createIndexesSql);
        _logger.LogIndexesCreated();
    }

    private static string ExtractDatabaseName(string connectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        return builder.Database ?? Constants.Database.DefaultDatabase;
    }

    private string GetMasterConnectionString()
    {
        var builder = new NpgsqlConnectionStringBuilder(_connectionString)
        {
            Database = Constants.Database.MasterDatabase
        };
        return builder.ToString();
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            return true;
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Проверка подключения к БД");
            _logger.LogError($"Ошибка подключения: {ex.Message}");
            return false;
        }
    }
}
