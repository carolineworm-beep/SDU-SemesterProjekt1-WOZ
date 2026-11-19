/* Main class for launching the game
 */
using Wozcs.Core;
using Wozcs.Enviroment;

class Game
{
    static World world = new World();
    public static Context context = new Context(world.GetEntry());
    public static Datalag datalag = new Datalag();

    static void Main(string[] args)
    {
        Console.InputEncoding = new System.Text.UTF8Encoding();

        //choice for load game or new game
        Console.Clear();
        Console.WriteLine("Skriv '1' for et nyt spil.");
        Console.WriteLine("Skriv '2' for at loade et eksisterende spil.");
        string? valg = Console.ReadLine();

        var saves = datalag.GetUnfinishedRuns();

        if (valg == "2" && saves.Count > 0)
        {
            // Vis alle saves
            foreach (var save in saves)
                Console.WriteLine(save.Id + ". " + save.Name + " (" + save.StartedAt + ")");

            // Bliv ved med at spørge, indtil der vælges et gyldigt id
            long id;
            while (true)
            {
                Console.Write("Vælg id: ");
                string? input = Console.ReadLine();

                if (long.TryParse(input, out id) && saves.Any(s => s.Id == id))
                    break;

                Console.WriteLine("Det id findes ikke, prøv igen.");
            }

            datalag.LoadRun(id, context, world);
        }
        else
        {
            if (valg == "2")
                Console.WriteLine("Der er ingen gemte spil. Starter et nyt.");

            //Intro calling:
            bool fortsæt = Intro.intro();
            if (!fortsæt)
            {
                return;
            }
            context.RunId = datalag.StartRun(context.StartupName);
            datalag.SaveRun(context);
            Console.WriteLine("RunId: " + context.RunId);
        }
        //Intro.SetIntroIsDone();

        context.GetCurrent().Welcome(context); //indhent context
        string ending = "quit"; //opsætning af crash report
        try
        {
            while (context.IsDone() == false)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line == null) continue;

                // parse line
                string[] elements = line.Split(" ");
                string command = elements[0];
                string[] parameters = GetParameters(elements);

                switch (command)
                {
                    case "exit":
                    case "quit":
                    case "bye":
                    case "luk":
                        context.MakeDone();
                        break;
                    case "status":
                        Console.Clear();
                        context.GetCurrent().Welcome(context);
                        break;
                    case "goal":
                        //Info for call function for FN's verdensmål
                        break;
                    case "ring":
                        // if welcome done, else break
                        context.callAmount++;
                        if (context.callAmount <= 3)
                        {
                            context.ChangeMoneyPercentage(20);
                        }
                        else
                        {
                            Console.WriteLine("Du har ikke mulighed for at ringe din investor længere");
                        }

                        break;
                    case "intro":
                        Intro.GetIntro();
                        context.GetCurrent().Welcome(context);

                        break;
                    case "vælg":
                        //if (Intro.GetIntroIsDone()) {
                        // break;
                        //}
                        Console.Clear();
                        if (parameters.Length != 1 || !int.TryParse(parameters[0], out int number))
                        {
                            context.GetCurrent().Welcome(context);
                            Console.WriteLine("Skriv fx 'vælg 1'.");
                            break;
                        }

                        List<string> exits = context.GetCurrent().GetExits();
                        if (number >= 1 && number <= exits.Count)
                        {
                            context.AddToRoute(number);
                            context.Transition(exits[number - 1]);
                        }
                        else
                        {
                            context.GetCurrent().Welcome(context);
                            Console.WriteLine("Det valg findes ikke.");
                        }

                        break;
                    case "hjælp":
                    case "help":
                        Console.WriteLine(" - exit/quit/bye/luk   Luk programmet");
                        Console.WriteLine(" - vælg                Følg et valg");
                        Console.WriteLine(" - help/hjælp          Vis commands");
                        Console.WriteLine(" - status              Vis nuværende kontekst");
                        break;
                    default:
                        Console.WriteLine("Oh nej, den command: '" + command +
                                          "' er ikke registreret. skriv help/hjælp for flere detaljer.");
                        break;
                }
            }
        }
        catch (Exception)
        {
            ending = "crash";
            throw;
        }
        finally
        {
            datalag.EndRun(context, ending);
        }

        Console.WriteLine("Game Over... for kloden 👋");
    }

    private static string[] GetParameters(string[] input)
    {
        string[] output = new string[input.Length - 1];
        for (int i = 0; i < output.Length; i++)
        {
            output[i] = input[i + 1];
        }

        return output;
    }
}