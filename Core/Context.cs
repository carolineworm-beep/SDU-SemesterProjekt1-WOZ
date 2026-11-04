/* Context class to hold all context relevant to a session.
 */

 using System;
 using System.Collections.Generic;
 using Wozcs.Entities;
 using Wozcs.Enviroment;
 
 namespace Wozcs.Core;

class Context {
  Space current;
  bool done = false;
  
  // Håndterer spillets økonomi i den nye Wallet-klasse
  private Wallet wallet = new Wallet();
  
  // Håndterer alle stats i den nye klasse fra Stat.cs
  private StatHandler stats = new StatHandler();
  
  private List<Item> officeItems = new List<Item>();
  
  string startupName = "";
  ConsoleColor nameColor = ConsoleColor.White;

  //navn og color bliver bare sat, derfor er de properties
  public string StartupName
  {
    get => startupName;
    set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    // ?? betyder at hvis venstre side er "null" så brug højre side i stedet for.
  }
  //På denne her måde kan vi selv automatisk sætte ConsoleColor ud fra den farve gerne vil have

  public ConsoleColor NameColor
  {
    get => nameColor;
    set => nameColor = value; // ?? droppet fordi en enum ikke kan være null (enum findes i game.cs)
  }
  //her nede kunne man gøre det samme med penge, men der er nogle regler vi gerne vil have ind på et tidspunkt så derfor ser det sådan her ud:

  // Kalder videre ind i Wallet i stedet for lokale variable
    public decimal GetMoney()
    {
      return wallet.GetMoney();
    }
  
    public void ChangeMoney(decimal amount)
    {
        wallet.ChangeMoney(amount);
    }
    
    public void ChangeMoneyPercentage(int percentage)
    {
      wallet.ChangeMoneyPercentage(percentage);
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

  public void AddItem(Item item)
  /* Valg tilføjer genstande til kontoret*/
  {
    officeItems.Add(item);
  }

  public List<Item> GetItems()
  {
    return officeItems;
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
      current.Goodbye();
      current = next;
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