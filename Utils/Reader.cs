namespace cs.Utils;

static class Reader
{
    // Felter
    const string folder = "Lore";

    // Metoder, input
    public static string? LowReader() => Console.ReadLine()?.Trim().ToLower();

    static void ClearKeys()
    {
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }
    }

    static bool EnterPressed() => Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Enter;

    // Metoder, tekstfiler
    public static void PrintText(string file, int delay = 0)
    {
        bool skip = false;

        string path = Path.Combine(folder, file);
        if (!File.Exists(path))
        {
            Console.WriteLine($"{path} findes ikke");
            return;
        }

        foreach (string textLine in File.ReadLines(path))
        {
            Console.WriteLine(textLine);
            if (!skip)
            {
                Thread.Sleep(delay);
            }

            if (!skip && EnterPressed())
            {
                skip = true;
            }
        }

        ClearKeys();
    }

    public static void TypeWriter(string file, int delay = 0)
    {
        string path = Path.Combine(folder, file);
        if (!File.Exists(path))
        {
            Console.WriteLine($"{path} findes ikke");
            return;
        }

        TypeWriteLine(File.ReadAllText(path), delay);
        Console.Write("\x1b[0m"); // nulstiller farve og kursiv
        Console.WriteLine();
    }

    public static void TypeWriteLine(string text, int delay = 0, ConsoleColor color = ConsoleColor.DarkMagenta,
        char cursive = '"', char colorsign = '*')
    {
        bool italic = false;
        bool colored = false;
        bool skip = false;
        string[] lines = text.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');

        foreach (string line in lines)
        {
            foreach (char c in line)
            {
                if (colorsign == c)
                {
                    colored = !colored;
                    if (colored)
                    {
                        Console.ForegroundColor = color;
                    }
                    else
                    {
                        Console.ResetColor();
                    }
                }

                if (cursive == c)
                {
                    italic = !italic;
                    if (italic)
                    {
                        Console.Write("\x1b[3m"); // kursiv til
                    }
                    else
                    {
                        Console.Write("\x1b[23m"); // kursiv fra
                    }
                }
                else
                {
                    if (colorsign != c)
                    {
                        Console.Write(c);
                    }
                }

                if (!skip && EnterPressed())
                {
                    skip = true;
                }

                if (!skip)
                {
                    Thread.Sleep(delay);
                }
            }

            Console.WriteLine(); // linjeskift efter hver linje
        }

        ClearKeys();
    }
}