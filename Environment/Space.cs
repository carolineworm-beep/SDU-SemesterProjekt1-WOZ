using cs.Core;
using cs.Entities;
using cs.Utils;

namespace cs.Environment;

public class Space : Node
{
    // Felter
    SpaceEffect effect;
    string? loreFile;

    // Konstruktør
    public Space(string name) : base(name)
    {
    }

    // Metoder, opbygning af verden
    public void SetEffect(int kapital, int omdømme, int ansvarlighed) => effect = new(kapital, omdømme, ansvarlighed);
    public void SetLore(string file) => loreFile = file;

    // Metoder, bevægelse
    public override Space FollowEdge(string direction) => (Space)base.FollowEdge(direction);

    public IReadOnlyList<Edge> GetChoices() => edges;
    public bool CanContinueWithEnter(Context context) => edges.Count == 1 && edges[0].IsOpen(context);

    // Metoder, effekt
    public void ApplyEffect(Context context)
    {
        context.ChangeStat(Stat.Kapital, effect.KapitalÆndring);
        context.ChangeStat(Stat.Omdømme, effect.OmdømmeÆndring);
        context.ChangeStat(Stat.Ansvarlighed, effect.AnsvarlighedÆndring);
    }

    // Metoder, visning
    public virtual void ShowLore(Context context)
    {
        if (loreFile == null)
        {
            return;
        }

        Reader.TypeWriter(loreFile, 45);
    }

    void WriteStatLine(string label, int value, int change)
    {
        Console.Write($"| {label}: {value}".PadRight(26));
        if (change < 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }

        if (change > 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        Console.Write($"({change:+0;-0;0})".PadRight(24));
        Console.ResetColor();
        Console.WriteLine(" |");
    }

    public virtual void Welcome(Context context)
    {
        Console.WriteLine(new string('-', 52));

        Console.Write("| Startup navn: ");
        Console.ForegroundColor = context.NameColor;
        Console.Write(context.StartupName.PadRight(Context.MaxNameLength));
        Console.ResetColor();
        Console.WriteLine(" |");
        WriteStatLine("Kapital", context.GetStat(Stat.Kapital), effect.KapitalÆndring);
        WriteStatLine("Omdømme", context.GetStat(Stat.Omdømme), effect.OmdømmeÆndring);
        WriteStatLine("Ansvarlighed", context.GetStat(Stat.Ansvarlighed), effect.AnsvarlighedÆndring);
        Console.WriteLine(new string('-', 52));

        if (CanContinueWithEnter(context))
        {
            Space next = (Space)edges[0].Neighbor;
            next.ShowLore(context);
            Console.WriteLine("Tryk 'Enter' for at fortsætte.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Du har mulighed for at vælge:");
        Console.WriteLine();
        IReadOnlyList<Edge> choices = GetChoices();
        for (int i = 0; i < choices.Count; i++)
        {
            Edge choice = choices[i];
            if (choice.IsOpen(context))
            {
                Console.WriteLine($" {i + 1}. {choice.Direction}");
                Space next = (Space)choice.Neighbor;
                next.ShowLore(context);
                Console.WriteLine($"    {next.effect}");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine($" {i + 1}. {choice.Direction} {choice.GetLockedText()}");
                Console.WriteLine();
            }
        }
    }

    // Typer
    readonly struct SpaceEffect
    {
        // Felter
        public readonly int KapitalÆndring;
        public readonly int OmdømmeÆndring;
        public readonly int AnsvarlighedÆndring;

        // Konstruktør
        public SpaceEffect(int kapital, int omdømme, int ansvarlighed)
        {
            KapitalÆndring = kapital;
            OmdømmeÆndring = omdømme;
            AnsvarlighedÆndring = ansvarlighed;
        }

        // Metoder, visning
        public override string ToString() =>
            $"Kapital: {KapitalÆndring:+0;-0;0} | Omdømme: {OmdømmeÆndring:+0;-0;0} | Ansvarlighed: {AnsvarlighedÆndring:+0;-0;0}";
    }
}