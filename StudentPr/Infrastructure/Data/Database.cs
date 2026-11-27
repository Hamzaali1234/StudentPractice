using Npgsql;

namespace Infrastructure.Data;

public static class Database
{
    private const string ConnectionString =
        "Host=localhost;Port=5432;Database=Student;Username=postgres;Password=2009";

    public static NpgsqlConnection Connection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
}
