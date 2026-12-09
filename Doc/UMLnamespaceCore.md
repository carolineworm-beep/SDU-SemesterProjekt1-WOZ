## cs.Core
```mermaid
classDiagram
direction TB

    namespace cs.Core {
        class Game {
            <<static>>
            -World world$
            -Context context$
            -RunRepository repository$
            -Main(string[] args)$ void
            -ChooseGame()$ bool
            -NewGame()$ bool
            -LoadGame(List~tuple~ saves)$ bool
            -PlayGame()$ void
            -HandleCommand(string command, string[] parameters)$ void
            -ChooseExit(int number)$ void
            -GetParameters(string[] input)$ string[]
            -ApplyRules()$ void
        }

        class Context {
            -Space current
            -bool done
            -StatHandler stats
            -EventManager events
            +int MaxCalls$
            +int CallBonus$
            +int MaxNameLength$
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
            +Move(string direction) void
            +JumpTo(Space room) void
            -AddToRoute(string choice) void
            +CheckEvents() void
            +IsBankrupt() bool
            +IsDone() bool
            +MakeDone() void
            +Restart() void
        }

        class Intro {
            <<static>>
            -string folder$
            +Run(Context context)$ bool
            -ShowIntro()$ void
            -AnswerPhone()$ bool
            -AskIdea()$ bool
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
    class Edge {
        <<cs.Environment>>
 }
    class EventManager {
        <<cs.Environment>>
    }
    class RunRepository {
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

    %% Game.cs l. 10-12 (felter med new)
    Game *-- World : opretter
    Game *-- Context : opretter
    Game *-- RunRepository : opretter
    %% Game.cs l. 54, 34, 98, 117, 213
    Game ..> Intro : bruger
    Game ..> Reader : bruger
    Game ..> Space : bruger
    Game ..> EndSpace : bruger
    Game ..> Edge : bruger

    %% Context.cs l. 9, 11, 12, 37
    Context --> Space : kender
    Context *-- StatHandler : opretter
    Context *-- EventManager : opretter
    Context ..> Stat : bruger

    %% Intro.cs l. 11, 33, 146
    Intro ..> Context : bruger
    Intro ..> Reader : bruger
    Intro ..> ColorName : bruger
```