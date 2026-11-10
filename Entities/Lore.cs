using System;
using System.IO;

public class Lore {
    string fileName;
    
    public void PrintText(string filNavn) {
        fileName = filNavn;
    // Stien til den tekstfil, du vil indlæse (læg den i samme mappe som din .exe fil)
            string filSti = "App.minsti.tekst";
    
            // 1. Tjek altid om filen rent faktisk findes, så programmet ikke crasher
            if (File.Exists(filSti))
            {
                // 2. Åbn filen med en StreamReader
                using (StreamReader reader = new StreamReader(filSti))
                {
                    // 3. Læs alt indholdet fra filen
                    string indhold = reader.ReadToEnd();
    
                    // 4. Skriv dataene ud i konsollen det bestemte sted
                    Console.WriteLine("--- Data indlæst fra fil start ---");
                    Console.WriteLine(indhold);
                    Console.WriteLine("--- Data indlæst fra fil slut ---");
                }
            }
            else
            {
                Console.WriteLine($"Fejl: Kunne ikke finde filen på stien: {Path.GetFullPath(filSti)}");
            }
