using cs.Core;
using cs.Entities;

namespace cs.Environment;

public class EndSpace : Space
{
    //Constructor
    public EndSpace(string name) : base(name)
    {
    }

    //Metoder, visning
    internal override void Welcome(Context context)
    {
        Console.WriteLine("Spillet er nu slut");
        Console.WriteLine($"Du endte med en slutkapital på: {context.GetStat(Stat.Kapital)}");
        Console.WriteLine($"Virksomhedens omdømme er: {context.GetStat(Stat.Omdømme)}");
        Console.WriteLine($"Din ansvarlighedsscore: {context.GetStat(Stat.Ansvarlighed)}");
        //TODO: Nyhedsreportage
    }
}