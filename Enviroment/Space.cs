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

public class SpecialSpace : Space
{
    // Egenskab der er unik for special-rum (f.eks. "Ny Investor", "Dårlig Meningsmåling", "Leverandør fejl")
    public string EventType { get; set; }

    // Constructor der sender navnet videre op til Space-klassen
    public SpecialSpace(string name, string eventType) : base(name)
    {
        EventType = eventType;

        // NDP: Tænker vi gør det ligesom i World.cs, definerer alle special rooms i constructoren
        SpecialSpace slaveri            = new SpecialSpace("Slaveri", placeHolder);
        SpecialSpace greenwashing       = new SpecialSpace("Greenwashing", placeHolder);
        SpecialSpace skat               = new SpecialSpace("Skat", placeHolder);
        SpecialSpace blackmarket        = new SpecialSpace("Blackmarket", placeHolder);
        SpecialSpace sabotage           = new SpecialSpace("Sabotage", placeHolder);
        SpecialSpace konkurs            = new SpecialSpace("Konkurs", placeHolder);
        SpecialSpace madspild           = new SpecialSpace("Madspild", placeHolder);
        SpecialSpace børsen             = new SpecialSpace("Børsen", placeHolder);
        SpecialSpace nobelPris          = new SpecialSpace("Nobel Pris", placeHolder);
        SpecialSpace salmonella         = new SpecialSpace("Salmonella", placeHolder);
        SpecialSpace viralTrend         = new SpecialSpace("Viral Trend", placeHolder);
        SpecialSpace fairtradeTilbud    = new SpecialSpace("Fairtrade-Tilbud", placeHolder);
        SpecialSpace høstsvigt          = new SpecialSpace("Høstsvigt", placeHolder);
        SpecialSpace emballageskandale  = new SpecialSpace("Emballageskandale", placeHolder);
        SpecialSpace opkøbstilbud       = new SpecialSpace("Opkøbstilbud", placeHolder);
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