/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  static Context  context  = new Context(world.GetEntry());
  
  static void Main (string[] args) {
    Console.WriteLine("Velkommen til din helt egen chokolade fabrik");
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
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}
