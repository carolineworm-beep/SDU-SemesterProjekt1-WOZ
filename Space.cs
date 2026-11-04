/* Space class for modeling spaces (rooms, caves, ...)
 */

public class Space : Node
{
  public Space(String name) : base(name) { }

  public void Welcome (Context context) {
    Console.WriteLine(new string('-', 52));

    Console.Write("| Startup navn: ");
    Console.ForegroundColor = context.NameColor;
    Console.Write(context.StartupName.PadRight(34));
    Console.ResetColor();
    Console.WriteLine(" |");
    Console.WriteLine($"| Kapital: {context.GetStat(Stat.Kapital),-39} |");
    Console.WriteLine($"| Omdømme: {context.GetStat(Stat.Omdømme),-18}  Ansvarlighed: {context.GetStat(Stat.Ansvarlighed),-5} |");
    Console.WriteLine(new string('-', 52));
    HashSet<string> exits = edges.Keys.ToHashSet();
    Console.WriteLine("Du har mulighed for at vælge:");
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

/*    public class Room
    {
        public int RoomId { get; set; }
        public string DifficultyLevel { get; set; }
        public string DescriptionText { get; set; }
        public bool IsLocked { get; set; }
        public int RewardPoints { get; set; }
        // Udgange gemmes bare som rå data, som logikken kan læse
        public Dictionary<string, Room> Exits { get; set; } = new Dictionary<string, Room>();
    }
    */