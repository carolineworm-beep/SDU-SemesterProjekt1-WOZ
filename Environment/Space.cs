// Space class for modeling spaces (valg man kan tage i spillet)

using cs.Core;
using cs.Entities;
using cs.Utils;

namespace cs.Environment;

public class Space : Node
{
    //Felter
    SpaceEffect effect;
    string? loreFile;

    //Constructor
    public Space(string name) : base(name)
    {
    }

    //Metoder, opbygning af verden
    public void SetEffect(int kapital, int omdømme, int ansvarlighed)
    {
        effect = new SpaceEffect
        {
            KapitalÆndring = kapital,
            OmdømmeÆndring = omdømme,
            AnsvarlighedÆndring = ansvarlighed
        };
    }

    public void SetLore(string file)
    {
        loreFile = file;
    }

    //Metoder, bevægelse
    public override Space FollowEdge(string direction) => (Space)base.FollowEdge(direction);

    public Dictionary<int, string> GetExits(Context context)
    {
        Dictionary<int, string> exits = new();
        foreach (var edge in edges)
        {
            if (edge.Value.IsOpen(context))
            {
                exits.Add(edge.Value.Number, edge.Key);
            }
        }

        return exits;
    }

    public void ApplyEffect(Context context)
    {
        context.ChangeStat(Stat.Kapital, effect.KapitalÆndring);
        context.ChangeStat(Stat.Omdømme, effect.OmdømmeÆndring);
        context.ChangeStat(Stat.Ansvarlighed, effect.AnsvarlighedÆndring);

        if (effect.KapitalÆndring != 0 || effect.OmdømmeÆndring != 0 || effect.AnsvarlighedÆndring != 0)
        {
            Console.WriteLine("\n[Konsekvens] Dine stats blev opdateret af valget!");
        }
    }

    //Metoder, visning
    public void ShowLore()
    {
        if (loreFile == null)
        {
            return;
        }

        Reader.TypeWriter(loreFile, 45);
    }

    internal virtual void Welcome(Context context)
    {
        Console.WriteLine(new string('-', 52));

        Console.Write("| Startup navn: ");
        Console.ForegroundColor = context.NameColor;
        Console.Write(context.StartupName.PadRight(34));
        Console.ResetColor();
        Console.WriteLine(" |");

        Console.Write($"| {"Kapital: " + context.GetStat(Stat.Kapital),-24}");
        //Stat change color Kapital
        if (context.GetStat(Stat.Kapital) > effect.KapitalÆndring + context.GetStat(Stat.Kapital))
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        Console.Write($"{"(" + effect.KapitalÆndring + ")",-24}");
        Console.ResetColor();
        Console.WriteLine(" |");

        Console.Write($"| {"Omdømme: " + context.GetStat(Stat.Omdømme),-24}");
        //Stat change color Omdømme
        if (context.GetStat(Stat.Omdømme) > effect.OmdømmeÆndring + context.GetStat(Stat.Omdømme))
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        Console.Write($"{"(" + effect.OmdømmeÆndring + ")",-24}");
        Console.ResetColor();
        Console.WriteLine(" |");

        Console.Write($"| {"Ansvarlighed: " + context.GetStat(Stat.Ansvarlighed),-24}");

        // stat change color Ansvarlighed
        if (context.GetStat(Stat.Ansvarlighed) > effect.AnsvarlighedÆndring + context.GetStat(Stat.Ansvarlighed))
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }

        Console.Write($"{"(" + effect.AnsvarlighedÆndring + ")",-24}");
        Console.ResetColor();
        Console.WriteLine(" |");
        // end box
        Console.WriteLine(new string('-', 52));

        Dictionary<int, string> exits = GetExits(context);
        if (exits.Count == 1)
        {
            // Vælger den eneste mulighed, med den værdi den har og ikke bare sætter 1 foran
            Space next = FollowEdge(exits.Values.First());
            // Fordi Rød startupcolor kun har 1 mulighed ved promoveringsvalget
            if (next.GetName() != "Sociale medier" && next.GetName() != "Emballage papir")
            {
                next.ShowLore();
                Console.WriteLine();
                Console.WriteLine("Tryk 'Enter' for at fortsætte.");
                return;
            }
        }

        Console.WriteLine("Du har mulighed for at vælge:");
        // OrderBy(e => e.Key sortere fra laveste værdi til højeste
        foreach (var exit in exits.OrderBy(e => e.Key))
        {
            // exit.key giver den rigtige talværdi, exit.Value giver det rigtige string(navn)
            Console.WriteLine(" " + exit.Key + ". " + exit.Value);
            Space next = FollowEdge(exit.Value);
            next.ShowLore();
            Console.WriteLine();
        }
    }

    //Typer
    struct SpaceEffect
    {
        public int KapitalÆndring;
        public int OmdømmeÆndring;
        public int AnsvarlighedÆndring;
    }
}