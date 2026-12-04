namespace cs.Environment;

public abstract class Node
{
    // Felter
    readonly string name;
    protected readonly List<Edge> edges = new();

    // Konstruktør
    protected Node(string name)
    {
        this.name = name;
    }

    // Metoder, information
    public string GetName() => name;

    Edge? FindEdge(string direction)
    {
        foreach (Edge edge in edges)
        {
            if (edge.Direction == direction)
            {
                return edge;
            }
        }

        return null;
    }

    // Metoder, opbygning af verden
    public void AddEdge(string direction, Node neighbor, StatLevel requiredLevel = StatLevel.Low,
        StatThresholds? thresholds = null)
    {
        if (FindEdge(direction) != null)
        {
            throw new ArgumentException(GetName() + " har allerede udgangen: " + direction);
        }

        edges.Add(new Edge(direction, neighbor, requiredLevel, thresholds));
    }

    // Metoder, bevægelse
    public virtual Node FollowEdge(string direction)
        => FindEdge(direction)?.Neighbor
           ?? throw new KeyNotFoundException("Ingen udgang: " + direction);
}