/* Context class to hold all context relevant to a session.
 */

using Wozcs.Entities;
using Wozcs.Enviroment;

namespace Wozcs.Core;

public class Context
{
    Space current;
    bool done = false;
    public long RunId { get; set; }
    public string Route { get; private set; } = "";
    private StatHandler stats = new StatHandler();
    string startupName;
    ConsoleColor nameColor = ConsoleColor.White;
    public int callAmount = 0;

    // “Når nogen sætter StartupName: gem den nye værdi i feltet startupName.
    public string StartupName
    {
        get => startupName;
        set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    }

    public ConsoleColor NameColor
    {
        get => nameColor;
        set => nameColor = value;
    }

    //Stats ligger i StatHandler, Context videresender kaldene
    public decimal GetMoney()
    {
        return stats.GetPreciseCapital();
    }

    public void ChangeMoneyPercentage(decimal percentage)
    {
        stats.ChangeCapitalPercentage(percentage);
    }

    public int GetStat(Stat stat)
    {
        return stats.GetStat(stat);
    }

    public void ChangeStat(Stat stat, int amount)
    {
        stats.ChangeStat(stat, amount);
    }

    public void SetStat(Stat stat, int value)
    {
        stats.SetStat(stat, value);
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

    public Context(Space node)
    {
        current = node;
    }

    public Space GetCurrent()
    {
        return current;
    }

    public void Transition(string direction)
    {
        Space next = current.FollowEdge(direction);
        current.ApplyEdgeEffect(direction, this);
        current.Goodbye();
        current = next;
        //current.ShowLore(); TODO: Afklar om 'current.ShowLore() skal bruges
        current.Welcome(this);
        if (current is EndSpace) MakeDone();
        Game.datalag.SaveRun(this);
    }

    public void MakeDone()
    {
        done = true;
    }

    public bool IsDone()
    {
        return done;
    }
}