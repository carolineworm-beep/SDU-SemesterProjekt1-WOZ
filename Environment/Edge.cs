using cs.Core;

namespace cs.Environment;

public class Edge
{
    //Felter
    readonly AnsvarlighedLevel requiredLevel;
    readonly AnsvarlighedThresholds? thresholds;
    // int number bruges til at give hver mulighed et fast tal, så route altid er korrekt
    public int Number { get; }
    public Node Neighbor { get; }

    //Constructor
    public Edge(int number, Node neighbor,
        AnsvarlighedLevel requiredLevel = AnsvarlighedLevel.Low,
        AnsvarlighedThresholds? thresholds = null)
    {
        Number = number;
        Neighbor = neighbor;
        this.requiredLevel = requiredLevel;
        this.thresholds = thresholds;
    }

    //Metoder
    public bool IsOpen(Context context)
    {
        if (thresholds == null)
        {
            return true;
        }

        return thresholds.GetLevel(context) >= requiredLevel;
    }
}