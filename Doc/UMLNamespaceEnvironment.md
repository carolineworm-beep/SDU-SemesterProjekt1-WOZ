## cs.Environtment

```mermaid
classDiagram
direction TB

    namespace cs.Environment {
        class Node {
            <<abstract>>
            -string name
            #List~Edge~ edges
            #Node(string name)
            +GetName() string
            -FindEdge(string direction) Edge?
            +AddEdge(string direction, Node neighbor, StatLevel requiredLevel, StatThresholds? thresholds) void
            +FollowEdge(string direction) Node
        }
        
        class Edge {
            -StatLevel requiredLevel
            -StatThresholds? thresholds
            +string Direction
            +Node Neighbor
            +Edge(string direction, Node neighbor, StatLevel requiredLevel, StatThresholds? thresholds)
            +IsOpen(Context context) bool
            +GetLockedText() string 
        }

        class Space {
            -SpaceEffect effect
            -string? loreFile
            +Space(string name)
            +SetEffect(int kapital, int omdømme, int ansvarlighed) void
            +SetLore(string direction) Space
            +FollowEdge(string direction) Space
            +GetChoices() IReadOnlyList~Edge~
            +CanContinueWithEnter(Context context) bool
            +ApplyEffect(Context context) void
            +ShowLore(Context context) void
            -WriteStatLine(string label, int value, int change) void
            ~Welcome(Context context) void
        }

        class SpaceEffect {
            <<struct>>
            +int KapitalÆndring
            +int OmdømmeÆndring
            +int AnsvarlighedÆndring
            +SpaceEffect(int kapital, int omdømme, int ansvarlighed)
        }

        class NiveauSpace {
            -StatThresholds thresholds
            -string lowFile
            -string mediumFile
            -string highFile
            +NiveauSpace(string name, StatThresholds thresholds, string lowFile, string mediumFile, string highFile)
            +ShowLore(Context context) void
        }

        class EndSpace {
            -string journalistFile
            -NewsReport newsReport
            +EndSpace(string name, string journalistFile, NewsReport newsReport)
            ~Welcome(Context context) void
        }
        
         class StatThresholds {
            -Stat stat
            -int high
            -int medium
            +StatThresholds(Stat stat, int high, int medium)
            +GetStat() Stat
            +GetLevel(Context context) StatLevel
        }

        class StatLevel {
            <<enumeration>>
            Low
            Medium
            High
        }

        class NewsReport {
            -string folder$
            -StatThresholds ansvarlighed
            -StatThresholds omdømme
            -StatThresholds kapital
            +NewsReport(StatThresholds ansvarlighed, StatThresholds omdømme, StatThresholds kapital)
            +Show(Context context, string journalistFile) void
            -ShowStatText(Context context, StatThresholds thresholds, string statName) void
            -ShowText(string file) void
        }

        class EventManager {
            -List~SpecialEvent~ events
            -int chancePercent$
            +EventManager()
            +CheckEvents(Context context) void
            -AddEvent(string name, Func~Context, bool~ trigger) void
        }

        class SpecialEvent {
            -string folder$
            -string name
            -Func~Context, bool~ trigger
            -bool hasHappened
            +SpecialEvent(string name, Func~Context, bool~ trigger)
            +CanHappen(Context context) bool
            +Run() void
        }

        class World {
            -Dictionary~string, Space~ spaces
            -Space start
            -Space bankruptcy
            -StatThresholds day3Thresholds
            -StatThresholds day4Thresholds
            -StatThresholds day5Thresholds
            -StatThresholds endThresholdAnsvarlighed
            -StatThresholds endThresholdOmdømme
            -StatThresholds endThresholdKapital
            +World()
            +GetEntry() Space
            +GetBankruptcy() Space
            +TryGetSpace(string name, out Space? room) bool
            -AddSpace(string name) Space
            -AddSpace(Space room) Space
        }
    }

    class Context {
        <<cs.Core>>
    }
    class Stat {
        <<cs.Entities>>
    }
    class Reader {
        <<cs.Utils>>
    }

    %% Arv: Space.cs l. 7, NiveauSpace.cs l. 6, EndSpace.cs l. 6
    Node <|-- Space : nedarver fra
    Space <|-- NiveauSpace : nedarver fra
    Space <|-- EndSpace : nedarver fra

    %% Node.cs l. 7 + 40, l. 32-33
    Node *-- Edge : opretter
    Node ..> StatLevel : bruger
    Node ..> StatThresholds : bruger

    %% Edge.cs l. 24, 8, 9, 27
    Edge --> Node : kender
    Edge --> StatLevel : kender
    Edge --> StatThresholds : kender
    Edge ..> Context : bruger

    %% Space.cs l. 10 + 19, 94, 26, 31, 44
    Space *-- SpaceEffect : ejer
    Space ..> Edge : bruger
    Space ..> Context : bruger
    Space ..> Stat : bruger
    Space ..> Reader : bruger

    %% NiveauSpace.cs l. 9, 29, 25, 34
    NiveauSpace --> StatThresholds : kender
    NiveauSpace ..> StatLevel : bruger
    NiveauSpace ..> Context : bruger
    NiveauSpace ..> Reader : bruger

    %% EndSpace.cs l. 10, 20, 24
    EndSpace --> NewsReport : kender
    EndSpace ..> Context : bruger
    EndSpace ..> Stat : bruger

    %% StatThresholds.cs l. 9, 29
    StatThresholds --> Stat : kender
    StatThresholds ..> StatLevel : bruger
    StatThresholds ..> Context : bruger

    %% NewsReport.cs l. 10-12, 36, 23, 42
    NewsReport --> StatThresholds : kender
    NewsReport ..> StatLevel : bruger
    NewsReport ..> Context : bruger
    NewsReport ..> Reader : bruger

    %% EventManager.cs l. 9 + 43, 30, 17
    EventManager *-- SpecialEvent : opretter
    EventManager ..> Context : bruger
    EventManager ..> Stat : bruger

    %% SpecialEvent.cs l. 22, 29
    SpecialEvent ..> Context : bruger
    SpecialEvent ..> Reader : bruger

    %% World.cs l. 9 + 226, 12-17, 99, 130, 128, 12, 183
    World *-- Space : opretter
    World *-- StatThresholds : opretter
    World ..> NiveauSpace : bruger
    World ..> EndSpace : bruger
    World ..> NewsReport : bruger
    World ..> Stat : bruger
    World ..> StatLevel : bruger
```
