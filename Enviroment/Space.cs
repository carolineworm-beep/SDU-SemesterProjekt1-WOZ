/* Space class for modeling spaces (rooms, caves, ...)
 */
 using System;
 using System.Collections.Generic;
 using System.Linq;
 using Wozcs.Core;
 using Wozcs.Entities;

 namespace Wozcs.Enviroment;


public class Space : Node
{
    public Space(String name) : base(name){
        
    }
    // En struct til at kunne hente vores stats, så vi kan ændre dem
        private struct EdgeEffect
        {
            public int KapitalÆndring;
            public int OmdømmeÆndring;
            public int AnsvarlighedÆndring;
        }
    
        // Et Dictionary der gemmer vores ændringer i stats i en ny dictionary
        private Dictionary<string, EdgeEffect> edgeEffects = new Dictionary<string, EdgeEffect>();

        // 2. Metoden tager nu imod alle tre værdier som ints
           public void AddEdgeWithEffect(string direction, Space neighbor, int kapital, int omdømme, int ansvarlighed)
           {
               AddEdge(direction, neighbor);
       
               edgeEffects[direction] = new EdgeEffect 
               { 
                   KapitalÆndring = kapital, 
                   OmdømmeÆndring = omdømme, 
                   AnsvarlighedÆndring = ansvarlighed 
               };
           }
    
           // 3. Når spilleren går igennem, opdateres alle tre parametre i jeres originale Stat.cs
              public void ApplyEdgeEffect(string direction, Context context)
              {
                  if (edgeEffects.ContainsKey(direction))
                  {
                      var effect = edgeEffects[direction];
                      
                      // Opdaterer Kapital, Omdømme og Ansvarlighed på én gang
                      if (effect.KapitalÆndring != 0) context.ChangeStat(Stat.Kapital, effect.KapitalÆndring);
                      if (effect.OmdømmeÆndring != 0) context.ChangeStat(Stat.Omdømme, effect.OmdømmeÆndring);
                      if (effect.AnsvarlighedÆndring != 0) context.ChangeStat(Stat.Ansvarlighed, effect.AnsvarlighedÆndring);
          
                      // Valgfri: Giv feedback hvis der skete noget
                      if (effect.KapitalÆndring != 0 || effect.OmdømmeÆndring != 0 || effect.AnsvarlighedÆndring != 0)
                      {
                          Console.WriteLine($"\n[Konsekvens] Dine stats blev opdateret af valget!");
                      }
                  }
              }
    
        // 4. Herunder kommer alle dine metoder (AddEdgeWithEffect, Welcome, osv.)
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
    
    List<string> exits = GetExits();
    Console.WriteLine("Du har mulighed for at vælge:");
    for (int i = 0; i < exits.Count; i++) {
        Console.WriteLine(" " + (i + 1) + ". " + exits[i]);
    }
  }
  
  public void Goodbye () {
  }
  
  public override Space FollowEdge (string direction) {
    return (Space) (base.FollowEdge(direction));
  }
  public List<string> GetExits() {
      return edges.Keys.ToList();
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