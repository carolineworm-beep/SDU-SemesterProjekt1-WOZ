namespace cs.Entities;

public class StatHandler
{
    //Felter
    int kapital = 100;
    int omdømme = 0;
    int ansvarlighed = 0;
    const int minStat = -100;
    const int maxStat = 100;

    //Metoder, læser stats
    public int GetStat(Stat stat) => stat switch
    {
        Stat.Kapital => kapital,
        Stat.Omdømme => omdømme,
        Stat.Ansvarlighed => ansvarlighed,
        _ => throw new ArgumentException("Ukendt stat: " + stat)
    };

    //Metoder, ændrer stats
    public void ChangeStat(Stat stat, int amount)
    {
        switch (stat)
        {
            //TODO: Konkurs - hvad sker der, når man kommer under 0. 
            case Stat.Kapital:
                kapital += amount;
                break;
            case Stat.Omdømme:
                omdømme = Math.Clamp(omdømme + amount, minStat, maxStat);
                break;
            case Stat.Ansvarlighed:
                ansvarlighed = Math.Clamp(ansvarlighed + amount, minStat, maxStat);
                break;
            default:
                throw new ArgumentException("Ukendt stat: " + stat);
        }
    }

    public void SetStat(Stat stat, int value) => ChangeStat(stat, value - GetStat(stat));
}