using cs.Entities;
using cs.Core;

namespace cs.Environment;

public class EventManager
{
    // Felter
    readonly List<SpecialEvent> events = new();
    const int chancePercent = 25;

    // Konstruktør
    public EventManager()
    {
        // TODO: Husk at tjekke at rumnavn matcher rumnavn i World.cs
        AddEvent("Slaveri",
            ctx => ctx.GetCurrent().GetName() == "Multinational koncern" && ctx.GetStat(Stat.Ansvarlighed) < 10);
        AddEvent("Høstsvigt",
            ctx => ctx.GetStat(Stat.Ansvarlighed) < 0 && ctx.GetStat(Stat.Omdømme) < 10);
        AddEvent("Emballageskandale",
            ctx => ctx.GetCurrent().GetName() == "Emballage plastik" && ctx.GetStat(Stat.Ansvarlighed) < 10 &&
                   ctx.GetStat(Stat.Omdømme) < 20);
        AddEvent("Madspild",
            ctx => ctx.GetStat(Stat.Ansvarlighed) < 0);
        AddEvent("Viral Trend",
            ctx => ctx.GetCurrent().GetName() == "Sociale medier" && ctx.GetStat(Stat.Omdømme) > 40);
    }

    // Metoder, tjek
    public void CheckEvents(Context context)
    {
        foreach (SpecialEvent e in events)
        {
            if (e.CanHappen(context) && Random.Shared.Next(100) < chancePercent)
            {
                e.Run();
                return;
            }
        }
    }

    // Metoder, opbygning
    void AddEvent(string name, Func<Context, bool> trigger) => events.Add(new(name, trigger));
}