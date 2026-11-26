using cs.Utils;

namespace cs.Core;
//TODO: Rette så teksten bliver spyttet ud
public static class Intro
{
    //Metoder, intro
    public static bool Run(Context context)
    {
        ShowIntro();
        if (!AnswerPhone())
        {
            return false;
        }

        ChooseName(context);
        ChooseColor(context);
        return true;
    }

    //Metoder, trin i introen
    static void ShowIntro()
    {
        //Credit: https://patorjk.com/software/taag/#p=display&f=Standard&t=Hello&x=none&v=4&h=4&w=80&we=false
        Reader.TextPrint(Path.Combine("0-intro", "ascii-art.txt"), 150);
        Reader.TypeWriter(Path.Combine("0-intro", "intro.txt"), 45);
    }

    static bool AnswerPhone()
    {
        bool pickedPhone = false;
        Reader.TypeWriteLine("Din telefon ringer...\nVil du tage telefonen? (ja/nej)", 45);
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
                    Reader.TypeWriter(Path.Combine("0-intro", "phonecall.txt"), 45);
                    Console.WriteLine("Få en 'ide' for at starte din startup.");
                    bool pickedIdea = false;
                    while (!pickedIdea)
                    {
                        Console.Write("> ");
                        string? ideaLine = Reader.LowReader();
                        if (ideaLine == null)
                        {
                            Console.WriteLine(
                                "Det er ikke noget for dig, så du køber bare den billigste chokolade i stedet.");
                            return false;
                        }

                        if (ideaLine == "ide")
                        {
                            pickedIdea = true;
                            Console.Clear();
                        }
                        else
                        {
                            Console.WriteLine("En startup kræver en 'ide'");
                            Console.WriteLine("Skriv 'ide' for at fortsætte.");
                        }
                    }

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
                    Console.WriteLine(" - help/hjælp            Vis commands");
                    Console.WriteLine(" - exit/quit/bye/luk     Luk programmet");
                    break;

                default:
                    Console.WriteLine(
                        "Du ignorerer opkaldet, men telefonen ringer igen.\nVil du tage telefonen? (ja/nej)");
                    break;
            }
        }

        return true;
    }

    static void ChooseName(Context context)
    {
        Console.WriteLine("Hvad vil du kalde dit firma?");
        Console.Write("> ");
        string name = (Console.ReadLine() ?? "").Trim();
        if (name == "")
        {
            name = "Goated ChocoMaker3000";
        }

        context.StartupName = name;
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