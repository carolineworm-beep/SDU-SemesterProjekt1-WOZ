using cs.Core;
using cs.Utils;

namespace cs.Environment;

public class SpecialEvent
{
    // Felter
    const string folder = "events";
    readonly string name;
    readonly Func<Context, bool> trigger;
    bool hasHappened;

    // Konstruktør
    public SpecialEvent(string name, Func<Context, bool> trigger)
    {
        this.name = name;
        this.trigger = trigger;
    }

    // Metoder, tjek
    public bool CanHappen(Context context) => !hasHappened && trigger(context);

    // Metoder, visning
    public void Run()
    {
        hasHappened = true;
        Console.Clear();
        Reader.TypeWriteLine($"*SPECIAL EVENT: {name}!!!*", 45, ConsoleColor.Red);
        Console.WriteLine();
        Reader.TypeWriter(Path.Combine(folder, $"{name}.txt"), 45);
        Console.WriteLine();
        Console.WriteLine("Tryk 'Enter' for at vende retur.");
        Console.ReadLine();
        Console.Clear();
    }
}