## Overordnet UML diagram

```mermaid
classDiagram
    direction TB

    namespace cs.Core {
        class Game {
            <<static>>
        }
        class Context
        class Intro {
            <<static>>
        }
    }

    namespace cs.Data {
        class RunRepository
 }

    namespace cs.Entities {
        class StatHandler
        class Stat {
            <<enumeration>>
        }
    }

    namespace cs.Environment {
        class Node {
            <<abstract>>
        }
        class Edge
        class Space
        class SpaceEffect {
            <<struct>> 
        }
        class NiveauSpace
        class EndSpace
        class StatThresholds
        class StatLevel {
            <<enumeration>>
        }
        class NewsReport
        class EventManager
        class SpecialEvent
        class World 
    }
    
    namespace cs.Utils {
        class ColorName {
            <<static>>
        }
        class Reader {
            <<static>> 
        } 
    }

    Game *-- World : opretter
    Game *-- Context : opretter
    Game *-- RunRepository : opretter
    Game ..> Intro : bruger
    Game ..> Reader : bruger
    Game ..> Space : bruger
    Game ..> EndSpace : bruger
    Game ..> Edge : bruger
    Context --> Space : kender
    Context *-- StatHandler : opretter
    Context *-- EventManager : opretter
    Context ..> Stat : bruger
    Intro ..> Context : bruger
    Intro ..> Reader : bruger
    Intro ..> ColorName : bruger
    RunRepository ..> Context : bruger
    RunRepository ..> World : bruger
    RunRepository ..> Space : bruger
    RunRepository ..> Stat : bruger
    StatHandler ..> Stat : bruger
    Node <|-- Space : nedarver fra
    Space <|-- NiveauSpace : nedarver fra
    Space <|-- EndSpace : nedarver fra
    Node *-- Edge : opretter
    Node ..> StatLevel : bruger
    Node ..> StatThresholds : bruger
    Edge --> Node : kender
    Edge --> StatLevel : kender
    Edge --> StatThresholds : kender
    Edge ..> Context : bruger
    Space *-- SpaceEffect : ejer
    Space ..> Edge : bruger
    Space ..> Context : bruger
    Space ..> Stat : bruger
    Space ..> Reader : bruger
    NiveauSpace --> StatThresholds : kender
    NiveauSpace ..> StatLevel : bruger
    NiveauSpace ..> Context : bruger
    NiveauSpace ..> Reader : bruger
    EndSpace --> NewsReport : kender
    EndSpace ..> Context : bruger
    EndSpace ..> Stat : bruger
    StatThresholds --> Stat : kender
    StatThresholds ..> StatLevel : bruger
    StatThresholds ..> Context : bruger
    NewsReport --> StatThresholds : kender
    NewsReport ..> StatLevel : bruger
    NewsReport ..> Context : bruger
    NewsReport ..> Reader : bruger
    EventManager *-- SpecialEvent : opretter
    EventManager ..> Context : bruger
    EventManager ..> Stat : bruger
    SpecialEvent ..> Context : bruger
    SpecialEvent ..> Reader : bruger
    World *-- Space : opretter
    World *-- StatThresholds : opretter
    World ..> NiveauSpace : bruger
    World ..> EndSpace : bruger
    World ..> NewsReport : bruger
    World ..> Stat : bruger
    World ..> StatLevel : bruger
```