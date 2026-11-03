using Microsoft.Data.Sqlite; // dotnet add package Microsoft.Data.Sqlite
using System;
using System.IO;

class Datalag
{
    private string connectionString = "Data Source=database.db";

    public Datalag()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
        CREATE TABLE IF NOT EXISTS runs (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        startup_name TEXT,
        started_at TEXT,
        ending TEXT
        );";
        command.ExecuteNonQuery();
    }

    public long StartRun(string startupName)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        
        var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO runs (startup_name, started_at) VALUES ($name, $time);
        SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$name", startupName); //undgå sql-injection ved brug af $
        command.Parameters.AddWithValue("$time", DateTime.Now.ToString("s"));

        return (long)command.ExecuteScalar()!;
    }
    
}