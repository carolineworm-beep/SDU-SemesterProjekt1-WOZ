##cs.Core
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

    class World {
        <<cs.Environment>>
    }
    class Space {
        <<cs.Environment>>
    }
    class EndSpace {
        <<cs.Environment>>
    }
    class Datalag {
        <<cs.Data>>
    }
    class StatHandler {
        <<cs.Entities>>
    }
    class Stat {
        <<cs.Entities>>
    }
    class Reader {
        <<cs.Utils>>
    }
    class ColorName {
        <<cs.Utils>>
    }

    Game *-- World : opretter
    Game *-- Context : opretter
    Game *-- Datalag : opretter
    Game ..> Intro : kører
    Game ..> Reader : læser input
    Game ..> EndSpace : tjekker slutrum

    Context --> Space : nuværende rum
    Context *-- StatHandler : ejer
    Context ..> Stat : bruger
    Context ..> EndSpace : tjekker slutrum
    Context ..> Game : gemmer via datalag

    Intro ..> Context : sætter navn og farve
    Intro ..> ColorName : bruger
    Intro ..> Reader : læser input og lore

    Datalag ..> Context : gemmer og indlæser
    Space ..> Context : ApplyEffect og Welcome
```