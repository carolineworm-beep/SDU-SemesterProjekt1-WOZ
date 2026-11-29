// Main class for launching the game

using cs.Environment;
using cs.Utils;
using cs.Data;

namespace cs.Core;

class Game
{
    //Felter
    static World world = new();
    static Context context = new(world.GetEntry());
    public static RunRepository RunRepository = new();
	public static EventManager events = new EventManager();
	public static StartupColorHandler startupColor = new StartupColorHandler();

    //Metoder, indhold
    static void Main(string[] args)
    {
        Console.InputEncoding = new System.Text.UTF8Encoding();
        if (!ChooseGame())
        {
            return;
        }

        PlayGame();
    }

    //Metoder, nyt spil eller load
    static bool ChooseGame()
    {
        //Console.Clear();
        Console.WriteLine("Skriv '1' for et nyt spil.");
        Console.WriteLine("Skriv '2' for at loade et eksisterende spil.");
        string? valg = Console.ReadLine();

        var saves = RunRepository.GetUnfinishedRuns();

        if (valg == "2" && saves.Count > 0)
        {
            return LoadGame(saves);
        }

        if (valg == "2")
        {
            Console.WriteLine("Der er ingen gemte spil. Starter et nyt.");
        }

        return NewGame();
    }

    static bool NewGame()
    {
        bool fortsæt = Intro.Run(context);
        if (!fortsæt)
        {
            return false;
        }

        context.RunId = RunRepository.StartRun(context.StartupName, context.NameColor);
        RunRepository.SaveRun(context);
        return true;
    }

    static bool LoadGame(List<(long Id, string Name, string StartedAt)> saves)
    {
        foreach (var save in saves)
        {
            Console.WriteLine(save.Id + ". " + save.Name + " (" + save.StartedAt + ")");
        }

        long id;
        while (true)
        {
            Console.Write("Vælg id: ");
            string? input = Console.ReadLine();

            if (long.TryParse(input, out id) && saves.Any(s => s.Id == id))
            {
                break;
            }

            Console.WriteLine("Det valg findes ikke. Skriv fx 'vælg 1'.");
        }

        if (!RunRepository.LoadRun(id, context, world))
        {
            Console.WriteLine("Spil nr. " + id + " kan ikke indlæses. Starter et nyt.");
            return NewGame();
        }

        return true;
    }

    //Metoder, valg i spillet 
    static void PlayGame()
    {
        context.GetCurrent().Welcome(context);
        string ending = "quit";
        try
        {
            while (!context.IsDone())
            {
                Console.Write("> ");
                string? line = Reader.LowReader();
                if (line == null)
                {
                    break;
                }

                string[] elements = line.Split(" ");
                string command = elements[0];
                string[] parameters = GetParameters(elements);
                HandleCommand(command, parameters);
            }

            if (context.GetCurrent() is EndSpace)
            {
                ending = "done";
            }
        }
        catch (Exception)
        {
            ending = "crash";
            throw;
        }
        finally
        {
            RunRepository.EndRun(context, ending);
        }

        if (ending == "quit")
        {
            Console.WriteLine("Dit spil er gemt som nr. " + context.RunId);
            Console.WriteLine("Skriv '2' og derefter '" + context.RunId + "', for at spille videre næste gang");
        }
    }

    static void HandleCommand(string command, string[] parameters)
    {
        /*if (command == "")
        {
            if (context.GetCurrent().GetExits().Count == 1)
            {
                ChooseExit(1);
            }
            return;
        }
        if (int.TryParse(command, out int choice))
        {
            ChooseExit(choice);
            return;
        }*/
        if (command == "")
        {
            var exits = context.GetCurrent().GetExits();
            if (exits.Count == 1)
            {
                ChooseExit(exits.Keys.First());
            }
            return;
        }
        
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
                Console.WriteLine("Her er din status:");
                context.GetCurrent().Welcome(context);
                break;

            case "ring":
                if (context.CallInvestor())
                {
                    Console.WriteLine("Din investor vil heldigvis gerne hjælpe dig og øger din kapital med 20 mønter");
                }
                else
                {
                    Console.WriteLine("Du har ikke mulighed for at ringe til din investor længere");
                }

                break;

            case "vælg":
                if (parameters.Length != 1 || !int.TryParse(parameters[0], out int number))
                {
                    Console.WriteLine("Skriv fx 'vælg 1'.");
                    break;
                }

                ChooseExit(number);
                break;

            case "hjælp":
            case "help":
                Console.WriteLine(" - 1/2/3 eller vælg [1/2/3]  Følg et valg");
                Console.WriteLine(" - status                    Vis nuværende placering i spillet");
                Console.WriteLine(" - ring                      Øg din kapital med 20 mønter (max. 3x)");
                Console.WriteLine(" - help/hjælp                Vis kommandoer");
                Console.WriteLine(" - exit/quit/bye/luk         Luk programmet");
                break;

            default:
                Console.WriteLine("Oh nej, den kommando: '" + command +
                                  "' er ikke registreret. Skriv help/hjælp for flere detaljer.");
                break;
        }
    }

    /*static void ChooseExit(int number)
    {
        List<string> exits = context.GetCurrent().GetExits();
        if (number >= 1 && number <= exits.Count)
        {
            Console.Clear();
            context.AddToRoute(number);
            string currentRoute = context.GetRoute();
            if (currentRoute.Length == 7) {
                startupColor.SetStartupColor(currentRoute);
            }
            context.Transition(exits[number - 1]);
        }
        else
        {
            Console.WriteLine("Det valg findes ikke. Prøv igen.");
        }
        }*/

        static void ChooseExit(int number)
        {
            Dictionary<int, string> exits = context.GetCurrent().GetExits();
            if (exits.ContainsKey(number))
            {
                Console.Clear();
                context.AddToRoute(number);
                string currentRoute = context.GetRoute();
                context.Transition(exits[number]);
                
                // Debug kode, hvis vi skal tjekke om route ser rigtig ud
                // Console.WriteLine($"[DEBUG] ChooseExit -> Route: '{currentRoute}' (Length: {currentRoute.Length})");
                if (currentRoute.Length == 7)
                {
                    startupColor.SetStartupColor(currentRoute);
                }
            }
            else
            {
                Console.WriteLine("Det valg findes ikke. Prøv igen.");
            }
        }

    static string[] GetParameters(string[] input)
    {
        string[] output = new string[input.Length - 1];
        for (int i = 0; i < output.Length; i++)
        {
            output[i] = input[i + 1];
        }

        return output;
    }
}