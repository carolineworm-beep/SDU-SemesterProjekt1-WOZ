##cs.Utils
```mermaid
classDiagram
direction TB

    namespace cs.Utils {
        class ColorName {
            <<static>>
            +IReadOnlyDictionary Danish$ {readOnly}
        }

        class Reader {
            <<static>>
            +LowReader()$ string
            +PrintText(string file, int delay = 0)$ void
        }
    }

    class Game {
        <<cs.Core>>
    }
    class Intro {
        <<cs.Core>>
    }
    class Space {
        <<cs.Environment>>
    }

    Game ..> Reader : læser input
    Intro ..> ColorName : bruger
    Intro ..> Reader : læser input og lore
    Space ..> Reader : læser lore
```