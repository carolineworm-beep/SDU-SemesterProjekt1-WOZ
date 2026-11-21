using Wozcs.Core;
using Wozcs.Entities;
namespace Wozcs.Enviroment;

public class EndSpace : Space
{
    public EndSpace(string name) : base(name) { }
    internal override void Welcome(Context context)
    {
        Console.WriteLine("Spillet er nu slut");
        Console.WriteLine($"Du endte med en slutkapital på: {context.GetStat(Stat.Kapital)}"); 
        Console.WriteLine($"Virksomhedens omdømme er: {context.GetStat(Stat.Omdømme)}"); 
        Console.WriteLine($"Din ansvarlighedsscore: {context.GetStat(Stat.Ansvarlighed)}");
        //TODO: Nyhedsreportage
    }
}