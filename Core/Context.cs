using cs.Entities;
using cs.Environment;

namespace cs.Core;

public class Context
{
    // Felter
    Space current;
    bool done = false;
    StatHandler stats = new();
    EventManager events = new();
    public const int MaxCalls = 3;
    public const int CallBonus = 20;
    public const int MaxNameLength = 34;
    string startupName = "";

    // Konstruktør
    public Context(Space node)
    {
        current = node;
    }

    // Egenskaber
    public long RunId { get; set; }
    public string Route { get; private set; } = "";
    public int CallAmount { get; private set; }
    public ConsoleColor NameColor { get; set; } = ConsoleColor.Blue;

    public string StartupName
    {
        get => startupName;
        set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    }

    // Metoder, Stats
    public int GetStat(Stat stat) => stats.GetStat(stat);
    public void ChangeStat(Stat stat, int amount) => stats.ChangeStat(stat, amount);
    public void SetStat(Stat stat, int value) => stats.SetStat(stat, value);

    // Metoder, opkald
    public bool CallInvestor()
    {
        if (CallAmount >= MaxCalls)
        {
            return false;
        }

        CallAmount++;
        ChangeStat(Stat.Kapital, CallBonus);
        return true;
    }

    public void LoadCallAmount(int amount) => CallAmount = amount;

    // Metoder, Position og bevægelse
    public Space GetCurrent() => current;

    public void LoadPosition(Space room, string route)
    {
        current = room;
        Route = route;
    }

    public void Move(string direction)
    {
        current = current.FollowEdge(direction);
        AddToRoute(direction);
    }

    public void JumpTo(Space room) => current = room;

    void AddToRoute(string choice)
    {
        if (Route == "")
        {
            Route = choice;
        }
        else
        {
            Route += " > " + choice;
        }
    }

    // Metoder, event
    public void CheckEvents() => events.CheckEvents(this);

    // Metoder, Spillets tilstand
    public bool IsBankrupt() => GetStat(Stat.Kapital) <= 0;
    public bool IsDone() => done;
    public void MakeDone() => done = true;

    public void Restart()
    {
        Route = "";
        stats = new();
        CallAmount = 0;
        events = new();
    }
}