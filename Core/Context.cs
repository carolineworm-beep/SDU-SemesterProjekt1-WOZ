/* Context class to hold all context relevant to a session.
 */

using Wozcs.Entities;
using Wozcs.Enviroment;

namespace Wozcs.Core;

public class Context
{
    //Felter
    Space current;
    bool done = false;
    StatHandler stats = new StatHandler();
    public int callAmount = 0;

    //Constructor
    public Context(Space node)
    {
        current = node;
    }

    //Properties
    public long RunId { get; set; }
    public string Route { get; private set; } = "";
    public ConsoleColor NameColor { get; set; } = ConsoleColor.White;

    string startupName;

    public string StartupName
    {
        get => startupName;
        set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    }

    //Metoder, Stats
    public decimal GetMoney() => stats.GetPreciseCapital();
    public int GetStat(Stat stat) => stats.GetStat(stat);
    public void ChangeMoneyPercentage(decimal percentage) => stats.ChangeCapitalPercentage(percentage);
    public void ChangeStat(Stat stat, int amount) => stats.ChangeStat(stat, amount);
    public void SetStat(Stat stat, int value) => stats.SetStat(stat, value);

    //Metoder, Position og bevægelse
    public Space GetCurrent() => current;

    public void LoadPosition(Space room, string route)
    {
        current = room;
        Route = route;
    }

    public void AddToRoute(int number) => Route += number;

    public void Transition(string direction)
    {
        Space next = current.FollowEdge(direction);
        current = next;
        current.ApplyEffect(this);
        current.Welcome(this);
        if (current is EndSpace)
        {
            MakeDone();
        }

        Game.datalag.SaveRun(this);
    }

    //Metoder, Spillets tilstand
    public void MakeDone() => done = true;
    public bool IsDone() => done;
}