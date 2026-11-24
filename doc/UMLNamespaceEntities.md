##cs.Entities
```mermaid
classDiagram
direction TB

    namespace cs.Entities {
        class StatHandler {
            -int kapital
            -int omdømme
            -int ansvarlighed
            -int minStat$
            -int maxStat$
            +GetStat(Stat stat) int
            +ChangeStat(Stat stat, int amount) void
            +SetStat(Stat stat, int value) void
        }

        class Stat {
            <<enumeration>>
            Kapital
            Omdømme
            Ansvarlighed
        }
    }

    class Context {
        <<cs.Core>>
    }
    class Datalag {
        <<cs.Data>>
    }
    class Space {
        <<cs.Environment>>
    }

    StatHandler ..> Stat : bruger

    Context *-- StatHandler : ejer
    Context ..> Stat : bruger
    Datalag ..> Stat : bruger
    Space ..> Stat : bruger
```