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
        AddEvent("Høstsvigt",
            ctx => ctx.GetCurrent().GetName() == "Konventionel kakao" && ctx.GetStat(Stat.Ansvarlighed) < 0);
        AddEvent("Slaveri",
            ctx => ctx.GetCurrent().GetName() == "Konventionel palmeolie" && ctx.GetStat(Stat.Ansvarlighed) < 15);
        AddEvent("Emballageskandale",
            ctx => ctx.GetCurrent().GetName() == "Plastik emballage" && ctx.GetStat(Stat.Ansvarlighed) < 25 &&
                   ctx.GetStat(Stat.Omdømme) < 25);
        AddEvent("Madspild",
            ctx => ctx.GetCurrent().GetName() == "Supermarkedskæde" && ctx.GetStat(Stat.Ansvarlighed) < 35);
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