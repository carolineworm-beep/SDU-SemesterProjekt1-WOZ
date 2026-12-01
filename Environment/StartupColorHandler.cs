//skal der stå noget med using og namespace her, eller er vi good?
using System;
using System.Collections.Generic;

namespace cs.Environment;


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

    public void StartupColorEdges(World world) {
        //Henter Spacene til metoden
        // Dag 3
        Space distributionSupermarket = world.GetSpace("Supermarkedskæde");
        Space distributionWebshop = world.GetSpace("Webshop");
        Space distributionBoutique = world.GetSpace("Specialbutik");
        
        Space marketingSome = world.GetSpace("Sociale medier");
        Space marketingCacao = world.GetSpace("Storytelling om kakaobønderne");
        Space marketingResponsibility = world.GetSpace("Storytelling om ansvarlig handel");

        // Dag 4
        Space office4 = world.GetSpace("Kontor (dag 4)");

        Space experienceGood = world.GetSpace("Experience good");
        Space experienceMid = world.GetSpace("Experience mid");
        Space experienceBad = world.GetSpace("Experience bad");

        // Dag 5
    
        Space journalistFullTransparency = world.GetSpace("Journalist full transparency");
        
        Space endFullTransGood = world.GetSpace("End full transparency good");
        Space endFullTransMid = world.GetSpace("End full transparency mid");
        Space endFullTransBad = world.GetSpace("End full transparency bad");
       
        
        switch (currentColor) {
            case StartupColor.Grøn:
                // Dag 3
                distributionSupermarket.AddEdge(1, "Sociale-medier", marketingSome);
                distributionSupermarket.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);
                distributionWebshop.AddEdge(1, "Sociale-medier", marketingSome);
                distributionWebshop.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);
                distributionWebshop.AddEdge(3, "Ansvarlig-handel-storytelling", marketingResponsibility);
                distributionBoutique.AddEdge(1, "Sociale-medier", marketingSome);
                distributionBoutique.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);
                distributionBoutique.AddEdge(3, "Ansvarlig-handel-storytelling", marketingResponsibility);

                // Dag 4
                office4.AddEdge(1, "Besøg plantage god", experienceGood);

                // Dag 5
                journalistFullTransparency.AddEdge(1, "End full transparency good", endFullTransGood);
                break;
            case StartupColor.Gul:
                // Dag 3
                distributionSupermarket.AddEdge(1, "Sociale-medier", marketingSome);
                distributionSupermarket.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);
                distributionWebshop.AddEdge(1, "Sociale-medier", marketingSome);
                distributionWebshop.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);
                distributionBoutique.AddEdge(1, "Sociale-medier", marketingSome);
                distributionBoutique.AddEdge(2, "Kakaobønder-storytelling", marketingCacao);

                // Dag 4
                office4.AddEdge(2, "Besøg på plantage mid", experienceMid);

                // Dag 5
                journalistFullTransparency.AddEdge(1, "End full transparency mid", endFullTransMid);
                break;
            case StartupColor.Rød:
                // Dag 3
                distributionSupermarket.AddEdge(1, "Sociale-medier", marketingSome);
                distributionWebshop.AddEdge(1, "Sociale-medier", marketingSome);
                distributionBoutique.AddEdge(1, "Sociale-medier", marketingSome);

                // Dag 4
                office4.AddEdge(3, "Besøg plantage dårlig", experienceBad);

                // Dag 5
                journalistFullTransparency.AddEdge(1, "End full transparency bad", endFullTransBad);
                break;
        }
    }
}

                    

    