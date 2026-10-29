/* Space class for modeling spaces (rooms, caves, ...)
 */

class Space : Node {
  public Space (String name) : base(name)
  {
  }
  
  public void Welcome (Context context) {
    Console.WriteLine("----------------------------------------------------");
    Console.Write("| Company Name: ");
    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(context.StartupName); Console.ResetColor();
    Console.WriteLine("| Money: "+context.GetMoney()+" | Shadiness: "+ context.GetStat(Stat.Shadiness)+" |");
    Console.WriteLine("| Morale: "+context.GetStat(Stat.Morale)+" | Sustainability: "+context.GetStat(Stat.Sustainability)+ " |");
    Console.WriteLine("| Loyalty: "+context.GetStat(Stat.Loyalty)+" | Chance of Strike: "+context.GetStat(Stat.Strikechance)+ " |");
    Console.WriteLine("----------------------------------------------------");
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
