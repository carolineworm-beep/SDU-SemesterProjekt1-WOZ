## cs.Utils

```mermaid
classDiagram
direction TB

    namespace cs.Utils {
        class ColorName {
            <<static>>
            +IReadOnlyDictionary~string, ConsoleColor~ Danish$
        }

        class Reader {
            <<static>>
            -string folder$
            +LowReader()$ string?
            -ClearKeys()$ void
            -EnterPressed()$ bool
            +PrintText(string file, int delay)$ void
            +TypeWriter(string file, int delay)$ void
            +TypeWriteLine(string text, int delay, ConsoleColor color, char cursive, char colorsign)$ void
        }
    }
```