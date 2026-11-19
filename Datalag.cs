using Microsoft.Data.Sqlite;// write in terminal: dotnet add package Microsoft.Data.Sqlite
using Wozcs.Core;
using Wozcs.Entities;
using Wozcs.Enviroment; 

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
          kapital REAL,
          ansvarlighed INTEGER,
          omdoemme INTEGER,
          current_room TEXT,
          route TEXT,
          callAmount INTEGER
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
        SaveRun(context);

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "UPDATE runs SET ending = $ending, ended_at = $endedAt WHERE id = $id;";
        command.Parameters.AddWithValue("$ending", ending);
        command.Parameters.AddWithValue("$endedAt", DateTime.Now.ToString("s"));
        command.Parameters.AddWithValue("$id", context.RunId);
        command.ExecuteNonQuery();
    }
    public void SaveRun(Context context)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = @"
        UPDATE runs SET
          kapital = $kapital,
          ansvarlighed = $ansvarlighed,
          omdoemme = $omdoemme,
          current_room = $room,
          route = $route,
          callAmount = $callAmount
        WHERE id = $id;";

        command.Parameters.AddWithValue("$kapital", context.GetStat(Stat.Kapital));
        command.Parameters.AddWithValue("$ansvarlighed", context.GetStat(Stat.Ansvarlighed));
        command.Parameters.AddWithValue("$omdoemme", context.GetStat(Stat.Omdømme));
        command.Parameters.AddWithValue("$room", context.GetCurrent().GetName());
        command.Parameters.AddWithValue("$route", context.Route);
        command.Parameters.AddWithValue("$id", context.RunId);
        command.Parameters.AddWithValue("callAmount", context.callAmount);

        command.ExecuteNonQuery();
    }
    
    public void LoadRun(long id, Context context, World world)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM runs WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read()) throw new Exception("Run " + id + " findes ikke");

        context.RunId = id;
        context.StartupName = (string)reader["startup_name"];
        context.SetStat(Stat.Kapital, Convert.ToInt32(reader["kapital"]));
        context.SetStat(Stat.Ansvarlighed, Convert.ToInt32(reader["ansvarlighed"]));
        context.SetStat(Stat.Omdømme, Convert.ToInt32(reader["omdoemme"]));
        context.callAmount = Convert.ToInt32(reader["callAmount"]);
        context.LoadPosition(world.GetSpace((string)reader["current_room"]), (string)reader["route"]);
    }
    
    public List<(long Id, string Name, string StartedAt)> GetUnfinishedRuns()
    {
        var runs = new List<(long, string, string)>();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT id, startup_name, started_at FROM runs WHERE ending IS NULL OR ending IN ('quit', 'crash');";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            runs.Add((reader.GetInt64(0), reader.GetString(1), reader.GetString(2)));
        }
        return runs;
    }
    
}