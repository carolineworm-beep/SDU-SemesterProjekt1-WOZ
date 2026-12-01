//TODO: Opret og brug SpecialSpace

using cs.Entities;
using cs.Core;
using cs.Utils;
using Microsoft.Win32.SafeHandles;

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
        HasHappened = true;
        Reader.TypeWriteLine($"*SPECIAL EVENT: {Name}!!!*", 300,ConsoleColor.Red,colorsign:'*');
        Reader.TypeWriteLine("Dine valg muligheder fra *tidligere* vil blive *skubbet* til *efter* eventet er *ovre*.", 45,ConsoleColor.Red,colorsign:'*');
        for (int i = 3; i >= 1; i--)
        {
            Reader.TypeWriteLine($"Console Clears in *{i}*.", 20, ConsoleColor.Red, colorsign: '*');
            Thread.Sleep(1000);
        }
        Console.Clear();
        
        Reader.TypeWriter($"Lore/Events/{Name}.txt", 45);

        Space room = context.GetCurrent();
        Space specialevent = new Space(Name);
        foreach (KeyValuePair<int, string> edge in room.GetExits())
        {
            specialevent.AddEdge(edge.Key, edge.Value, room.FollowEdge(edge.Value));
        }
        
        context.EnterEvent(specialevent);
        Reader.TypeWriteLine($"Du vil nu ryge tilbage til din forrige situation...", 45, ConsoleColor.Cyan, colorsign: '*');
        for (int i = 3; i >= 1; i--)
        {
            Reader.TypeWriteLine($"Console Clears in *{i}*.", 20, ConsoleColor.Red, colorsign: '*');
            Thread.Sleep(1000);
        }
        specialevent.Welcome(context);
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