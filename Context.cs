/* Context class to hold all context relevant to a session.
 */

using Classes;

public enum Stat { Shadiness, Morale, Loyalty, Sustainability, Strikechance }
class Context {
  Space current;
  bool done = false;
  private decimal money = 100;
  //Reputation based:
  private int shadiness = 0;
  private int strikechance = 0;
  private int sustainability = 0;
  private int morale = 0;
  private int loyalty = 0;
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
  public decimal GetMoney()
  {
    return money;
  }

  public void ChangeMoney(decimal amount)
  {
      money += amount;
  }
  public void ChangeMoneyPercentage(int percentage)
  {
    money += (money * percentage)/100;
  }
  public int GetStat(Stat stat)
  {
    switch (stat)
    {
      case Stat.Shadiness:      return shadiness;
      case Stat.Morale:         return morale;
      case Stat.Loyalty:        return loyalty;
      case Stat.Sustainability: return sustainability;
      case Stat.Strikechance:   return strikechance;
      default:
        throw new ArgumentException("Ukendt stat: " + stat);
    }
    //Use case:
    // if (context.GetStat(Stat.Morale) < 20) {
    // udløs strejke}
  }
  public void ChangeStat(Stat stat, int amount)
    {
      switch (stat)
      {
        case Stat.Shadiness:
          shadiness = Math.Clamp(shadiness + amount, 0, 100); 
          //Math.Clamp(x, 0, 100) returnerer x, men aldrig under 0 og aldrig over 100. Det klarer grænserne på én linje.
          break;
        case Stat.Morale:
          morale = Math.Clamp(morale + amount, 0, 100);
          break;
        case Stat.Loyalty:
          loyalty = Math.Clamp(loyalty + amount, 0, 100);
          break;
        case Stat.Sustainability:
          sustainability = Math.Clamp(sustainability + amount, 0, 100);
          break;
        case Stat.Strikechance:
          strikechance = Math.Clamp(strikechance + amount, 0, 100);
          break;
        //Use case: 
        //  context.ChangeStat(Stat.Morale, -10);
        //  context.ChangeStat(Stat.Sustainability, 5);
      }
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
      current.Welcome(this); //skal ændres til this for at sende sig selv videre. (fejl hvis ikke)
    }
  }
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}