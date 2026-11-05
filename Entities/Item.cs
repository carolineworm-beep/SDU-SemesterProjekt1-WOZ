using System;
using System.Collections.Generic;
using Wozcs; // Gør det muligt at finde Stat, StatHandler og Item

namespace Wozcs.Entities

{   
    public class Item
    {
        // Item er genstande der placeres i kontoret som resultat af valg 
        public string Name { get; }
        public string Description { get; }
    
        public Item(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}