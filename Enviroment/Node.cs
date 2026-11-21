// Node class for modeling graphs

namespace Wozcs.Enviroment;

public abstract class Node
{
    //Felter
    string name;
    protected Dictionary<string, Node> edges = new();

    //Constructor
    public Node(string name)
    {
        this.name = name;
    }

    //Metoder, information
    public string GetName() => name;

    //Metoder, opbygning af verden
    public void AddEdge(string direction, Node neighbor) => edges.Add(direction, neighbor);

    //Metoder, bevægelse
    //Kalderen skal sikre at retningen findes, fx ved at bruge en retning fra Space.GetExits()
    //Findes retningen ikke, kaster edges[direction] en KeyNotFoundException
    public virtual Node FollowEdge(string direction) => edges[direction];
}