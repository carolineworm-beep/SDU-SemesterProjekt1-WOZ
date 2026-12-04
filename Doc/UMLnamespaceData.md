## cs.Data

```mermaid
classDiagram
direction TB

    namespace cs.Data {
        class RunRepository {
            -string connectionString$
            +RunRepository()
            +StartRun(string startupName, ConsoleColor nameColor) long
            +SaveRun(Context context) void
            +EndRun(Context context, string ending) void
            +GetUnfinishedRuns() List~tuple~
            +LoadRun(long id, Context context, World world) bool
            -OpenConnection() SqliteConnection
        }
    }

    class Context {
        <<cs.Core>>
    }
    class World {
        <<cs.Environment>> 
    }
    class Space {
        <<cs.Environment>>
    }
    class Stat {
        <<cs.Entities>>
    }

    %% RunRepository.cs l. 53, 108, 121, 67
    RunRepository ..> Context : bruger
    RunRepository ..> World : bruger
    RunRepository ..> Space : bruger
    RunRepository ..> Stat : bruger
```