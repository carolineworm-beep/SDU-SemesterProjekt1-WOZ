/* Main class for launching the game
 */

class Game {
  static World    world    = new World();
  static Context  context  = new Context(world.GetEntry());
  
  static void Main (string[] args) {
    bool pickedPhone = false;
    Console.WriteLine("Welcome to Startup simulator! (DESCRIPTION!!!)");
    Console.WriteLine("The phone is ringing...\nPick up the phone? (Yes/No)");
    //COMMENT TO TEST GIT ADD
    
    while (pickedPhone == false) {
        Console.Write("> ");
        string? phoneLine = (Console.ReadLine()).ToLower();
        if (phoneLine==null) continue;

        string[] elemTest = phoneLine.Split(" ");
        string yesOrNo = elemTest[0];
        // string[] paramTest = GetParameters(elements);
        switch (yesOrNo) {
            case "yes":
                pickedPhone = true;
                Console.WriteLine("world is a bad place grr, descsribe rpobelm and game to user");
                Console.WriteLine("'Continue' to continue.");
                string? tempAns = (Console.ReadLine()).ToLower();
                if (tempAns == "continue") { // DO WHEN CONTINUE, MOVE ON!!!!
                    Console.Clear();
                    break;
                }
                else {
                    Console.WriteLine("How'd you get here?");
                    break;
                }
            case "no":
                Console.WriteLine("You decline the call, but the phone rings again.");
                continue;
        }
    }
    
    context.GetCurrent().Welcome();
    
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
  
  private static string[] GetParameters (string[] input) {
    string[] output = new string[input.Length-1];
    for (int i=0 ; i<output.Length ; i++) {
      output[i] = input[i+1];
    }
    return output;
  }
}
