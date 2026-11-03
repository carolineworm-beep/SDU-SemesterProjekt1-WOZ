/* Space class for modeling spaces (rooms, caves, ...)
 */

class Space : Node {
  public Space (String name) : base(name)
  {
  }
  
  public void Welcome (Context context) {
    Console.WriteLine(new string('-', 52));

    Console.Write("| Company Name: ");
    Console.ForegroundColor = context.NameColor;
    Console.Write(context.StartupName.PadRight(34));
    Console.ResetColor();
    Console.WriteLine(" |");

    Console.Write("| ");
    Console.ForegroundColor = ConsoleColor.DarkGreen;
    Console.Write("[ O ]");
    Console.ResetColor();
    Console.WriteLine($" Money: {context.GetMoney(),-9:N0} | Shadiness: {context.GetStat(Stat.Shadiness),-12} |");
    Console.WriteLine($"| Morale: {context.GetStat(Stat.Morale),-14} | Sustainability: {context.GetStat(Stat.Sustainability),-7} |");
    Console.WriteLine($"| Loyalty: {context.GetStat(Stat.Loyalty),-13} | Strike%: {context.GetStat(Stat.Strikechance),-14} |");

    Console.WriteLine(new string('-', 52));
    HashSet<string> exits = edges.Keys.ToHashSet();
    Console.WriteLine("Current exits are:");
    foreach (String exit in exits) {
      Console.WriteLine(" - "+exit);
    }
  }
  
  public void Goodbye () {
  }
  
  public override Space FollowEdge (string direction) {
    return (Space) (base.FollowEdge(direction));
  }
}
