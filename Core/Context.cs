/* Context class to hold all context relevant to a session.
 */

 using System;
 using System.Collections.Generic;
 using Wozcs.Entities;
 using Wozcs.Enviroment;
 
 namespace Wozcs.Core;

public class Context {
  Space current;
  bool done = false;
  public long RunId { get; set; }
  public string Route { get; private set; } = "";
  public int callAmount = 0;
  
  // Håndterer alle stats i den nye klasse fra Stat.cs
  private StatHandler stats = new StatHandler();
  
  private List<Item> officeItems = new List<Item>();
  
  string startupName;
  ConsoleColor nameColor = ConsoleColor.White;

  //navn og color bliver bare sat, derfor er de properties
  public string StartupName
  {
    get => startupName;
    set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    // “Når nogen sætter StartupName: gem den nye værdi i feltet startupName.
    // Er den nye værdi null, så crash i stedet med en fejl, der siger, at value var null.”
    // ?? betyder at hvis venstre side er "null" så brug højre side i stedet for.
  }
  //På denne her måde kan vi selv automatisk sætte ConsoleColor ud fra den farve gerne vil have

  public ConsoleColor NameColor
  {
    get => nameColor;
    set => nameColor = value; // ?? droppet fordi en enum ikke kan være null (enum findes i game.cs)
  }
  //her nede kunne man gøre det samme med penge, men der er nogle regler vi gerne vil have ind på et tidspunkt så derfor ser det sådan her ud:

  //Kalder nu de nye hjælpemetoder inde i stats, som snakker med den rigtige Wallet
    public decimal GetMoney()
    {
      return stats.GetPreciseCapital();
    }
  
    public void ChangeMoney(decimal amount)
    {
        // Da ChangeStat(Stat.Kapital) tager en int, bruger vi den præcise metode til decimaler her
        stats.ChangeStat(Stat.Kapital, (int)amount);
    }
    
    public void ChangeMoneyPercentage(decimal percentage)
    {
      stats.ChangeCapitalPercentage(percentage);
    }
  
  // Kalder videre ind i StatHandler i stedet for lokale variable
  public int GetStat(Stat stat)
  {
    return stats.GetStat(stat);
  }
  
  // Kalder videre ind i StatHandler i stedet for lokale variable
  public void ChangeStat(Stat stat, int amount)
  {
    stats.ChangeStat(stat, amount);
  }
  public void SetStat(Stat stat, int value)
  {
    stats.SetStat(stat, value);
  }

  public void AddItem(Item item)
  /* Valg tilføjer genstande til kontoret*/
  {
    officeItems.Add(item);
  }

  public List<Item> GetItems()
  {
    return officeItems;
  }
  
  public void LoadPosition(Space room, string route)
  {
    current = room;
    Route = route;
  }
  public void AddToRoute(int number)
  {
    Route += number;
  }

  public Context (Space node) {
    current = node;
  }
  
  public Space GetCurrent() {
    return current;
  }
  
  public void Transition (string direction) {
    Space next = current.FollowEdge(direction);
    if (next==null) {
      Console.WriteLine("You are confused, and walk in a circle looking for '"+direction+"'. In the end you give up 😩");
    } else {
      current.ApplyEdgeEffect(direction, this);
      current.Goodbye();
      current = next;
      
      Game.datalag.SaveRun(this);
       //current.ShowLore();
      current.Welcome(this); // Ændret til this for at sende sig selv videre. (fejl hvis ikke)
    }
  }
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}