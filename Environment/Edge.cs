using cs.Core;

namespace cs.Environment;

public class Edge
{
    // Felter
    readonly StatLevel requiredLevel;
    readonly StatThresholds? thresholds;

    // Konstruktør
    public Edge(string direction, Node neighbor,
        StatLevel requiredLevel = StatLevel.Low,
        StatThresholds? thresholds = null)
    {
        Direction = direction;
        Neighbor = neighbor;
        this.requiredLevel = requiredLevel;
        this.thresholds = thresholds;
    }

    // Egenskaber
    public string Direction { get; }
    public Node Neighbor { get; }

    // Metoder, information
    public bool IsOpen(Context context)
    {
        if (thresholds == null)
        {
            return true;
        }

        return thresholds.GetLevel(context) >= requiredLevel;
    }

    public string GetLockedText()
    {
        if (thresholds == null)
        {
            return "";
        }

        return "(låst – for lav " + thresholds.GetStat().ToString().ToLower() + ")";
    }
}