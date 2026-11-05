/* Main class for launching the game
 */
using Wozcs.Entities;
using Wozcs.Enviroment;


namespace Wozcs.Core;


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
        case "vælg": 
          if (parameters.Length!=1) {
            Console.WriteLine("Det er desværre ikke en mulighed");
            break;

          }
          // JKP: Hvor bruger vi den?? Vi bruger den til fx valg, når man vælger. 
          context.Transition(parameters[0]);
          break;
        case "help":
          Console.WriteLine(" - exit  Exit the program");
          Console.WriteLine(" - quit  Exit the program");
          Console.WriteLine(" - bye   Exit the program");
          Console.WriteLine(" - vælg    Follow an exit");
          Console.WriteLine(" - help  Display a help message");
          Console.WriteLine(" - status  Display current context");
          break;
        default:
          Console.WriteLine("Woopsie, jeg forstår ikke '"+command+"'");
          break;
      }
    }
  Console.WriteLine("Game Over... for kloden 👋");
  }
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}
