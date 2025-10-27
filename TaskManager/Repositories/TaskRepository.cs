using Dapper;
using TaskManager.Common;
using TaskManager.Data;
using TaskManager.Infrastructure;
using TaskManager.Models;

namespace TaskManager.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private const string SelectColumns = Constants.Sql.SelectAllColumns;

    public TaskRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public async Task<int> AddTaskAsync(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task, nameof(task));
        
        try
        {
            var sql = $@"
                INSERT INTO {Constants.Sql.TableName} (title, description, iscompleted, createdat)
                VALUES (@Title, @Description, @IsCompleted, @CreatedAt)
                RETURNING id";

            using var connection = _connectionFactory.CreateConnection();
            var id = await connection.ExecuteScalarAsync<int>(sql, task);
            return id;
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Добавление задачи в БД");
            throw;
        }
    }

    public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
    {
        try
        {
            var sql = $@"
                SELECT {SelectColumns}
                FROM {Constants.Sql.TableName}
                ORDER BY createdat DESC";

            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<TaskItem>(sql);
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Получение всех задач из БД");
            throw;
        }
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        try
        {
            var sql = $@"
                SELECT {SelectColumns}
                FROM {Constants.Sql.TableName}
                WHERE id = @Id";

            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<TaskItem>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Получение задачи по ID из БД");
            throw;
        }
    }

    public async Task<bool> UpdateTaskStatusAsync(int id, bool isCompleted)
    {
        try
        {
            var sql = $@"
                UPDATE {Constants.Sql.TableName}
                SET iscompleted = @IsCompleted
                WHERE id = @Id";

            using var connection = _connectionFactory.CreateConnection();
            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id, IsCompleted = isCompleted });
            return affectedRows > 0;
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Обновление статуса задачи в БД");
            throw;
        }
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        try
        {
            var sql = $"DELETE FROM {Constants.Sql.TableName} WHERE id = @Id";

            using var connection = _connectionFactory.CreateConnection();
            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
            return affectedRows > 0;
        }
        catch (Exception ex)
        {
            GlobalExceptionHandler.Handle(ex, "Удаление задачи из БД");
            throw;
        }
    }
}
