using System;
using Wozcs.Utils;
using Wozcs.Core;
using Wozcs.Entities;


namespace Wozcs.Enviroment;

class Intro
{
    public static void intro()
    {
        bool pickedPhone = false;

        /*
        // Kombinerer stien så den peger på "Utils/asciiart.txt" uanset hvor spillet startes fra
        string asciiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils", "asciiart.txt");

        // Hvis den ikke ligger der, prøver vi den direkte relative sti
        if (!File.Exists(asciiPath))
        {
            asciiPath = Path.Combine("Utils", "asciiart.txt");
        }
        */ // OBS!!! Vi sletter dennne del fordi ja anden løsning

        // Sender den korrekte sti videre til jeres Reader

        Reader.TextPrint("Utils/asciiart.txt", 150, 9, 42);
        //Console.WriteLine("Velkommen til Startup simulator! (DESCRIPTION!!!)");
        Reader.TypeWriter("Lore/Intro.txt", 40);
        Reader.TypeWriteLine("Din telefon ringer...\nVil du tage telefonen? (ja/nej)", 40);
        Reader.TypeWriter("Lore/Intro.txt", 45);
        Reader.TypeWriter("Lore/PhoneCallIntro.txt", 45);
        // Vai: Phone Loop
        while (pickedPhone == false)
        {
            Console.Write("> ");

            string? phoneLine = Reader.LowReader();

            if (phoneLine == null) continue;

            switch (phoneLine)
            {
                case "ja":
                    pickedPhone = true;
                    Reader.TextPrint("Lore/PhoneCall.txt", 200);
                    bool notContinue = true;
                    while (notContinue)
                    {
                        Console.WriteLine("Få en 'ide' for at starte din startup.");
                        // JKP: Forslag(?): Console.WriteLine("'ide' for at fortsætte.");
                        Console.Write("> ");

                        string? continueStr = Reader.LowReader();
                        if (continueStr == "ide")
                        {
                            // JKP: er denne ikke ligegyldig, når vi kører Console.Clear lige efter?
                            Console.WriteLine("Success");
                            Console.Clear();
                            notContinue = false;
                        }
                        else
                        {
                            // JKP: Vil vi ikke kun skrive denne linje, hvis man skriver forkert? I stedet for begge?
                            Console.WriteLine("En startup kræver en 'ide'. Prøv igen.");
                        }
                    }

                    break;

                case "nej":
                    Console.WriteLine("Du afviser opkaldet, men telefonen ringer igen.");
                    continue;

                case "quit":
                case "exit":
                case "bye":
                case "luk":
                    Console.WriteLine("Du valgte at begå selvmord.");
                    Game.context.MakeDone();
                    return; //break virker ikke da det er i et serperat loop.

                case "help":
                case "hjælp":
                    Console.WriteLine(" - exit/quit/bye/luk  Exit the program");
                    Console.WriteLine(" - vælg 'Index'    Follow that exit");
                    Console.WriteLine(" - help/hjælp  Display a help message");
                    Console.WriteLine(" - status  Display current context");
                    break;

                default:
                    Console.WriteLine("Du ignorerer opkaldet, men telefonen ringer igen.");
                    break;
            }
        }

        //Vai: Vælg navn og farve
        Console.WriteLine("Hvad vil du kalde dit firma?");
        Console.Write("> ");
        Game.context.StartupName =
            Console.ReadLine() ?? "Goated ChocoMaker3000"; //standard name hvis folk ikke kan skrive noget den kan læse
        if (Game.context.StartupName == "".Trim())
        {
            Game.context.StartupName = "Goated ChocoMaker3000";
        }
        //Vai: ?? siger at hvis venstre == "null" tag det på højre side
        //Vai: Dette kan fjernes da jeg har en throw argument i selve dens property

        // JKP: Dictionary slår danske farvenavne op og giver den tilsvarende ConsoleColor OBS! Vi har nu 6 farver i stedet for 15 
        Console.WriteLine("Vælg en farve til din startup:");
        Console.WriteLine(string.Join(", ", ColorName.Danish.Keys));

        ConsoleColor chosen;
        while (true)
        {
            Console.Write("> ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (ColorName.Danish.TryGetValue(input, out chosen))
                break;
            //Vai: se om man kan forstå det er blevet skrevet selv hvis der er en lille stavefejl
            //Vai: kunne egentligt være ideelt til go funktionen og andre da spillet crasher hvis man gør det forkert
            //JKP: Note til mig selv: Forklar

            Console.WriteLine("Den farve kender jeg ikke, prøv igen.");
        }

        Game.context.NameColor = chosen;
    }

    public static void GetIntro()
    {
        bool pickedPhone = false;

        // Kombinerer stien så den peger på "Utils/asciiart.txt" uanset hvor spillet startes fra
        string asciiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Utils", "asciiart.txt");

        // Hvis den ikke ligger der, prøver vi den direkte relative sti
        if (!File.Exists(asciiPath))
        {
            asciiPath = Path.Combine("Utils", "asciiart.txt");
        }

        // Sender den korrekte sti videre til jeres Reader
        Reader.TextPrint(asciiPath, 2, 7);
        // helo

        Console.WriteLine("Velkommen til Startup simulator! (DESCRIPTION!!!)");

        Console.WriteLine("Din telefon ringer...\nVil du tage telefonen? (ja/nej)");
        // Vai: Phone Loop
        while (pickedPhone == false)
        {
            Console.Write("> ");

            string? phoneLine = Reader.LowReader();

            if (phoneLine == null) continue;

            switch (phoneLine)
            {
                case "ja":
                    pickedPhone = true;
                    Reader.TextPrint("Lore/PhoneCall.txt", 200);
                    //Lore.PrintText("Intro.txt");
                    bool notContinue = true;
                    while (notContinue)
                    {
                        Console.WriteLine("Få en 'ide' for at starte din startup.");
                        // JKP: Forslag(?): Console.WriteLine("'ide' for at fortsætte.");
                        Console.Write("> ");

                        string? continueStr = Reader.LowReader();

                        if (continueStr == "ide")
                        {
                            // JKP: er denne ikke ligegyldig, når vi kører Console.Clear lige efter?
                            Console.WriteLine("Success");
                            Console.Clear();
                            notContinue = false;
                        }
                        else
                        {
                            // JKP: Vil vi ikke kun skrive denne linje, hvis man skriver forkert? I stedet for begge?
                            Console.WriteLine("En startup kræver en 'ide'. Prøv igen.");
                        }
                    }

                    break;

                case "nej":
                    Console.WriteLine("Du afviser opkaldet, men telefonen ringer igen.");
                    continue;

                default:
                    Console.WriteLine("Du afviser opkaldet, men telefonen ringer igen.");
                    break;
            }
        }
    }
}