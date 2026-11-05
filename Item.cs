// Item er genstand der placeres i kontoret som resultat af valg 

public class Item(string name, string description)
{
    public string Name { get; } = name;
    public string Description { get; } = description;
}