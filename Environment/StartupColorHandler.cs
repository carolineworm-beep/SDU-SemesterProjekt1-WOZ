//skal der stå noget med using og namespace her, eller er vi good?
public class StartupColorHandler {
    private StartupColor currentColor = StartupColor.Ukendt;
    // de tre tal referere til lev, pro og emb i din route (i rækkefølge)
    // StartupColorHandler depender på Route kolonne i runs databasen
    List<List<String>> colorLists = new List<List<String>> {
        // Liste til Grøn profil
        new List<String> { 
            "112",
            "113",
            "122",
            "123",
            "212",
            "123",
            "222",
            "223"
        },
        // Liste til Gul profil
        new List<String> {
            "221",
            "232",
        },
        // Liste til Rød profil
        new List<String> {
            "231",
            "321",
            "322",
            "331",
        }
    };
    public bool SetStartupColor(string route) {
        // Hvis False, så er spiller ikke nået langt nok (Ikke færdig med dag 2)
        // Hvis True, så er StartupColor sat
        if (route.Length < 7) { 
            return false;
        }
        for (int i = 0 ; i <= colorLists.Count - 1; i++) {
            foreach (string profile in colorLists[i]) {
                if (route.Substring(4, 3) == profile) {
                    currentColor = (StartupColor)i;
                    return true;
                }
            }
        }
        return false;
    }
        // Debug til at teste route og startupcolor
        /*public bool SetStartupColor(string route) {
                Console.WriteLine($"[DEBUG] SetStartupColor started. route = '{route}'");
                // Hvis False, så er spiller ikke nået langt nok (Ikke færdig med dag 2)
                // Hvis True, så er StartupColor sat
                Console.WriteLine($"[DEBUG] Checking route.Length ({route.Length}) < 7");
                if (route.Length < 7) { 
                    Console.WriteLine($"[DEBUG] route.Length ({route.Length}) is < 7. Returning false.");
                    return false;
                }
                Console.WriteLine($"[DEBUG] route.Substring(4, 3) = '{route.Substring(4, 3)}'");
                Console.WriteLine($"[DEBUG] Starting outer loop. colorLists.Count = {colorLists.Count}");
                for (int i = 0 ; i <= colorLists.Count - 1; i++) {
                    Console.WriteLine($"[DEBUG] Outer loop i = {i} ({(StartupColor)i}), count = {colorLists[i].Count}");
                    foreach (string profile in colorLists[i]) {
                        Console.WriteLine($"[DEBUG] Comparing '{route.Substring(4, 3)}' == '{profile}'");
                        if (route.Substring(4, 3) == profile) {
                            currentColor = (StartupColor)i;
                            Console.WriteLine($"[DEBUG] Match found! currentColor = {currentColor} ({i}). Returning true.");
                            return true;
                        }
                    }
                }
                Console.WriteLine($"[DEBUG] No match found for '{route.Substring(4, 3)}'. Returning false.");
                return false;
                }*/

            
    public StartupColor GetStartupColor() {
        return currentColor;
    }
}

                    

    