using cs.Entities;
using cs.Core;

namespace cs.Environment;

public class EventManager
{
    // Felter
    readonly List<SpecialEvent> events = new();
    const int chancePercent = 50;

    // Konstruktør
    public EventManager()
    {
        // TODO: Husk at tjekke at rumnavn matcher rumnavn i World.cs
        AddEvent("Slaveri",
            ctx => ctx.GetCurrent().GetName() == "Konventionel kakao" && ctx.GetStat(Stat.Ansvarlighed) < -10);
        AddEvent("Høstsvigt",
            ctx => ctx.GetCurrent().GetName() == "Kontor (dag 2)" &&
                   ctx.GetStat(Stat.Ansvarlighed) < 5 && ctx.GetStat(Stat.Omdømme) < 5);
        AddEvent("Emballageskandale",
            ctx => ctx.GetCurrent().GetName() == "Plastik emballage" && ctx.GetStat(Stat.Ansvarlighed) < 5 &&
                   ctx.GetStat(Stat.Omdømme) < 5);
        AddEvent("Madspild",
            ctx => ctx.GetCurrent().GetName() == "Supermarkedskæde" && ctx.GetStat(Stat.Ansvarlighed) < 15);
        AddEvent("Viral Trend",
            ctx => ctx.GetCurrent().GetName() == "Sociale medier" && ctx.GetStat(Stat.Omdømme) > 25);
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