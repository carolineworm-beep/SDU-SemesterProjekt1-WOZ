```mermaid
classDiagram
direction TB

    namespace cs.Data {
        class Datalag {
            -string connectionString$
            +Datalag()
            +StartRun(string startupName, ConsoleColor nameColor) long
            +SaveRun(Context context) void
            +EndRun(Context context, string ending) void
            +GetUnfinishedRuns() List~tuple~
            +LoadRun(long id, Context context, World world) bool
            -OpenConnection() SqliteConnection
        }
    }

    class Game {
        <<cs.Core>>
    }
    class Context {
        <<cs.Core>>
    }
    class Stat {
        <<cs.Entities>>
    }
    class World {
        <<cs.Environment>>
    }

    Datalag ..> Context : gemmer og indlæser
    Datalag ..> World : finder rum ved load
    Datalag ..> Stat : bruger

    Game *-- Datalag : opretter
```