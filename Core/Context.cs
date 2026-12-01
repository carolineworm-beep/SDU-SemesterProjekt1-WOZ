/* Context class to hold all context relevant to a session.
 */

using cs.Entities;
using cs.Environment;

namespace cs.Core;

public class Context
{
    //Felter
    Space current;
    bool done = false;
    StatHandler stats = new StatHandler();
    const int maxCalls = 3;
    string startupName = "";

    //Constructor
    public Context(Space node)
    {
        current = node;
    }

    //Properties
    public long RunId { get; set; }
    public string Route { get; private set; } = "";
    public int CallAmount { get; private set; }
    public ConsoleColor NameColor { get; set; } = ConsoleColor.White;
    public Space? ReturnRoom { get; private set; }

    public void EnterEvent(Space eventSpace)
    {
        ReturnRoom = current; 
        current = eventSpace; 
    }

    public string StartupName
    {
        get => startupName;
        set => startupName = value ?? throw new ArgumentNullException(nameof(value));
    }

    //Metoder, Stats
    public int GetStat(Stat stat) => stats.GetStat(stat);
    public void ChangeStat(Stat stat, int amount) => stats.ChangeStat(stat, amount);
    public void SetStat(Stat stat, int value) => stats.SetStat(stat, value);

    //Metoder, opkald
    public bool CallInvestor()
    {
        if (CallAmount >= maxCalls)
        {
            return false;
        }

        CallAmount++;
        ChangeStat(Stat.Kapital, 20);
        return true;
    }

    public void LoadCallAmount(int amount) => CallAmount = amount;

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
        ReturnRoom = null;

        if (current.GetName() == "Start")
        {
            Route = "";
            SetStat(Stat.Kapital, 100);
            SetStat(Stat.Omdømme, 0);
            SetStat(Stat.Ansvarlighed, 0);
            Game.world = new World();
            Game.events = new EventManager();
            current = Game.world.GetEntry();
            Game.startupColor = new StartupColorHandler();
        }

        current.ApplyEffect(this);
        current.Welcome(this);

        if (current is EndSpace)
        {
            MakeDone();
        }
        else
        {
            Game.events.CheckEvents(this);
        }

        Game.RunRepository.SaveRun(this);
    }

    //Metoder, Spillets tilstand
    public void MakeDone() => done = true;
    public bool IsDone() => done;
}