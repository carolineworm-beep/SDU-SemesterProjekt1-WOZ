// Context class to hold all context relevant to a session.

public enum Stat { Kapital, Omdømme, Ansvarlighed }

public class Context {
  Space current;
  bool done = false;
  private int kapital = 100;
  //Reputation based:
  private int omdømme = 0;
  private int ansvarlighed = 0;
  //Item
  private List<Item> officeItems = new List<Item>();
  
  
  string startupName = "";
  ConsoleColor nameColor = ConsoleColor.White; 

  //Vai: navn og color bliver bare sat, derfor er de properties
  public string StartupName
  {
    get => startupName;
    set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    // ?? betyder at hvis venstre side er "null" så brug højre side i stedet for.
  }
  //Vai: På denne her måde kan vi selv automatisk sætte ConsoleColor ud fra den farve gerne vil have

  public ConsoleColor NameColor
  {
    get => nameColor;
    set => nameColor = value; // Vai: ?? droppet fordi en enum ikke kan være null (enum findes i game.cs)
  }
  
  /* Caro:
   public class PointScore
   {
       public int HighScore { get; set; }
       public float Multiplier { get; set; }
   }
   */
  //her nede kunne man gøre det samme med penge, men der er nogle regler vi gerne vil have ind på et tidspunkt så derfor ser det sådan her ud:
  public decimal GetMoney() {
    return kapital;
  }

  public void ChangeMoney(int amount)
  {
      kapital += amount;
  }
  public void ChangeMoneyPercentage(int percentage)
  {
    kapital += (kapital * percentage)/100;
  }
  public int GetStat(Stat stat)
  {
    switch (stat)
    {
      case Stat.Kapital:      return kapital;
      case Stat.Omdømme:         return omdømme;
      case Stat.Ansvarlighed:        return ansvarlighed;
      default:
        throw new ArgumentException("Ukendt stat: " + stat);
    }
    //Vai: Use case:
    // if (context.GetStat(Stat.Ansvarlighed) < 20) {
    // udløs strejke}
  }
  public void ChangeStat(Stat stat, int amount)
    {
      switch (stat)
      {
        case Stat.Kapital:
          kapital = Math.Clamp(kapital + amount, 0, 100); 
          //Vai: Math.Clamp(x, 0, 100) returnerer x, men aldrig under 0 og aldrig over 100. Det klarer grænserne på én linje.
          break;
        case Stat.Omdømme:
          omdømme = Math.Clamp(omdømme + amount, 0, 100);
          break;
        case Stat.Ansvarlighed:
          ansvarlighed = Math.Clamp(ansvarlighed + amount, 0, 100);
          break;
        //Vai: Use case: 
        //  context.ChangeStat(Stat.ansvarlighed, -10);
        //  context.ChangeStat(Stat.omdømme, 5);
      }
    }

  public void AddItem(Item item)
  /* JKP: Valg tilføjer genstande til kontoret*/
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
  
  /* JKP: HVOR BRUGER VI DEN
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
  */
  
  /*
   // KUN ATTRIBUTTER OG DATA
   public class Player
  {
    public string PlayerName { get; set; }
    public Room CurrentRoom { get; set; }
    public PointScore Score { get; set; }

    // METODE: Spilleren flytter sig selv ved at kigge på rummets rå data
    public void Move(string direction)
    {
      if (CurrentRoom != null && CurrentRoom.Exits.ContainsKey(direction.ToLower()))
      {
        CurrentRoom = CurrentRoom.Exits[direction.ToLower()];
        Console.WriteLine($"Du gik mod {direction}.");
      }
      else
      {
        Console.WriteLine("Der er ingen dør i den retning!");
      }
    } */
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}

/*
    public class SpecialRoom : Room
    {
        public string EventType { get; set; }
    }
    */