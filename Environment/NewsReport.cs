using cs.Core;
using cs.Utils;

namespace cs.Environment;

public class NewsReport
{
    // Felter
    const string folder = "6-ending";
    readonly StatThresholds ansvarlighed;
    readonly StatThresholds omdømme;
    readonly StatThresholds kapital;

    // Konstruktør
    public NewsReport(StatThresholds ansvarlighed, StatThresholds omdømme, StatThresholds kapital)
    {
        this.ansvarlighed = ansvarlighed;
        this.omdømme = omdømme;
        this.kapital = kapital;
    }

    // Metoder, visning
    public void Show(Context context, string journalistFile)
    {
        ShowText("news-intro.txt");
        ShowText(journalistFile);
        ShowText("news-middle.txt");
        ShowStatText(context, ansvarlighed, "ansvarlighed");
        ShowStatText(context, omdømme, "omdoemme");
        ShowStatText(context, kapital, "kapital");
        ShowText("news-ending.txt");
    }

    void ShowStatText(Context context, StatThresholds thresholds, string statName)
    {
        StatLevel level = thresholds.GetLevel(context);
        ShowText(statName + "-" + level.ToString().ToLower() + ".txt");
    }

    void ShowText(string file)
    {
        Reader.TypeWriter(Path.Combine(folder, file), 45);
        Console.WriteLine();
    }
}