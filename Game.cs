/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  public static Context  context  = new Context(world.GetEntry());
  
  static void Main (string[] args) {
    //Call intro
    Intro.intro();
    context.GetCurrent().Welcome(context);
    int callAmount = 0;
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
          //Info for call function for FN's verdensmål
          break;
        case "call":
          callAmount++;
          if (callAmount <= 3)
          {
            context.ChangeMoneyPercentage(20);
          }
          break;
        case "intro":
          
          
          break;
        case "go":
          Console.Clear();
          if (parameters.Length!=1)
          {
            context.GetCurrent().Welcome(context);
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
