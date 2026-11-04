class Intro
{
  private int executions;
  
  public static void intro()
  {
    bool pickedPhone = false;

    // Making ASCII art from TXT file
    Reader.AsciiReader("asciiart.txt", 6);

    Console.WriteLine("Velkommen til Startup simulator! (DESCRIPTION!!!)");
    Console.WriteLine("Din telefon ringer...\nVil du tage telefonen? (Ja/Nej)");
    // Phone Loop
    while (pickedPhone == false)
    {
      Console.Write("> ");

      string? phoneLine = Reader.LowReader();

      if (phoneLine == null) continue;

      switch (phoneLine)
      {
        case "ja":
          pickedPhone = true;
          Console.WriteLine("world is a bad place grr, describe problem and game to user");
          bool notContinue = true;
          while (notContinue)
          {
            Console.WriteLine("'gå' for at grundlægge din virksomhed.");
            Console.Write("> ");

            string? continueStr = Reader.LowReader(); // make a function w this

            if (continueStr == "gå")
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

        case "Nej":
          Console.WriteLine("You decline the call, but the phone rings again.");
          continue;

        default:
          Console.WriteLine("You ignore the call, but the phone rings again");
          break;
      }
    }

    //Vælg navn og farve
    Console.WriteLine("Hvad vil du kalde dit firma?");
    Game.context.StartupName = Console.ReadLine() ?? "Goated ChocoMaker3000"; //standard name hvis folk ikke kan skrive noget den kan læse
    // ?? siger at hvis venstre == "null" tag det på højre side
    // Dette kan fjernes da jeg har en throw argument i selve dens property

    Console.WriteLine("Vælg en farve til dit firmanavn:");
    Console.WriteLine(string.Join(", ", Enum.GetNames<ConsoleColor>()));

    ConsoleColor chosen;
    while (true)
    {
      Console.Write("> ");
      string? input = Console.ReadLine();

      if (Enum.TryParse(input, true, out chosen))
        //se om man kan forstå det er blevet skrevet selv hvis der er en lille stavefejl
        //kunne egentligt være ideelt til go funktionen og andre da spillet crasher hvis man gør det forkert
        break;

      Console.WriteLine("Den farve kender jeg ikke, prøv igen.");
    }

    Game.context.NameColor = chosen;
  }
}