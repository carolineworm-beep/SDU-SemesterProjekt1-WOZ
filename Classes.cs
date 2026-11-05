// classes.cs
using System.Collections.Generic;

namespace Classes
{
    // KUN ATTRIBUTTER OG DATA 
    public class Player
    {
        public string PlayerName { get; set; }
        public Room CurrentRoom { get; set; }
        public PointScore Score { get; set; }

        // METODE: Spilleren flytter sig selv ved at kigge på rummets rå data
        public void Move(string direction)
        {
            if (CurrentRoom != null && CurrentRoom.Exits.ContainsKey(direction.ToLower()))
            {
                CurrentRoom = CurrentRoom.Exits[direction.ToLower()];
                Console.WriteLine($"Du gik mod {direction}.");
            }
            else
            {
                Console.WriteLine("Der er ingen dør i den retning!");
            }
        }
    }

    public class Room
    {
        public int RoomId { get; set; }
        public string DifficultyLevel { get; set; }
        public string DescriptionText { get; set; }
        public bool IsLocked { get; set; }
        public int RewardPoints { get; set; }
        // Udgange gemmes bare som rå data, som logikken kan læse
        public Dictionary<string, Room> Exits { get; set; } = new Dictionary<string, Room>();
    }

    public class SpecialRoom : Room
    {
        public string EventType { get; set; }
    }

    public class PointScore
    {
        public int HighScore { get; set; }
        public float Multiplier { get; set; }
    }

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