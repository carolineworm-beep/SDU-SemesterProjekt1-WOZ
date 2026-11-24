namespace cs.Utils;

static class Reader
{
    //Metoder, input
    public static string? LowReader() => Console.ReadLine()?.Trim().ToLower();

    //Metoder, tekstfiler
    public static void PrintText(string file, int delay = 0)
    {
        //TODO: Ændre 'Lore' såfremt vi ændrer mappens navn 
        string path = Path.Combine("Lore", file);
        //TODO: Skriv manglende tekster
        if (!File.Exists(path))
        {
            Console.WriteLine($"{path} findes ikke");
            return;
        }

        foreach (string txtLine in File.ReadLines(path))
        {
            Console.WriteLine(txtLine);
            Thread.Sleep(delay);
        }
    }
}