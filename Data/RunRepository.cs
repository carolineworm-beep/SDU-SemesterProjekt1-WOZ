using Microsoft.Data.Sqlite;
using cs.Core;
using cs.Entities;
using cs.Environment;

namespace cs.Data;

class RunRepository
{
    //Felter
    const string connectionString = "Data Source=database.db";

    //Constructor
    public RunRepository()
    {
        using var connection = OpenConnection();
        var command = connection.CreateCommand();
        command.CommandText = @"
        CREATE TABLE IF NOT EXISTS runs (
          id INTEGER PRIMARY KEY AUTOINCREMENT,
          startup_name TEXT,
          started_at TEXT,
          ended_at TEXT,
          ending TEXT,
          kapital INTEGER,
          omdoemme INTEGER,          
          ansvarlighed INTEGER,
          current_room TEXT,
          route TEXT,
          callAmount INTEGER,
          name_color TEXT
        );";
        command.ExecuteNonQuery();
    }

    //Metoder, gem spillet
    public long StartRun(string startupName, ConsoleColor nameColor)
    {
        using var connection = OpenConnection();
        var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO runs (startup_name, name_color, started_at) VALUES ($name, $color, $time);
        SELECT last_insert_rowid();";

        //AddWithValue og parameteren beskytter mod SQL-injection
        command.Parameters.AddWithValue("$name", startupName);
        command.Parameters.AddWithValue("$color", nameColor.ToString());
        command.Parameters.AddWithValue("$time", DateTime.Now.ToString("s"));

        return (long)command.ExecuteScalar()!;
    }

    public void SaveRun(Context context)
    {
        using var connection = OpenConnection();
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
        Space room = context.ReturnRoom ?? context.GetCurrent();
        command.Parameters.AddWithValue("$room", room.GetName());
        command.Parameters.AddWithValue("$route", context.Route);
        command.Parameters.AddWithValue("$callAmount", context.CallAmount);
        command.Parameters.AddWithValue("$id", context.RunId);
        command.ExecuteNonQuery();
    }

    public void EndRun(Context context, string ending)
    {
        SaveRun(context);

        using var connection = OpenConnection();
        var command = connection.CreateCommand();
        command.CommandText = "UPDATE runs SET ending = $ending, ended_at = $endedAt WHERE id = $id;";
        command.Parameters.AddWithValue("$ending", ending);
        command.Parameters.AddWithValue("$endedAt", DateTime.Now.ToString("s"));
        command.Parameters.AddWithValue("$id", context.RunId);
        command.ExecuteNonQuery();
    }

    //Metoder, load
    public List<(long Id, string Name, string StartedAt)> GetUnfinishedRuns()
    {
        var runs = new List<(long, string, string)>();
        using var connection = OpenConnection();
        var command = connection.CreateCommand();
        command.CommandText =
            "SELECT id, startup_name, started_at FROM runs WHERE ending IS NULL OR ending IN ('quit', 'crash');";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            runs.Add((reader.GetInt64(0), reader.GetString(1), reader.GetString(2)));
        }

        return runs;
    }

    public bool LoadRun(long id, Context context, World world)
    {
        using var connection = OpenConnection();
        var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM runs WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            throw new Exception("Run " + id + " findes ikke");
        }

        string roomName = (string)reader["current_room"];
        if (!world.TryGetSpace(roomName, out Space? room))
        {
            return false;
        }

        context.RunId = id;
        context.StartupName = (string)reader["startup_name"];
        context.NameColor = Enum.Parse<ConsoleColor>((string)reader["startup_color"]);
        context.SetStat(Stat.Kapital, Convert.ToInt32(reader["kapital"]));
        context.SetStat(Stat.Ansvarlighed, Convert.ToInt32(reader["ansvarlighed"]));
        context.SetStat(Stat.Omdømme, Convert.ToInt32(reader["omdoemme"]));
        context.LoadCallAmount(Convert.ToInt32(reader["callAmount"]));
        context.LoadPosition(room, (string)reader["route"]);
        // For at load dag 3 edges
        if (Game.startupColor.SetStartupColor(context.Route))
            {
                Game.startupColor.StartupColorEdges(world);
            }
        return true;
    }

    //Metoder, forbindelse
    SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }
}