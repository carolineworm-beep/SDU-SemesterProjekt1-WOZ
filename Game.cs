/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  static Context  context  = new Context(world.GetEntry());
  
  static void Main (string[] args) {
    bool pickedPhone = false;
    // Making ASCII art from TXT file
    AsciiReader("asciiart.txt", 6);
    
    Console.WriteLine("Welcome to Startup simulator! (DESCRIPTION!!!)");
    Console.WriteLine("The phone is ringing...\nPick up the phone? (Yes/No)");
    // Phone Loop
    while (pickedPhone == false) {
      Console.Write("> ");

      string? phoneLine = LowReader();
        
      if (phoneLine==null) continue;

      switch (phoneLine) {
        case "yes":
          pickedPhone = true;
          Console.WriteLine("world is a bad place grr, descsribe rpobelm and game to user");
          bool notContinue = true;
          while (notContinue) {
            Console.WriteLine("'Continue' to continue.");
            Console.Write("> ");
    
            string? continueStr = LowReader(); // make a function w this
    
            if (continueStr == "continue") {
              Console.WriteLine("Success");
              Console.Clear();
              notContinue = false;
            } else {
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

    //Vælg navn og farve
    Console.WriteLine("Hvad vil du kalde dit firma?");
    context.StartupName = Console.ReadLine() ?? "Goated ChocoMaker3000"; //standard name hvis folk ikke kan skrive noget den kan læse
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

    context.NameColor = chosen;
    context.GetCurrent().Welcome(context);
    
    while (context.IsDone()==false) {
      Console.Write("> ");
      string? line = Console.ReadLine();
      if (line==null) continue;
      
      // parse line
      string[] elements = line.Split(" ");
      string command = elements[0];
      string[] parameters = GetParameters(elements);
      
      switch (command) {
        case "exit":
        case "quit":
        case "bye":
          context.MakeDone();
          break;
        case "status":
          context.GetCurrent().Welcome(context);
          break;
        case "goal":
          break;
        case "call":
          break;
        case "intro":
          
          break;
        case "go":
          Console.Clear();
          if (parameters.Length!=1)
          {
            Console.WriteLine("I don't seem to know where that is 🤔");
            break;
          }
          context.Transition(parameters[0]);
          break;
        case "help":
          Console.WriteLine(" - exit  Exit the program");
          Console.WriteLine(" - quit  Exit the program");
          Console.WriteLine(" - bye   Exit the program");
          Console.WriteLine(" - go    Follow an exit");
          Console.WriteLine(" - help  Display a help message");
          Console.WriteLine(" - status  Display current context");
          break;
        default:
          Console.WriteLine("Oh noo that command: '"+command+"' is not registered.");
          break;
      }
    }
    Console.WriteLine("Game Over 😥");
  }
  
  // Reads console, converts to lowercase so no case-sensitive issues occur
  private static string? LowReader() {
    return (Console.ReadLine()).ToLower();
  }

  // reads txt file and prints
  private static void AsciiReader(string file, int maxLines) {
    string txtLine;
    int lineNum;
    StreamReader sr = new StreamReader(file);
  
    txtLine = sr.ReadLine();
    lineNum = 1;
  
    while (txtLine != null && lineNum <= maxLines) {
      lineNum += 1;
      Console.WriteLine(txtLine);
      txtLine = sr.ReadLine();
    }
    sr.Close();
  }
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}
