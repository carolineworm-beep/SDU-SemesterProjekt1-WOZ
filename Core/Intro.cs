using cs.Utils;

namespace cs.Core;

public static class Intro
{
    // Felter
    const string folder = "0-intro";

    // Metoder, intro
    public static bool Run(Context context)
    {
        ShowIntro();
        if (!AnswerPhone())
        {
            return false;
        }

        if (!AskIdea())
        {
            return false;
        }

        ChooseName(context);
        ChooseColor(context);
        return true;
    }

    // Metoder, trin i introen
    static void ShowIntro()
    {
        // Credit: https://patorjk.com/software/taag/#p=display&f=Standard&t=Hello&x=none&v=4&h=4&w=80&we=false
        Reader.PrintText(Path.Combine(folder, "ascii-art.txt"), 150);
        Reader.TypeWriter(Path.Combine(folder, "intro.txt"), 45);
    }

    static bool AnswerPhone()
    {
        bool pickedPhone = false;
        Reader.TypeWriteLine("Din telefon ringer...\nVil du tage telefonen? (ja/nej)", 45);
        Console.WriteLine();
        while (!pickedPhone)
        {
            Console.Write("> ");

            string? phoneLine = Reader.LowReader();

            if (phoneLine == null)
            {
                Console.WriteLine("Du lægger røret på, og går i seng.");
                return false;
            }

            switch (phoneLine)
            {
                case "ja":
                    pickedPhone = true;
                    Console.Clear();
                    Reader.TypeWriter(Path.Combine(folder, "phonecall.txt"), 45);
                    break;

                case "nej":
                    Console.WriteLine(
                        "Du afviser opkaldet, men telefonen ringer igen.\nVil du tage telefonen? (ja/nej)");
                    break;

                case "quit":
                case "exit":
                case "bye":
                case "luk":
                    Console.WriteLine("Du lægger røret på, og går i seng.");
                    return false;

                case "help":
                case "hjælp":
                    Console.WriteLine(" - ja/nej                Besvar opkaldet");
                    Console.WriteLine(" - help/hjælp            Vis kommandoer");
                    Console.WriteLine(" - exit/quit/bye/luk     Luk programmet");
                    Console.WriteLine("Vil du tage telefonen?");
                    break;

                default:
                    Console.WriteLine(
                        "Du ignorerer opkaldet, men telefonen ringer igen.\nVil du tage telefonen? (ja/nej)");
                    break;
            }
        }

        return true;
    }

    static bool AskIdea()
    {
        Console.WriteLine("Få en 'ide' for at starte din startup.");
        Console.WriteLine();
        while (true)
        {
            Console.Write("> ");
            string? ideaLine = Reader.LowReader();
            switch (ideaLine)
            {
                case null:
                case "quit":
                case "exit":
                case "bye":
                case "luk":
                    Console.WriteLine("Det er ikke noget for dig, så du køber bare den billigste chokolade i stedet.");
                    return false;
                case "ide":
                case "idé":
                    Console.Clear();
                    return true;
                default:
                    Console.WriteLine("En startup kræver en 'ide'");
                    Console.WriteLine("Skriv 'ide' for at fortsætte.");
                    break;
            }
        }
    }

    static void ChooseName(Context context)
    {
        Console.WriteLine("Hvad vil du kalde dit firma?");
        while (true)
        {
            Console.Write("> ");
            string name = (Console.ReadLine() ?? "").Trim();
            if (name == "")
            {
                name = "Goated ChocoMaker3000";
            }

            if (name.Length <= Context.MaxNameLength)
            {
                context.StartupName = name;
                return;
            }

            Console.WriteLine("Navnet må højst være " + Context.MaxNameLength + " tegn. Prøv igen.");
        }
    }

    static void ChooseColor(Context context)
    {
        Console.WriteLine("Vælg en farve til din startup:");
        Console.WriteLine(string.Join(", ", ColorName.Danish.Keys));

        ConsoleColor chosen;
        while (true)
        {
            Console.Write("> ");
            string? input = Reader.LowReader();
            if (input == null)
            {
                chosen = context.NameColor;
                break;
            }

            if (ColorName.Danish.TryGetValue(input, out chosen))
            {
                break;
            }

            Console.WriteLine("Den farve kender jeg ikke, prøv igen.");
        }

        context.NameColor = chosen;
    }
}