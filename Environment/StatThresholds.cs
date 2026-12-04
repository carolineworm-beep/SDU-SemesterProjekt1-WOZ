using cs.Core;
using cs.Entities;

namespace cs.Environment;

public class StatThresholds
{
    // Felter
    readonly Stat stat;
    readonly int high;
    readonly int medium;

    // Konstruktør
    public StatThresholds(Stat stat, int high, int medium)
    {
        if (high < medium)
        {
            throw new ArgumentException("high skal være >= medium");
        }

        this.stat = stat;
        this.high = high;
        this.medium = medium;
    }

    // Metoder, information
    public Stat GetStat() => stat;

    public StatLevel GetLevel(Context context)
    {
        int value = context.GetStat(stat);
        if (value >= high)
        {
            return StatLevel.High;
        }

        if (value >= medium)
        {
            return StatLevel.Medium;
        }

        return StatLevel.Low;
    }
}