using System;
using Wozcs.Utils;
using Wozcs.Core;


namespace Wozcs.Enviroment;


class Intro
{
  public static void intro()
  {
    bool pickedPhone = false;

    // Kombinerer stien så den peger på "Utils/asciiart.txt" uanset hvor spillet startes fra
    string asciiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils", "asciiart.txt");
    
    // Hvis den ikke ligger der, prøver vi den direkte relative sti
    if (!File.Exists(asciiPath))
    {
        asciiPath = Path.Combine("Utils", "asciiart.txt");
    }

    // Sender den korrekte sti videre til jeres Reader
    Reader.AsciiReader(asciiPath, 6);

    Console.WriteLine("Welcome to Startup simulator! (DESCRIPTION!!!)");
    Console.WriteLine("The phone is ringing...\nPick up the phone? (Yes/No)");
    
    // Phone Loop
    while (pickedPhone == false)
    {
      Console.Write("> ");

      string? phoneLine = Reader.LowReader();

      if (phoneLine == null) continue;

      switch (phoneLine)
      {
        case "yes":
          pickedPhone = true;
          Console.WriteLine("world is a bad place grr, descsribe rpobelm and game to user");
          bool notContinue = true;
          while (notContinue)
          {
            Console.WriteLine("'Continue' to continue.");
            Console.Write("> ");

            string? continueStr = Reader.LowReader(); 

            if (continueStr == "continue")
            {
              Console.WriteLine("Success");
              Console.Clear();
              notContinue = false;
            }
            else
            {
              Console.WriteLine("I don't know what that means");
            }
          }
          break;

        case "no":
          Console.WriteLine("You decline the call, but the phone rings again.");
          continue;

        default:
          Console.WriteLine("You ignore the call, but the phone rings again");
          break;
      }
    }

    // Vælg navn og farve
    Console.WriteLine("Hvad vil du kalde dit firma?");
    Game.context.StartupName = Console.ReadLine() ?? "Goated ChocoMaker3000"; 

    Console.WriteLine("Vælg en farve til dit firmanavn:");
    Console.WriteLine(string.Join(", ", Enum.GetNames<ConsoleColor>()));

    ConsoleColor chosen;
    while (true)
    {
      Console.Write("> ");
      string? input = Console.ReadLine();

      if (Enum.TryParse(input, true, out chosen))
        break;

      Console.WriteLine("Den farve kender jeg ikke, prøv igen.");
    }

    Game.context.NameColor = chosen;
  }
}