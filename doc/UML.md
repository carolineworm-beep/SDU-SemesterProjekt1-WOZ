## Overordnet UML diagram
```mermaid
classDiagram
direction TB

    namespace cs.Core {
        class Game {
            -World world$
            -Context context$
            +Datalag datalag$
            -Main(string[] args)$ void
            -ChooseGame()$ bool
            -NewGame()$ bool
            -LoadGame(List~tuple~ saves)$ bool
            -PlayGame()$ void
            -HandleCommand(string command, string[] parameters)$ void
            -GetParameters(string[] input)$ string[]
        }

        class Context {
            -Space current
            -bool done
            -StatHandler stats
            -int maxCalls$
            -string startupName
            +long RunId
            +string Route
            +int CallAmount
            +ConsoleColor NameColor
            +string StartupName
            +Context(Space node)
            +GetStat(Stat stat) int
            +ChangeStat(Stat stat, int amount) void
            +SetStat(Stat stat, int value) void

            +CallInvestor() bool
            +LoadCallAmount(int amount) void
            +GetCurrent() Space
            +LoadPosition(Space room, string route) void
            +AddToRoute(int number) void
            +Transition(string direction) void
            +MakeDone() void
            +IsDone() bool
        }

        class Intro {
            <<static>>
            +Run(Context context)$ bool
            -ShowIntro()$ void
            -AnswerPhone()$ bool
            -ChooseName(Context context)$ void
            -ChooseColor(Context context)$ void
        }
    }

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

    namespace cs.Environment {
        class Node {
            <<abstract>>
            -string name
            #Dictionary edges
            +Node(string name)
            +GetName() string
            +AddEdge(string direction, Node neighbor) void
            +FollowEdge(string direction) Node
        }


        class Space {
            -SpaceEffect effect
            +Space(string name)
            +SetEffect(int kapital, int omdømme, int ansvarlighed) void
            +FollowEdge(string direction) Space
            +GetExits() List~string~
            +ApplyEffect(Context context) void
            ~Welcome(Context context) void
        }

        class SpaceEffect {
            <<struct>>
            +int KapitalÆndring
            +int OmdømmeÆndring
            +int AnsvarlighedÆndring
        }

        class SpecialSpace {
            <<planlagt>>
            +string EventType
            +SpecialSpace(string name, string eventType)
        }

        class EndSpace {
            +EndSpace(string name)
            ~Welcome(Context context) void
        }

        class World {
            -Dictionary spaces
            -Space start
            +World()

            +GetEntry() Space
            +TryGetSpace(string name, out Space room) bool
            -AddSpace(string name) Space
            -AddSpace(Space room) Space
        }
    }

    namespace cs.Utils {
        class ColorName {
            <<static>>
            +IReadOnlyDictionary Danish$
        }

        class Reader {
            <<static>>
            +LowReader()$ string
            +PrintText(string file, int delay)$ void
        }
    }

    Node <|-- Space : nedarver fra
    Space <|-- SpecialSpace : nedarver fra
    Space <|-- EndSpace : nedarver fra
    Node --> Node : edges
    Space *-- SpaceEffect : indlejret struct
    World *-- Space : opretter og forbinder
    World ..> EndSpace : opretter slutrum

    Game *-- World : opretter
    Game *-- Context : opretter
    Game *-- Datalag : opretter
    Game ..> Intro : kører

    Game ..> Reader : læser input
    Game ..> EndSpace : tjekker slutrum

    Intro ..> Context : sætter navn og farve
    Intro ..> ColorName : bruger
    Intro ..> Reader : læser input og lore

    Context --> Space : nuværende rum
    Context *-- StatHandler : ejer
    Context ..> Stat : bruger
    Context ..> EndSpace : tjekker slutrum
    Context ..> Game : gemmer via datalag

    StatHandler ..> Stat : bruger

    Space ..> Context : ApplyEffect og Welcome
    Space ..> Stat : bruger
    Space ..> Reader : læser lore

    Datalag ..> Context : gemmer og indlæser
    Datalag ..> World : finder rum ved load
    Datalag ..> Stat : bruger
```