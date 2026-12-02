using cs.Core;

namespace cs.Environment;

public class Edge
{
    public int Number { get; }
    public Node Neighbor { get; }

    public Edge(int number, Node neighbor)
    {
        Number = number;
        Neighbor = neighbor;
    }

    public bool IsOpen(Context context) => true; //Midlertidigt
}