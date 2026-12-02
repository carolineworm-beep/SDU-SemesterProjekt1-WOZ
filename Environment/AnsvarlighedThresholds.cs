using cs.Core;
using cs.Entities;

namespace cs.Environment;

public class AnsvarlighedThresholds
{
    //Felter
    readonly int high;
    readonly int medium;

    //Constructor
    public AnsvarlighedThresholds(int high, int medium)
    {
        if (high < medium)
        {
            throw new ArgumentException("high skal være >= medium");
        }

        this.high = high;
        this.medium = medium;
    }

    //Metoder
    public AnsvarlighedLevel GetLevel(Context context)
    {
        int ansvarlighed = context.GetStat(Stat.Ansvarlighed);
        if (ansvarlighed >= high)
        {
            return AnsvarlighedLevel.High;
        }

        if (ansvarlighed >= medium)
        {
            return AnsvarlighedLevel.Medium;
        }

        return AnsvarlighedLevel.Low;
    }
}