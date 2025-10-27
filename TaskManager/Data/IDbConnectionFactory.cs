using System.Data;

namespace TaskManager.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
