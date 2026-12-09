using cs.Core;
using cs.Entities;

namespace cs.Environment;

public class EndSpace : Space
{
    // Felter
    readonly string journalistFile;
    readonly NewsReport newsReport;

    // Konstruktør
    public EndSpace(string name, string journalistFile, NewsReport newsReport) : base(name)
    {
        this.journalistFile = journalistFile;
        this.newsReport = newsReport;
    }

    // Metoder, visning
    public override void Welcome(Context context)
    {
        newsReport.Show(context, journalistFile);
        Console.WriteLine("Spillet er nu slut");
        Console.WriteLine($"Du endte med en slutkapital på: {context.GetStat(Stat.Kapital)} mønter");
        Console.WriteLine($"Virksomhedens omdømme er: {context.GetStat(Stat.Omdømme)}/100");
        Console.WriteLine($"Din ansvarlighedsscore: {context.GetStat(Stat.Ansvarlighed)}/100");
    }
}