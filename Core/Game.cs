using cs.Environment;
using cs.Utils;
using cs.Data;

namespace cs.Core;

static class Game
{
    // Felter
    static readonly World world = new();
    static readonly Context context = new(world.GetEntry());
    static readonly RunRepository repository = new();

    // Metoder, start
    static void Main(string[] args)
    {
        Console.InputEncoding = new System.Text.UTF8Encoding();
        if (!ChooseGame())
        {
            return;
        }

        PlayGame();
    }

    // Metoder, nyt spil eller load
    static bool ChooseGame()
    {
        Console.Clear();
        Console.WriteLine("Velkommen til Startup Simulator!");
        Console.WriteLine();
        Console.WriteLine("Tryk 'Enter' for at starte et nyt spil.");
        Console.WriteLine("Skriv '2' for at loade et eksisterende spil.");
        string? valg = Reader.LowReader();
        if (valg != "2")
        {
            Console.Clear();
            return NewGame();
        }

        var saves = repository.GetUnfinishedRuns();
        if (saves.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("Der er ingen gemte spil. Starter et nyt.");
            return NewGame();
        }

        return LoadGame(saves);
    }

    static bool NewGame()
    {
        if (!Intro.Run(context))
        {
            return false;
        }

        context.RunId = repository.StartRun(context.StartupName, context.NameColor);
        repository.SaveRun(context);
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
                Console.Clear();
                break;
            }

            Console.WriteLine("Det id findes ikke. Prøv igen.");
        }

        if (!repository.LoadRun(id, context, world))
        {
            Console.WriteLine("Spil nr. " + id + " kan ikke indlæses. Starter et nyt.");
            return NewGame();
        }

        return true;
    }

    // Metoder, valg i spillet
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
            repository.EndRun(context, ending);
        }

        if (ending == "quit")
        {
            Console.WriteLine("Dit spil er gemt som nr. " + context.RunId);
            Console.WriteLine("Skriv '2' og derefter '" + context.RunId + "', for at spille videre næste gang");
        }
    }

    static void HandleCommand(string command, string[] parameters)
    {
        if (command == "")
        {
            if (context.GetCurrent().CanContinueWithEnter(context))
            {
                ChooseExit(1);
            }

            return;
        }

        if (parameters.Length == 0 && int.TryParse(command, out int choice))
        {
            ChooseExit(choice);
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
                    Console.WriteLine("Din investor vil heldigvis gerne hjælpe dig og øger din kapital med " +
                                      Context.CallBonus + " mønter");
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
                Console.WriteLine(" - ring                      Øg din kapital med " + Context.CallBonus +
                                  " mønter (max. " + Context.MaxCalls + "x)");
                Console.WriteLine(" - help/hjælp                Vis kommandoer");
                Console.WriteLine(" - exit/quit/bye/luk         Luk programmet");
                break;

            default:
                Console.WriteLine("Oh nej, den kommando: '" + command +
                                  "' er ikke registreret. Skriv help/hjælp for flere detaljer.");
                break;
        }
    }

    static void ChooseExit(int number)
    {
        IReadOnlyList<Edge> choices = context.GetCurrent().GetChoices();
        if (number < 1 || number > choices.Count)
        {
            Console.WriteLine("Det valg findes ikke. Prøv igen.");
            return;
        }

        Edge chosen = choices[number - 1];
        if (!chosen.IsOpen(context))
        {
            Console.WriteLine("Det valg er låst. Vælg et andet.");
            return;
        }

        Console.Clear();
        context.Move(chosen.Direction);
        ApplyRules();
        context.GetCurrent().Welcome(context);
        repository.SaveRun(context);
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

    // Metoder, spillets regler
    static void ApplyRules()
    {
        if (context.GetCurrent() == world.GetEntry())
        {
            context.Restart();
        }

        context.GetCurrent().ApplyEffect(context);

        if (context.IsBankrupt())
        {
            context.JumpTo(world.GetBankruptcy());
        }

        if (context.GetCurrent() is EndSpace)
        {
            context.MakeDone();
        }
        else
        {
            context.CheckEvents();
        }
    }
}