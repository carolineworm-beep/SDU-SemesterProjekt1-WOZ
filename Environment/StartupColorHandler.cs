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
            "213",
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
            
    public StartupColor GetStartupColor() {
        return currentColor;
    }
}

                    

    