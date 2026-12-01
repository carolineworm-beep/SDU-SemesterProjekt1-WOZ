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
        
        Reader.TypeWriter($"Lore/events/{Name}.txt", 45);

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
        AddEvent("Slaveri",           ctx => ctx.GetCurrent().GetName() == "Multinational leverandør" && ctx.GetStat(Stat.Ansvarlighed) < 10);
        
        /* Anden måde at skrive det oven på, mere uddybet, bruger det over, da det er mere kompakt.
        bool SlaveriTrigger(Context ctx)
        {
            return ctx.GetCurrent().GetName() == "Multinational leverandør";
        }
        AddEvent("Slaveri", SlaveriTrigger);
        */
        
        AddEvent("Høstsvigt",         ctx => ctx.GetStat(Stat.Ansvarlighed) < 0 && ctx.GetStat(Stat.Omdømme) < 10);
        AddEvent("Emballageskandale", ctx => ctx.GetCurrent().GetName() == "Plastik emballage" && ctx.GetStat(Stat.Ansvarlighed) < 10 && ctx.GetStat(Stat.Omdømme) < 20);
        AddEvent("Madspild",          ctx => ctx.GetStat(Stat.Ansvarlighed) < 0);
        AddEvent("Viral Trend",       ctx => ctx.GetCurrent().GetName() == "Sociale medier"
                                           && ctx.GetStat(Stat.Omdømme) > 50);
        //Vi ender med at bruge de her special events virkelig deprimerende, da de er bygget til at være virkelig cool, men bliver bare brugt som extension af rum.
        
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