using Microsoft.Data.Sqlite;

namespace Users.Infrastructure;

public static class DatabaseInitializer
{
    public static void Initialize(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = """
                               CREATE TABLE IF NOT EXISTS Users (
                                   Id TEXT PRIMARY KEY,
                                   Name TEXT NOT NULL,
                                   Email TEXT NOT NULL
                                ); 
                              """;
        
        command.ExecuteNonQuery();
    }
}