##cs.Environtment
```mermaid
classDiagram
direction TB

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
            note "~ Er symbolet for package som betyder metoden er internal "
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

    class Game {
        <<cs.Core>>
    }
    class Context {
        <<cs.Core>>
    }
    class Datalag {
        <<cs.Data>>
    }
    class Stat {
        <<cs.Entities>>
    }
    class Reader {
        <<cs.Utils>>
    }

    Node <|-- Space : nedarver fra
    Space <|-- SpecialSpace : nedarver fra
    Space <|-- EndSpace : nedarver fra
    Node --> Node : edges
    Space *-- SpaceEffect : indlejret struct
    World *-- Space : opretter og forbinder
    World ..> EndSpace : opretter slutrum

    Space ..> Context : ApplyEffect og Welcome
    Space ..> Stat : bruger
    Space ..> Reader : læser lore

    Game *-- World : opretter
    Game ..> EndSpace : tjekker slutrum
    Context --> Space : nuværende rum
    Context ..> EndSpace : tjekker slutrum
    Datalag ..> World : finder rum ved load
```
