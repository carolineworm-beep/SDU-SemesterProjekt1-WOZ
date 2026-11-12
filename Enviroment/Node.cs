/* Node class for modeling graphs
 */
using Wozcs.Entities;
using Wozcs.Utils;

 namespace Wozcs.Enviroment;

 
public class Node {
  protected string name;
  protected string description;
  
  protected Dictionary<string, Node> edges = new Dictionary<string, Node>();
  
  public Node (string name) {
    this.name = name;
    this.description = "Et ukendt sted.";
    }
  public Node (string name, string description) {
          this.name = name;
          this.description = description;
      }
  
  public String GetName () {
    return name;
  }

  public string GetDescription() {
          return description;
      }
      // NY METODE: Kalder den indbyggede PrintText-funktion baseret på nodens eget navn
         public void ShowLore() {
             // Hvis rummet hedder "Intro", leder den efter "Lore/Intro.txt"
             string filNavn = this.name + ".txt";
             string filSti = Path.Combine("Lore", filNavn);
             Reader.AsciiReader(filSti, 1000); // Perhaps change to AsciiReader
         }
         
  public void AddEdge (string name, Node node) {
    edges.Add(name, node);
    
  }
  
  public virtual Node FollowEdge (string direction) {
    return edges[direction];
  }
}

