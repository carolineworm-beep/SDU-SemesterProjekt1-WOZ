## cs.Entities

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

    %% StatHandler.cs l. 13
    StatHandler ..> Stat : bruger
```