namespace cs.Utils;

public static class ColorName
{
    // Felter
    public static readonly IReadOnlyDictionary<string, ConsoleColor> Danish = new Dictionary<string, ConsoleColor>()
    {
        { "blå", ConsoleColor.Blue },
        { "grøn", ConsoleColor.Green },
        { "rød", ConsoleColor.Red },
        { "lilla", ConsoleColor.Magenta },
        { "gul", ConsoleColor.Yellow },
        { "turkis", ConsoleColor.Cyan },
        { "hvid", ConsoleColor.White }
    };
}