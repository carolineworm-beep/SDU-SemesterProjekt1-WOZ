/* JKP: Color er listen over mulige farver til spillerens Startup.
 Jeg har oversat farverne til dansk samt kogt dem ned fra 15 til 6.
 Den ligger i sin egen fil, fordi den kan bruges af flere klasser, og her er den nem at finde.
 Værdierne og reglerne for Color ligger i Intro.cs
*/

public static class ColorName
{
    public static readonly Dictionary<string, ConsoleColor> Danish = new()
    {
        { "blå", ConsoleColor.Blue },
        { "grøn", ConsoleColor.Green },
        { "rød", ConsoleColor.Red },
        { "lilla", ConsoleColor.Magenta },
        { "gul", ConsoleColor.Yellow },
        { "turkis", ConsoleColor.Cyan },
        { "blue", ConsoleColor.Blue },
        { "green", ConsoleColor.Green },
        { "red", ConsoleColor.Red },
        { "magenta", ConsoleColor.Magenta },
        { "yellow", ConsoleColor.Yellow },
        { "cyan", ConsoleColor.Cyan }
    };
}