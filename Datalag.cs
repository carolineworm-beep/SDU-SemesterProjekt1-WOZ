using Microsoft.Data.Sqlite;
using Wozcs.Core;
using Wozcs.Entities; // write in terminal: dotnet add package Microsoft.Data.Sqlite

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
          ended_at TEXT,
          ending TEXT,
          final_money REAL,
          shadiness INTEGER,
          morale INTEGER,
          loyalty INTEGER,
          sustainability INTEGER,
          strikechance INTEGER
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
    public void EndRun(Context context, string ending)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
        UPDATE runs SET
        ended_at = $endedAt,
        ending = $ending,
        final_money = $money,
        shadiness = $shadiness,
        morale = $morale,
        loyalty = $loyalty,
        sustainability = $sustainability,
        strikechance = $strikechance
        WHERE id = $id;";

        command.Parameters.AddWithValue("$endedAt", DateTime.Now.ToString("s"));
        command.Parameters.AddWithValue("$ending", ending);
        command.Parameters.AddWithValue("kapital", Stat.Kapital);
        command.Parameters.AddWithValue("ansvarlighed", Stat.Ansvarlighed);
        command.Parameters.AddWithValue("omdømme", Stat.Omdømme);
        command.Parameters.AddWithValue("$id", context.RunId);

        command.ExecuteNonQuery();
    }
    
}