/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  static Context  context  = new Context(world.GetEntry());
  
  static void Main (string[] args) {
    bool pickedPhone = false;
    // Making ASCII art from TXT file
    AsciiReader("asciiart.txt", 2, 7);
    
    Console.WriteLine("Velkommen til Startup Simulator!(DESCRIPTION!!!)");
    Console.WriteLine("Telefonen ringer...\nVil du tage telefonen? (Yes/No)");
    // Phone Loop
    while (pickedPhone == false) {
        Console.Write("> ");

        string? phoneLine = LowReader();
        
        if (phoneLine==null) continue;

        switch (phoneLine) {
            case "yes":
                pickedPhone = true;
                Console.WriteLine("world is a bad place grr, descsribe rpobelm and game to user PLACEHOLDER");
                bool notContinue = true;
                while (notContinue) {
                    Console.WriteLine("'Continue' for at fortsætte.");
                    Console.Write("> ");
    
                    string? continueStr = LowReader(); // make a function w this
    
                    if (continueStr == "continue") {
                        Console.Clear();
                        notContinue = false;
                    } else {
                        Console.WriteLine("I don't know what that means");
                    }
                }
                break;

            case "no":
                Console.WriteLine("Du afviser opkaldet, men telefonen ringer igen.");
                continue;
                
            default:
                Console.WriteLine("Du ignorerer opkaldet, men telefonen ringer igen.");
                break;
        }
    }
    
    context.GetCurrent().Welcome(context);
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
        case "go":
          if (parameters.Length!=1) {
            Console.WriteLine("I don't seem to know where that is 🤔");
            return;
          }
          context.Transition(parameters[0]);
          break;
        case "help":
          Console.WriteLine(" - exit  Exit the program");
          Console.WriteLine(" - quit  Exit the program");
          Console.WriteLine(" - bye   Exit the program");
          Console.WriteLine(" - go    Follow an exit");
          Console.WriteLine(" - help  Display a help message");
          break;
        default:
          Console.WriteLine("Woopsie, I don't understand '"+command+"' 😕");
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
  private static void AsciiReader(string file, int firstLine, int lastLine) {
      string txtLine;
      int lineNum;
      StreamReader sr = new StreamReader(file);
  
      txtLine = sr.ReadLine();
      lineNum = 1;
  
      while (txtLine != null) {
          if (lineNum >= firstLine) {
              if (lineNum <= lastLine) {
                  Console.WriteLine(txtLine);
              }
          }
          lineNum++;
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
