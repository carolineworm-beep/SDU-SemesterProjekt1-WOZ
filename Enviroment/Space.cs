/* Space class for modeling spaces (rooms, caves, ...)
 */
 using Wozcs.Core;
 using Wozcs.Entities;

 namespace Wozcs.Enviroment;


public class Space : Node
{
    public Space(String name) : base(name){
        
    }
  
  internal void Welcome (Context context) {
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

public class SpecialSpace : Space
{
    // Egenskab der er unik for special-rum (f.eks. "Ny Investor", "Dårlig Meningsmåling", "Leverandør fejl")
    public string EventType { get; set; }

    // Constructor der sender navnet videre op til Space-klassen
    public SpecialSpace(string name, string eventType) : base(name)
    {
        EventType = eventType;
    }

    // Eksempel på hvordan SpecialSpace kunne implementeres er at vi kan overskrive Welcome-metoden, 
    // hvis special-rum skal have et unikt udseende i terminalen
    /*
    public override void Welcome(Context context)
    {
        base.Welcome(context); // Vis den normale statusbar først
        Console.WriteLine($"!!! ADVARSEL: Du er trådt ind i et specialområde af typen: {EventType} !!!");
    }
    */
}