using System;
using System.IO;

namespace Wozcs.Entities; 

// Gør klassen statisk
public class Lore {
    
    // Gør metoden statisk og flyt fileName ind i metoden
    public static void PrintText(string filNavn) {
        string fileName = filNavn;
        string filSti = Path.Combine("Lore", filNavn);
    
        if (File.Exists(filSti)) {
            using (StreamReader reader = new StreamReader(filSti)) {
                string indhold = reader.ReadToEnd();
                Console.WriteLine(indhold);
            }
        //else {
            //Console.WriteLine($"Fejl: Kunne ikke finde filen: {filSti}");
        }
    }
}