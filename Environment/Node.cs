// Node class for modeling graphs

namespace cs.Environment;

public abstract class Node
{
    //Felter
    // ínt number bruges til at give hver mulighed et fast tal, så route altid er korrekt

    string name;
    protected Dictionary<string, (int Number, Node Neighbor)> edges = new();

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
    public void AddEdge(int number, string direction, Node neighbor) => edges.Add(direction, (number, neighbor));
    public bool RemoveEdge(string direction) => edges.Remove(direction);

    //Metoder, bevægelse
    //Kalderen skal sikre at retningen findes, fx ved at bruge en retning fra Space.GetExits()
    //Findes retningen ikke, kaster edges[direction] en KeyNotFoundException
    public virtual Node FollowEdge(string direction) => edges[direction].Neighbor;
}