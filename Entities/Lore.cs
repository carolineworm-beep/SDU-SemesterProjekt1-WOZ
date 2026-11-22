using System;
using System.IO;
using Wozcs.Utils;

namespace Wozcs.Entities;

public class Lore
{
    // Gør metoden statisk og flyt filNavn ind i metoden
    public static void PrintText(string filNavn)
    {
        string fileName = filNavn;
        string filSti = Path.Combine("Lore", filNavn);

        Reader.TypeWriter(filSti, 40);

        /* if (File.Exists(filSti))
        {
            using (StreamReader reader = new StreamReader(filSti))
            {
                string indhold = reader.ReadToEnd();
                Console.WriteLine(indhold);
            }
            //else {
            //Console.WriteLine($"Fejl: Kunne ikke finde filen: {filSti}");
        } */
    }
}