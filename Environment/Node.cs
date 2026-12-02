// Node class for modeling graphs

namespace cs.Environment;

public abstract class Node
{
    //Felter
    string name;
    protected Dictionary<string, Edge> edges = new();

    //Constructor
    public Node(string name)
    {
        this.name = name;
    }

    public override string ToString()
    {
        return name;
    }

    //Metoder, information
    public string GetName() => name;

    //Metoder, opbygning af verden
    public void AddEdge(int number, string direction, Node neighbor) =>
        edges.Add(direction, new Edge(number, neighbor));

    public void AddEdge(int number, string direction, Node neighbor,
        AnsvarlighedLevel requiredLevel, AnsvarlighedThresholds thresholds) =>
        edges.Add(direction, new Edge(number, neighbor, requiredLevel, thresholds));

    //Metoder, bevægelse
    //Kalderen skal sikre at retningen findes, fx ved at bruge en retning fra Space.GetExits(context)
    //Findes retningen ikke, kaster edges[direction] en KeyNotFoundException
    public virtual Node FollowEdge(string direction) => edges[direction].Neighbor;
}