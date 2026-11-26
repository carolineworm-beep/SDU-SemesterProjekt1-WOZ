//TODO: Opret og brug SpecialSpace

using cs.Entities;
using cs.Core;

namespace cs.Environment;

public class SpecialEvent
{
    public string Name { get; set; }
    public Func<Context, bool> Trigger { get; set; }
    public bool HasHappened { get; set; }

    public SpecialEvent(string name, Func<Context, bool> trigger)
    {
        Name = name;
        Trigger = trigger;
    }
    
    public void Run(Context context)
    {
        Console.WriteLine("EVENT: " + Name);
        //special event lore skal ske her, samt changes i stats
        // Reader.TypeWriter("SpecialEventNameFile" + .txt, delay => 45)
        HasHappened = true;
    }
    
}

public class EventManager
{
    List<SpecialEvent> events = new();

    public EventManager()
    {
        // Slutninger først: de skal vinde, hvis flere events matcher samtidig
        AddEvent("Konkurs",           ctx => ctx.GetStat(Stat.Kapital) <= 0);

        // Udløst af valg (spilleren går ind i et bestemt rum)
        AddEvent("Slaveri",           ctx => ctx.GetCurrent().GetName() == "Multinational leverandør");
        
        /* Anden måde at skrive det oven på, mere uddybet, bruger det over, da det er mere kompakt.
        bool SlaveriTrigger(Context ctx)
        {
            return ctx.GetCurrent().GetName() == "Multinational leverandør";
        }
        AddEvent("Slaveri", SlaveriTrigger);
        */
        
        AddEvent("Høstsvigt",         ctx => ctx.GetCurrent().GetName() == "Direkte handel med producent");
        AddEvent("Emballageskandale", ctx => ctx.GetCurrent().GetName() == "Plastik emballage");
        AddEvent("Madspild",          ctx => ctx.GetCurrent().GetName() == "Supermarkedskæde");
        AddEvent("Greenwashing",      ctx => ctx.GetCurrent().GetName() == "Storytelling om ansvarlig handel"
                                             && ctx.GetStat(Stat.Ansvarlighed) < 30);
        AddEvent("Viral Trend",       ctx => ctx.GetCurrent().GetName() == "Sociale medier"
                                             && ctx.GetStat(Stat.Omdømme) > 70);

        // Udløst af lave stats (straf)
        AddEvent("Sabotage",          ctx => ctx.GetStat(Stat.Omdømme) < 30
                                             && ctx.GetStat(Stat.Ansvarlighed) < 30);
        AddEvent("Blackmarket",       ctx => ctx.GetStat(Stat.Omdømme) < 20);
        AddEvent("Salmonella",        ctx => ctx.GetStat(Stat.Ansvarlighed) < 15);

        // Udløst af høje stats (belønning / fristelse)
        AddEvent("Nobel Pris",        ctx => ctx.GetStat(Stat.Ansvarlighed) > 80
                                             && ctx.GetStat(Stat.Omdømme) > 70);
        AddEvent("Fairtrade-Tilbud",  ctx => ctx.GetStat(Stat.Ansvarlighed) > 50);
        AddEvent("Børsen",            ctx => ctx.GetStat(Stat.Kapital) > 300
                                             && ctx.GetStat(Stat.Omdømme) > 60);
        AddEvent("Opkøbstilbud",      ctx => ctx.GetStat(Stat.Kapital) > 250);
        AddEvent("Skat",              ctx => ctx.GetStat(Stat.Kapital) > 200);
        
        //nye rum for at undgå for mange linjer
        
    }
    
    public void CheckEvents(Context context)
    {
        foreach (SpecialEvent e in events)
        {
            if (!e.HasHappened && e.Trigger(context))
            {
                e.Run(context);
                return;   // højst ét event per skridt
            }
        }
    }

    SpecialEvent AddEvent(string name, Func<Context, bool> trigger)
    {
        SpecialEvent e = new SpecialEvent(name, trigger);
        events.Add(e);
        return e;
    }
}