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
  string startupName;
  ConsoleColor nameColor = ConsoleColor.White;
  
  // “Når nogen sætter StartupName: gem den nye værdi i feltet startupName.
  // Er den nye værdi null, så crash i stedet med en fejl, der siger, at value var null.”
  // ?? betyder at hvis venstre side er "null" så brug højre side i stedet for.
  public string StartupName { 
    get => startupName;
    set => startupName = value ?? throw new ArgumentNullException(nameof(value));
  }
  
  public ConsoleColor NameColor {
    get => nameColor;
    set => nameColor = value; 
  }
  
  //Stats ligger i StatHandler, Context videresender kaldene
  public decimal GetMoney() { 
    return stats.GetPreciseCapital();
  }
  public void ChangeMoneyPercentage(decimal percentage) {
    stats.ChangeCapitalPercentage(percentage);
  }
  public int GetStat(Stat stat) {
    return stats.GetStat(stat);
  }
  public void ChangeStat(Stat stat, int amount) {
    stats.ChangeStat(stat, amount);
  }
  public void SetStat(Stat stat, int value) {
    stats.SetStat(stat, value);
  }
  
  public void LoadPosition(Space room, string route) { 
    current = room;
    Route = route;
  }
  public void AddToRoute(int number) {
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
    current.ApplyEdgeEffect(direction, this);
    current.Goodbye();
    current = next;
    //current.ShowLore(); TODO: Afklar om 'current.ShowLore() skal bruges
    current.Welcome(this);
    if (current is EndSpace) MakeDone();
    Game.datalag.SaveRun(this);
  }
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}